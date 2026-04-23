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
    public class FarmService
    {
        private readonly FarmRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string INSERT_PERMISSION = "FARM_CREATE";
        public const string UPDATE_PERMISSION = "FARM_UPDATE";
        public const string DELETE_PERMISSION = "FARM_DELETE";
        public const string VIEW_PERMISSION = "FARM_VIEW";

        public FarmService(
            FarmRepository repo,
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
        private ValidationResult ValidateFarm(FarmDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            // REQUIRED
            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Farm name is required");

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            // UNIQUE PER TENANT
            var excludedId = isUpdate ? (int?)dto.FarmId : null;

            if (!string.IsNullOrWhiteSpace(dto.Name) &&
                _repo.IsNameExists(dto.TenantId, dto.Name, excludedId))
            {
                result.Add("Farm name already exists for this tenant");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(FarmModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<FarmModel, FarmDto>(model);

            var validation = ValidateFarm(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var farmId = _repo.Insert(dto);

            if (farmId <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Farm",
                RecordId = farmId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(farmId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(FarmModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<FarmModel, FarmDto>(model);

            var validation = ValidateFarm(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var updated = _repo.Update(dto);

            if (updated <= 0)
                return Result<int>.Failure("Update failed (maybe RowVersion conflict)");

            _audit.Insert(new AuditDto
            {
                TableName = "Farm",
                RecordId = model.FarmId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(updated);
        }

        // =========================
        // DELETE (SOFT)
        // =========================
        public Result<bool> Delete(int farmId, int tenantId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(farmId, tenantId);
            if (existing == null)
                return Result<bool>.Failure("Farm not found");

            _repo.Delete(farmId, tenantId);

            var check = _repo.GetById(farmId, tenantId);
            if (check != null)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Farm",
                RecordId = farmId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<FarmModel> GetById(int farmId, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<FarmModel>.Failure("Access denied");

            var dto = _repo.GetById(farmId, tenantId);

            if (dto == null)
                return Result<FarmModel>.Failure("Farm not found");

            var model = ReflectionMapper.Map<FarmDto, FarmModel>(dto);

            return Result<FarmModel>.Success(model);
        }


        public Result<FarmModel> GetByName(string farmName, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<FarmModel>.Failure("Access denied");

            var dto = _repo.GetByName(tenantId, farmName);

            if (dto == null)
                return Result<FarmModel>.Failure("Farm not found");

            var model = ReflectionMapper.Map<FarmDto, FarmModel>(dto);

            return Result<FarmModel>.Success(model);
        }



        // =========================
        // GET ALL
        // =========================
        public Result<List<FarmModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<FarmModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<FarmDto, FarmModel>(dtos);

            return Result<List<FarmModel>>.Success(models);
        }

        // =========================
        // SEARCH
        // =========================
        public Result<List<FarmModel>> SearchByName(int tenantId, string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<FarmModel>>.Failure("Access denied");

            var dtos = _repo.SearchByName(tenantId, name);

            var models = ReflectionMapper.MapList<FarmDto, FarmModel>(dtos);

            return Result<List<FarmModel>>.Success(models);
        }

        // =========================
        // EXISTS
        // =========================
        public Result<bool> IsNameExists(int tenantId, string name)
        {
            return Result<bool>.Success(_repo.IsNameExists(tenantId, name));
        }
    }
}
