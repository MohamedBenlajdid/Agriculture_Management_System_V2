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

    public enum TaskType
    {
        Unknown = 0,

        Irrigation = 1,
        Fertilization = 2,
        Plowing = 3,
        Sowing = 4,
        Spraying = 5,
        Harvesting = 6,
        Maintenance = 7,
        Inspection = 8
    }


    public enum TaskStatus
    {
        Unknown = 0,

        Pending = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4,
        Postponed = 5
    }


    public class TaskService
    {
        private readonly TaskRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public const string INSERT_PERMISSION = "TASK_CREATE";
        public const string UPDATE_PERMISSION = "TASK_UPDATE";
        public const string DELETE_PERMISSION = "TASK_DELETE";
        public const string VIEW_PERMISSION = "TASK_VIEW";

        public TaskService(
            TaskRepository repo,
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
        private ValidationResult ValidateTask(TaskDto dto)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.ParcelId <= 0)
                result.Add("Parcel is required");

            if (dto.PlantingId <= 0)
                result.Add("Planting is required");

            if (dto.TaskTypeId <= 0)
                result.Add("Task type is required");

            if (dto.ScheduledDate == default)
                result.Add("Scheduled date is required");

            if (dto.StatusId < 0)
                result.Add("Status is required");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(TaskModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<TaskModel, TaskDto>(model);

            var validation = ValidateTask(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Failed to create task");

            _audit.Insert(new AuditDto
            {
                TableName = "Task",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(TaskModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<TaskModel, TaskDto>(model);

            var validation = ValidateTask(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed or no changes");

            _audit.Insert(new AuditDto
            {
                TableName = "Task",
                RecordId = model.TaskId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int id)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id);
            if (existing == null)
                return Result<bool>.Failure("Task not found");

            var rows = _repo.Delete(id);

            if (rows <= 0)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Task",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<TaskModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<TaskModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<TaskModel>.Failure("Task not found");

            return Result<TaskModel>.Success(
                ReflectionMapper.Map<TaskDto, TaskModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<TaskModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<TaskModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            return Result<List<TaskModel>>.Success(
                ReflectionMapper.MapList<TaskDto, TaskModel>(dtos)
            );
        }

        // =========================
        // GET BY PARCEL
        // =========================
        public Result<List<TaskModel>> GetByParcel(int parcelId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<TaskModel>>.Failure("Access denied");

            var dtos = _repo.GetByParcel(parcelId);

            return Result<List<TaskModel>>.Success(
                ReflectionMapper.MapList<TaskDto, TaskModel>(dtos)
            );
        }

        // =========================
        // GET BY PLANTING
        // =========================
        public Result<List<TaskModel>> GetByPlanting(int plantingId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<TaskModel>>.Failure("Access denied");

            var dtos = _repo.GetByPlanting(plantingId);

            return Result<List<TaskModel>>.Success(
                ReflectionMapper.MapList<TaskDto, TaskModel>(dtos)
            );
        }
    }
}
