using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Utils;
using Agriculture_System_V1_DAL.DTOs;
using Agriculture_System_V1_DAL.Executor;
using Agriculture_System_V1_DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Services
{
    public class UserRoleService
    {
        private readonly UserRoleRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string ASSIGN_PERMISSION = "USER_ROLE_ASSIGN";
        public const string VIEW_PERMISSION = "USER_ROLE_VIEW";

        public UserRoleService(
            UserRoleRepository repo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION (PURE - NO DB)
        // =========================
        private ValidationResult Validate(int userId, List<int> roleIds)
        {
            var result = new ValidationResult();

            if (userId <= 0)
                result.Add("User is required");

            if (roleIds == null || roleIds.Count == 0)
                result.Add("At least one role is required");

            return result;
        }

        // =========================
        // ASSIGN SINGLE ROLE
        // =========================
        public Result<bool> Assign(DbExecutor db, int userId, int roleId)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied");

            if (userId <= 0 || roleId <= 0)
                return Result<bool>.Failure("Invalid data");

            if (_repo.HasRole(db, userId, roleId))
                return Result<bool>.Failure("Role already assigned");

            _repo.Assign( userId, roleId);

            _audit.Insert(new AuditDto
            {
                TableName = "UserRoles",
                RecordId = userId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // BULK ASSIGN
        // =========================
        public Result<bool> BulkAssign(int userId, List<int> roleIds)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var validation = Validate(userId, roleIds);
            if (!validation.IsSuccess)
                return Result<bool>.FromValidation(validation);

            _repo.BulkAssign(userId, roleIds);

            _audit.Insert(new AuditDto
            {
                TableName = "UserRoles",
                RecordId = userId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET ROLES BY USER
        // =========================
        public Result<List<RoleDto>> GetRolesByUser(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<RoleDto>>.Failure("Access denied");

            var data = _repo.GetRolesByUser(userId);

            return Result<List<RoleDto>>.Success(data);
        }

        // =========================
        // GET USERS BY ROLE
        // =========================
        public Result<List<UserDto>> GetUsersByRole(int roleId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<UserDto>>.Failure("Access denied");

            var data = _repo.GetUsersByRole(roleId);

            return Result<List<UserDto>>.Success(data);
        }

        // =========================
        // GET MATRIX
        // =========================
        public Result<List<UserRoleMatrixModel>> GetMatrix(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<UserRoleMatrixModel>>.Failure("Access denied");

            var data = _repo.GetMatrix(userId);

            return Result<List<UserRoleMatrixModel>>.Success(
                ReflectionMapper.MapList<UserRoleMatrixDto, UserRoleMatrixModel>(data)
            );
        }

        public Result<bool> HasRole(DbExecutor db, int userId, int roleId)
        {
            var exists = _repo.HasRole(db, userId, roleId);

            return Result<bool>.Success(exists);
        }
        // =========================
        // REMOVE ROLE
        // =========================
        public Result<bool> Remove(int userId, int roleId)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied");

            _repo.Remove(userId, roleId);

            _audit.Insert(new AuditDto
            {
                TableName = "UserRoles",
                RecordId = userId,
                ActionType = "REMOVE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }
    }
}
