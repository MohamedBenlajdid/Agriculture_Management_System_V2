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
    public class TaskAssignmentService
    {
        private readonly TaskAssignmentRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public const string INSERT_PERMISSION = "TASK_ASSIGN_CREATE";
        public const string DELETE_PERMISSION = "TASK_ASSIGN_DELETE";
        public const string VIEW_PERMISSION = "TASK_ASSIGN_VIEW";

        public TaskAssignmentService(
            TaskAssignmentRepository repo,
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
        private ValidationResult ValidateAssignment(int taskId, int workerId)
        {
            var result = new ValidationResult();

            if (taskId <= 0)
                result.Add("Task is required");

            if (workerId <= 0)
                result.Add("Worker is required");

            return result;
        }

        // =========================
        // ASSIGN WORKER TO TASK
        // =========================
        public Result<bool> AssignWorker(int taskId, int workerId)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var validation = ValidateAssignment(taskId, workerId);
            if (!validation.IsSuccess)
                return Result<bool>.FromValidation(validation);

            // prevent duplicates (DB also protects but service adds UX safety)
            var existing = _repo.GetWorkersByTask(taskId)
                                 .Any(x => x.WorkerId == workerId);

            if (existing)
                return Result<bool>.Failure("Worker already assigned to this task");

            var rows = _repo.Insert(taskId, workerId);

            if (rows <= 0)
                return Result<bool>.Failure("Assignment failed");

            _audit.Insert(new AuditDto
            {
                TableName = "TaskAssignment",
                RecordId = taskId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // REMOVE WORKER FROM TASK
        // =========================
        public Result<bool> RemoveWorker(int taskId, int workerId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var rows = _repo.Delete(taskId, workerId);

            if (rows <= 0)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "TaskAssignment",
                RecordId = taskId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET WORKERS BY TASK
        // =========================
        public Result<List<TaskAssignmentModel>> GetWorkersByTask(int taskId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<TaskAssignmentModel>>.Failure("Access denied");

            var dtos = _repo.GetWorkersByTask(taskId);

            return Result<List<TaskAssignmentModel>>.Success(
                ReflectionMapper.MapList<TaskAssignmentDto, TaskAssignmentModel>(dtos)
            );
        }

        // =========================
        // GET TASKS BY WORKER
        // =========================
        public Result<List<TaskAssignmentModel>> GetTasksByWorker(int workerId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<TaskAssignmentModel>>.Failure("Access denied");

            var dtos = _repo.GetTasksByWorker(workerId);

            return Result<List<TaskAssignmentModel>>.Success(
                ReflectionMapper.MapList<TaskAssignmentDto, TaskAssignmentModel>(dtos)
            );
        }

        // =========================
        // GET FULL DASHBOARD
        // =========================
        public Result<List<TaskAssignmentModel>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<TaskAssignmentModel>>.Failure("Access denied");

            var dtos = _repo.GetAll();

            return Result<List<TaskAssignmentModel>>.Success(
                ReflectionMapper.MapList<TaskAssignmentDto, TaskAssignmentModel>(dtos)
            );
        }

        // =========================
        // COUNT WORKERS PER TASK
        // =========================
        public Result<int> CountByTask(int taskId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<int>.Failure("Access denied");

            return Result<int>.Success(_repo.CountByTask(taskId));
        }
    }
}
