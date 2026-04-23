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
    public class HarvestService
    {
        private readonly HarvestRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string INSERT_PERMISSION = "HARVEST_CREATE";
        public const string UPDATE_PERMISSION = "HARVEST_UPDATE";
        public const string DELETE_PERMISSION = "HARVEST_DELETE";
        public const string VIEW_PERMISSION = "HARVEST_VIEW";

        public HarvestService(
            HarvestRepository repo,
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
        private ValidationResult Validate(HarvestDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.PlantingId <= 0)
                result.Add("Planting is required");

            if (dto.Quantity <= 0)
                result.Add("Quantity must be greater than 0");

            if (string.IsNullOrWhiteSpace(dto.Unit))
                result.Add("Unit is required");

            if (dto.HarvestDate == default)
                result.Add("Harvest date is required");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(HarvestModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<HarvestModel, HarvestDto>(model);

            var validation = Validate(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Harvest",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(HarvestModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<HarvestModel, HarvestDto>(model);

            var validation = Validate(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed (concurrency conflict or no change)");

            _audit.Insert(new AuditDto
            {
                TableName = "Harvest",
                RecordId = model.HarvestId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int harvestId, int tenantId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(harvestId, tenantId);
            if (existing == null)
                return Result<bool>.Failure("Harvest not found");

            _repo.Delete(harvestId, tenantId);

            _audit.Insert(new AuditDto
            {
                TableName = "Harvest",
                RecordId = harvestId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<HarvestModel> GetById(int harvestId, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<HarvestModel>.Failure("Access denied");

            var dto = _repo.GetById(harvestId, tenantId);

            if (dto == null)
                return Result<HarvestModel>.Failure("Harvest not found");

            var model = ReflectionMapper.Map<HarvestDto, HarvestModel>(dto);

            return Result<HarvestModel>.Success(model);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<HarvestModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<HarvestModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<HarvestDto, HarvestModel>(dtos);

            return Result<List<HarvestModel>>.Success(models);
        }

        // =========================
        // FILTERS
        // =========================
        public Result<List<HarvestModel>> GetByPlanting(int tenantId, int plantingId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<HarvestModel>>.Failure("Access denied");

            var dtos = _repo.GetByPlanting(tenantId, plantingId);

            return Result<List<HarvestModel>>.Success(
                ReflectionMapper.MapList<HarvestDto, HarvestModel>(dtos)
            );
        }

        public Result<List<HarvestModel>> GetByDateRange(int tenantId, DateTime from, DateTime to)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<HarvestModel>>.Failure("Access denied");

            var dtos = _repo.GetByDateRange(tenantId, from, to);

            return Result<List<HarvestModel>>.Success(
                ReflectionMapper.MapList<HarvestDto, HarvestModel>(dtos)
            );
        }
    }
}
