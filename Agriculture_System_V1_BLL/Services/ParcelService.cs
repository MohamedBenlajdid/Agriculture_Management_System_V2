using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Utils;
using Agriculture_System_V1_DAL.DTOs;
using Agriculture_System_V1_DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Services
{
    public class ParcelService
    {
        private readonly ParcelRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string INSERT_PERMISSION = "PARCEL_CREATE";
        public const string UPDATE_PERMISSION = "PARCEL_UPDATE";
        public const string DELETE_PERMISSION = "PARCEL_DELETE";
        public const string VIEW_PERMISSION = "PARCEL_VIEW";

        public ParcelService(
            ParcelRepository repo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(ParcelDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            // REQUIRED FIELDS
            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.FarmId <= 0)
                result.Add("Farm is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Parcel name is required");

            if (dto.Area <= 0)
                result.Add("Area must be greater than 0");

            // UNIQUE PER FARM
            var excludedId = isUpdate ? (int?)dto.ParcelId : null;

            if (!string.IsNullOrWhiteSpace(dto.Name) &&
                _repo.IsNameExists(dto.TenantId, dto.FarmId, dto.Name, excludedId))
            {
                result.Add("Parcel name already exists in this farm");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(ParcelModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<ParcelModel, ParcelDto>(model);

            var validation = Validate(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Parcel",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(ParcelModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<ParcelModel, ParcelDto>(model);

            var validation = Validate(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var updated = _repo.Update(dto);

            if (updated <= 0)
                return Result<int>.Failure("Update failed (possible RowVersion conflict)");

            _audit.Insert(new AuditDto
            {
                TableName = "Parcel",
                RecordId = model.ParcelId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(updated);
        }

        // =========================
        // DELETE (SOFT)
        // =========================
        public Result<bool> Delete(int parcelId, int tenantId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(parcelId, tenantId);
            if (existing == null)
                return Result<bool>.Failure("Parcel not found");

            _repo.Delete(parcelId, tenantId);

            var check = _repo.GetById(parcelId, tenantId);
            if (check != null)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Parcel",
                RecordId = parcelId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<ParcelModel> GetById(int parcelId, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<ParcelModel>.Failure("Access denied");

            var dto = _repo.GetById(parcelId, tenantId);

            if (dto == null)
                return Result<ParcelModel>.Failure("Parcel not found");

            var model = ReflectionMapper.Map<ParcelDto, ParcelModel>(dto);

            return Result<ParcelModel>.Success(model);
        }


        public Result<ParcelModel> GetByName(string parcelName, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<ParcelModel>.Failure("Access denied");

            var dto = _repo.GetByName(tenantId, parcelName);

            if (dto == null)
                return Result<ParcelModel>.Failure("Parcel not found");

            var model = ReflectionMapper.Map<ParcelDto, ParcelModel>(dto);

            return Result<ParcelModel>.Success(model);
        }



        // =========================
        // GET ALL
        // =========================
        public Result<List<ParcelModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<ParcelModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<ParcelDto, ParcelModel>(dtos);

            return Result<List<ParcelModel>>.Success(models);
        }

        // =========================
        // SEARCH
        // =========================
        public Result<List<ParcelModel>> SearchByName(int tenantId, string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<ParcelModel>>.Failure("Access denied");

            var dtos = _repo.SearchByName(tenantId, name);

            var models = ReflectionMapper.MapList<ParcelDto, ParcelModel>(dtos);

            return Result<List<ParcelModel>>.Success(models);
        }

        // =========================
        // EXISTS
        // =========================
        public Result<bool> IsNameExists(int tenantId, int farmId, string name)
        {
            return Result<bool>.Success(_repo.IsNameExists(tenantId, farmId, name));
        }
    }
}
