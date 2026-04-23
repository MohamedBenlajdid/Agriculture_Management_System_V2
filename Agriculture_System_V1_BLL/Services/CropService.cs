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
    public class CropService
    {
        private readonly CropRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string INSERT_PERMISSION = "CROP_CREATE";
        public const string UPDATE_PERMISSION = "CROP_UPDATE";
        public const string DELETE_PERMISSION = "CROP_DELETE";
        public const string VIEW_PERMISSION = "CROP_VIEW";

        public CropService(
            CropRepository repo,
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
        private ValidationResult Validate(CropDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Crop name is required");

            if (string.IsNullOrWhiteSpace(dto.DefaultUnit))
                result.Add("Default unit is required");

            var excludedId = isUpdate ? (int?)dto.CropId : null;

            if (!string.IsNullOrWhiteSpace(dto.Name) &&
                _repo.IsNameExists(dto.TenantId, dto.Name, excludedId))
            {
                result.Add("Crop name already exists");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(CropModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<CropModel, CropDto>(model);

            var validation = Validate(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Crop",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(CropModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<CropModel, CropDto>(model);

            var validation = Validate(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Crop",
                RecordId = model.CropId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int cropId, int tenantId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(cropId, tenantId);
            if (existing == null)
                return Result<bool>.Failure("Crop not found");

            _repo.Delete(cropId, tenantId);

            _audit.Insert(new AuditDto
            {
                TableName = "Crop",
                RecordId = cropId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<CropModel> GetById(int id, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<CropModel>.Failure("Access denied");

            var dto = _repo.GetById(id, tenantId);

            if (dto == null)
                return Result<CropModel>.Failure("Not found");

            var model = ReflectionMapper.Map<CropDto, CropModel>(dto);

            return Result<CropModel>.Success(model);
        }


        public Result<CropModel> GetByName(string CropName, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<CropModel>.Failure("Access denied");

            var dto = _repo.GetByName(tenantId, CropName);

            if (dto == null)
                return Result<CropModel>.Failure("Not found");

            var model = ReflectionMapper.Map<CropDto, CropModel>(dto);

            return Result<CropModel>.Success(model);
        }


        // =========================
        // GET ALL
        // =========================
        public Result<List<CropModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<CropModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<CropDto, CropModel>(dtos);

            return Result<List<CropModel>>.Success(models);
        }

        // =========================
        // SEARCH
        // =========================
        public Result<List<CropModel>> Search(int tenantId, string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<CropModel>>.Failure("Access denied");

            var dtos = _repo.SearchByName(tenantId, name);

            var models = ReflectionMapper.MapList<CropDto, CropModel>(dtos);

            return Result<List<CropModel>>.Success(models);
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
