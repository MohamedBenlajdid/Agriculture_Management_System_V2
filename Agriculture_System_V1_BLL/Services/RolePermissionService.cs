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
    public class RolePermissionService
    {
        private readonly RolePermissionRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string ASSIGN_PERMISSION = "ROLE_PERMISSION_ASSIGN";
        public const string VIEW_PERMISSION = "ROLE_PERMISSION_VIEW";

        public RolePermissionService(
            RolePermissionRepository repo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION (LIGHT)
        // =========================
        private ValidationResult Validate(int roleId, List<int> permissionIds)
        {
            var result = new ValidationResult();

            if (roleId <= 0)
                result.Add("Role is required");

            if (permissionIds == null || permissionIds.Count == 0)
                result.Add("At least one permission is required");

            return result;
        }

        // =========================
        // ASSIGN SINGLE
        // =========================
        public Result<bool> Assign(int roleId, int permissionId)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied");

            if (roleId <= 0 || permissionId <= 0)
                return Result<bool>.Failure("Invalid data");

            if (_repo.IsAssigned(roleId, permissionId))
                return Result<bool>.Failure("Permission already assigned");

            _repo.Assign(roleId, permissionId);

            _audit.Insert(new AuditDto
            {
                TableName = "RolePermissions",
                RecordId = roleId,
                ActionType = "ASSIGN_PERMISSION",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // BULK ASSIGN (REPLACE ALL)
        // =========================
        public Result<bool> BulkAssign(int roleId, List<int> permissionIds)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var validation = Validate(roleId, permissionIds);
            if (!validation.IsSuccess)
                return Result<bool>.FromValidation(validation);

            _repo.BulkAssign(roleId, permissionIds);

            _audit.Insert(new AuditDto
            {
                TableName = "RolePermissions",
                RecordId = roleId,
                ActionType = "BULK_ASSIGN",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ROLE
        // =========================
        public Result<List<PermissionDto>> GetByRole(int roleId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result < List<PermissionDto>>.Failure("Access denied");

            var data = _repo.GetByRole(roleId);

            return Result<List<PermissionDto>>.Success(data);
        }

        // =========================
        // GET MATRIX
        // =========================
        public Result<List<RolePermissionMatrixModel>> GetMatrix(int roleId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result < List<RolePermissionMatrixModel>>.Failure("Access denied");

            var data = _repo.GetMatrix(roleId);

            return Result<List<RolePermissionMatrixModel>>.Success(
                ReflectionMapper.MapList<RolePermissionMatrixDto, RolePermissionMatrixModel>(data)
            );
        }

        // =========================
        // CHECK ASSIGNED
        // =========================
        public Result<bool> IsAssigned(int roleId, int permissionId)
        {
            var exists = _repo.IsAssigned(roleId, permissionId);
            return Result<bool>.Success(exists);
        }

        // =========================
        // REMOVE
        // =========================
        public Result<bool> Remove(int roleId, int permissionId)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied");

            _repo.Remove(roleId, permissionId);

            _audit.Insert(new AuditDto
            {
                TableName = "RolePermissions",
                RecordId = roleId,
                ActionType = "REMOVE_PERMISSION",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }
    }
}
