using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Utils;
using Agriculture_System_V1_DAL.ConnectionString;
using Agriculture_System_V1_DAL.DTOs;
using Agriculture_System_V1_DAL.Executor;
using Agriculture_System_V1_DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Services
{
    public class WorkerService
    {
        private readonly WorkerRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public const string INSERT_PERMISSION = "WORKER_CREATE";
        public const string UPDATE_PERMISSION = "WORKER_UPDATE";
        public const string DELETE_PERMISSION = "WORKER_DELETE";
        public const string VIEW_PERMISSION = "WORKER_VIEW";

        public WorkerService(
            WorkerRepository repo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION (DB INCLUDED)
        // =========================
        private ValidationResult ValidateWorker(WorkerDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.FarmId <= 0)
                result.Add("Farm is required");

            if (string.IsNullOrWhiteSpace(dto.FullName))
                result.Add("Worker name is required");

            var excludedId = isUpdate ? (int?)dto.WorkerId : null;

            if (!string.IsNullOrWhiteSpace(dto.FullName) &&
                _repo.IsFullNameExists(dto.TenantId, dto.FarmId, dto.FullName, excludedId))
            {
                result.Add("Worker name already exists in this farm");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(WorkerModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<WorkerModel, WorkerDto>(model);

            var validation = ValidateWorker(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Failed to create worker");

            _audit.Insert(new AuditDto
            {
                TableName = "Worker",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(WorkerModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<WorkerModel, WorkerDto>(model);

            var validation = ValidateWorker(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var updated = _repo.Update(dto);

            if (updated == null)
                return Result<int>.Failure("Update failed or no changes");

            _audit.Insert(new AuditDto
            {
                TableName = "Worker",
                RecordId = model.WorkerId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(updated.WorkerId);
        }

        // =========================
        // DELETE (SOFT DELETE)
        // =========================
        public Result<bool> Delete(int id)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id);
            if (existing == null)
                return Result<bool>.Failure("Worker not found");

            _repo.Delete(id);

            _audit.Insert(new AuditDto
            {
                TableName = "Worker",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<WorkerModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<WorkerModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<WorkerModel>.Failure("Worker not found");

            return Result<WorkerModel>.Success(
                ReflectionMapper.Map<WorkerDto, WorkerModel>(dto)
            );
        }


        public Result<WorkerModel> GetByFullName(string fullname)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<WorkerModel>.Failure("Access denied");

            var dto = _repo.GetByFullName(fullname);

            if (dto == null)
                return Result<WorkerModel>.Failure("Worker not found");

            return Result<WorkerModel>.Success(
                ReflectionMapper.Map<WorkerDto, WorkerModel>(dto)
            );
        }


        // =========================
        // GET ALL
        // =========================
        public Result<List<WorkerModel>> GetAll(int tenantId, int farmId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<WorkerModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId, farmId);

            return Result<List<WorkerModel>>.Success(
                ReflectionMapper.MapList<WorkerDto, WorkerModel>(dtos)
            );
        }

        // =========================
        // SEARCH
        // =========================
        public Result<List<WorkerModel>> Search(int tenantId, int farmId, string keyword)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<WorkerModel>>.Failure("Access denied");

            var dtos = _repo.Search(tenantId, farmId, keyword);

            return Result<List<WorkerModel>>.Success(
                ReflectionMapper.MapList<WorkerDto, WorkerModel>(dtos)
            );
        }

        // =========================
        // EXISTS CHECK (DB INCLUDED)
        // =========================
        public Result<bool> IsFullNameExists(int tenantId, int farmId, string fullName)
        {
            return Result<bool>.Success(
                _repo.IsFullNameExists(tenantId, farmId, fullName)
            );
        }
    }
}
