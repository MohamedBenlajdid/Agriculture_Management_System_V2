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
    public class UserOverridePermissionService
    {
        private readonly UserOverridePermissionRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string OVERRIDE_PERMISSION = "USER_OVERRIDE_PERMISSION";
        public const string VIEW_PERMISSION = "USER_OVERRIDE_VIEW";

        public UserOverridePermissionService(
            UserOverridePermissionRepository repo,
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
        private ValidationResult Validate(int userId, int permissionId)
        {
            var result = new ValidationResult();

            if (userId <= 0)
                result.Add("User is required");

            if (permissionId <= 0)
                result.Add("Permission is required");

            return result;
        }

        // =========================
        // SET (INSERT OR UPDATE)
        // =========================
        public Result<bool> Set(int userId, int permissionId, bool isAllowed)
        {
            if (!_currentUser.HasPermission(OVERRIDE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var validation = Validate(userId, permissionId);
            if (!validation.IsSuccess)
                return Result<bool>.FromValidation(validation);

            _repo.Set(userId, permissionId, isAllowed);

            _audit.Insert(new AuditDto
            {
                TableName = "UserOverridePermissions",
                RecordId = userId,
                ActionType = "SET_OVERRIDE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // REMOVE OVERRIDE
        // =========================
        public Result<bool> Remove(int userId, int permissionId)
        {
            if (!_currentUser.HasPermission(OVERRIDE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            _repo.Remove(userId, permissionId);

            _audit.Insert(new AuditDto
            {
                TableName = "UserOverridePermissions",
                RecordId = userId,
                ActionType = "REMOVE_OVERRIDE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY USER
        // =========================
        public Result<List<UserOverridePermissionDto>> GetByUser(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<UserOverridePermissionDto>>.Failure("Access denied");

            var data = _repo.GetByUser(userId);

            return Result<List<UserOverridePermissionDto>>.Success(data);
        }

        // =========================
        // GET MATRIX
        // =========================
        public Result<List<UserOverrideMatrixModel>> GetMatrix(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result < List<UserOverrideMatrixModel>>.Failure("Access denied");

            var data = _repo.GetMatrix(userId);

            return Result<List<UserOverrideMatrixModel>>.Success(
                ReflectionMapper.MapList<UserOverrideMatrixDto, UserOverrideMatrixModel>(data)
            );
        }

        // =========================
        // CHECK OVERRIDE
        // =========================
        public Result<bool> Check(int userId, int permissionId)
        {
            var result = _repo.UserOverride_Check(userId, permissionId);
            return Result<bool>.Success(result);
        }
    }
}
