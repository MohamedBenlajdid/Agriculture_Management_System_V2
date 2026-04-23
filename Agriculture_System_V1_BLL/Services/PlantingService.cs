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
    public enum PlantingStatus : int
    {
        Draft = 0,
        Planned = 1,
        Active = 2,
        Harvested = 3,
        Cancelled = 4
    }


    public class PlantingService
    {
        private readonly PlantingRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string INSERT_PERMISSION = "PLANTING_CREATE";
        public const string UPDATE_PERMISSION = "PLANTING_UPDATE";
        public const string DELETE_PERMISSION = "PLANTING_DELETE";
        public const string VIEW_PERMISSION = "PLANTING_VIEW";

        public PlantingService(
            PlantingRepository repo,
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
        private ValidationResult Validate(PlantingDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.ParcelId <= 0)
                result.Add("Parcel is required");

            if (dto.CropId <= 0)
                result.Add("Crop is required");

            if (dto.StartDate == default)
                result.Add("Start date is required");

            if (dto.EndDate != null && dto.EndDate < dto.StartDate)
                result.Add("End date cannot be before start date");

            // =========================
            // BUSINESS RULE: OVERLAP
            // =========================
            var excludeId = isUpdate ? (int?)dto.PlantingId : null;

            if (_repo.HasOverlap(dto.TenantId, dto.ParcelId, dto.StartDate, dto.EndDate ?? dto.StartDate, excludeId))
            {
                result.Add("This parcel already has an overlapping planting period");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(PlantingModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<PlantingModel, PlantingDto>(model);

            var validation = Validate(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Planting",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(PlantingModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<PlantingModel, PlantingDto>(model);

            var validation = Validate(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed (possible concurrency conflict)");

            _audit.Insert(new AuditDto
            {
                TableName = "Planting",
                RecordId = model.PlantingId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int plantingId, int tenantId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(plantingId, tenantId);
            if (existing == null)
                return Result<bool>.Failure("Planting not found");

            _repo.Delete(plantingId, tenantId);

            _audit.Insert(new AuditDto
            {
                TableName = "Planting",
                RecordId = plantingId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<PlantingModel> GetById(int plantingId, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<PlantingModel>.Failure("Access denied");

            var dto = _repo.GetById(plantingId, tenantId);

            if (dto == null)
                return Result<PlantingModel>.Failure("Not found");

            var model = ReflectionMapper.Map<PlantingDto, PlantingModel>(dto);

            return Result<PlantingModel>.Success(model);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<PlantingModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<PlantingModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<PlantingDto, PlantingModel>(dtos);

            return Result<List<PlantingModel>>.Success(models);
        }

        // =========================
        // FILTERS
        // =========================
        public Result<List<PlantingModel>> GetByStatus(int tenantId, int statusId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<PlantingModel>>.Failure("Access denied");

            var dtos = _repo.GetByStatus(tenantId, statusId);

            return Result<List<PlantingModel>>.Success(
                ReflectionMapper.MapList<PlantingDto, PlantingModel>(dtos)
            );
        }

        public Result<List<PlantingModel>> GetActive(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<PlantingModel>>.Failure("Access denied");

            var dtos = _repo.GetActive(tenantId);

            return Result<List<PlantingModel>>.Success(
                ReflectionMapper.MapList<PlantingDto, PlantingModel>(dtos)
            );
        }
    }
}
