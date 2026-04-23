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
    public class AttendanceService
    {
        private readonly AttendanceRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public const string INSERT_PERMISSION = "ATTENDANCE_CREATE";
        public const string UPDATE_PERMISSION = "ATTENDANCE_UPDATE";
        public const string DELETE_PERMISSION = "ATTENDANCE_DELETE";
        public const string VIEW_PERMISSION = "ATTENDANCE_VIEW";

        public AttendanceService(
            AttendanceRepository repo,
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
        private ValidationResult ValidateAttendance(AttendanceDto dto)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.WorkerId <= 0)
                result.Add("Worker is required");

            if (dto.WorkDate == default)
                result.Add("Work date is required");

            if (dto.HoursWorked <= 0)
                result.Add("Hours worked must be greater than 0");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(AttendanceModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<AttendanceModel, AttendanceDto>(model);

            var validation = ValidateAttendance(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Failed to create attendance");

            _audit.Insert(new AuditDto
            {
                TableName = "Attendance",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(AttendanceModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<AttendanceModel, AttendanceDto>(model);

            var validation = ValidateAttendance(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed or no changes");

            _audit.Insert(new AuditDto
            {
                TableName = "Attendance",
                RecordId = model.AttendanceId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE (soft delete)
        // =========================
        public Result<bool> Delete(int id)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id);
            if (existing == null)
                return Result<bool>.Failure("Attendance not found");

            var rows = _repo.Delete(id);

            if (rows <= 0)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Attendance",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<AttendanceModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<AttendanceModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<AttendanceModel>.Failure("Attendance not found");

            return Result<AttendanceModel>.Success(
                ReflectionMapper.Map<AttendanceDto, AttendanceModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<AttendanceModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<AttendanceModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            return Result<List<AttendanceModel>>.Success(
                ReflectionMapper.MapList<AttendanceDto, AttendanceModel>(dtos)
            );
        }

        // =========================
        // GET BY WORKER
        // =========================
        public Result<List<AttendanceModel>> GetByWorker(int workerId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<AttendanceModel>>.Failure("Access denied");

            var dtos = _repo.GetByWorker(workerId);

            return Result<List<AttendanceModel>>.Success(
                ReflectionMapper.MapList<AttendanceDto, AttendanceModel>(dtos)
            );
        }

        // =========================
        // GET BY DATE RANGE (PAYROLL)
        // =========================
        public Result<List<AttendanceModel>> GetByDateRange(int tenantId, DateTime startDate, DateTime endDate)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<AttendanceModel>>.Failure("Access denied");

            var dtos = _repo.GetByDateRange(tenantId, startDate, endDate);

            return Result<List<AttendanceModel>>.Success(
                ReflectionMapper.MapList<AttendanceDto, AttendanceModel>(dtos)
            );
        }
    }
}
