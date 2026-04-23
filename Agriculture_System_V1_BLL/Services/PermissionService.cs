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
    public class PermissionService
    {
        private readonly PermissionRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string INSERT_PERMISSION = "PERMISSION_CREATE";
        public const string UPDATE_PERMISSION = "PERMISSION_UPDATE";
        public const string DELETE_PERMISSION = "PERMISSION_DELETE";
        public const string VIEW_PERMISSION = "PERMISSION_VIEW";

        public PermissionService(
            PermissionRepository repo,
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
        private ValidationResult ValidatePermission(PermissionDto dto, bool isUpdate)
        {
            var result = new ValidationResult();

            // REQUIRED
            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Permission name is required");

            if (string.IsNullOrWhiteSpace(dto.Code))
                result.Add("Permission code is required");

            if (string.IsNullOrWhiteSpace(dto.Category))
                result.Add("Permission category is required");

            // FORMAT NORMALIZATION
            dto.Code = dto.Code?.Trim().ToUpper();

            // UNIQUE
            var excludedId = isUpdate ? (int?)dto.PermissionId : null;

            if (_repo.IsCodeExists(dto.Code, excludedId))
                result.Add("Permission code already exists");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(PermissionModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<PermissionModel, PermissionDto>(model);

            var validation = ValidatePermission(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Permissions",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(PermissionModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var dto = ReflectionMapper.Map<PermissionModel, PermissionDto>(model);

            var validation = ValidatePermission(dto, true);
            if (!validation.IsSuccess)
                return Result<bool>.FromValidation(validation);

            var affected = _repo.Update(dto);

            if (affected <= 0)
                return Result<bool>.Failure("Update failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Permissions",
                RecordId = model.PermissionId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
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
                return Result<bool>.Failure("Permission not found");

            _repo.Delete(id);

            var check = _repo.GetById(id);
            if (check != null)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Permissions",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<PermissionModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<PermissionModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<PermissionModel>.Failure("Permission not found");

            return Result<PermissionModel>.Success(
                ReflectionMapper.Map<PermissionDto, PermissionModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<PermissionModel>> GetAll(int page, int size)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<PermissionModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(page, size);

            return Result<List<PermissionModel>>.Success(
                ReflectionMapper.MapList<PermissionDto, PermissionModel>(dtos)
            );
        }

        // =========================
        // GET BY CODE
        // =========================
        public Result<PermissionModel> GetByCode(string code)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<PermissionModel>.Failure("Access denied");

            var dto = _repo.GetByCode(code);

            if (dto == null)
                return Result<PermissionModel>.Failure("Permission not found");

            return Result<PermissionModel>.Success(
                ReflectionMapper.Map<PermissionDto, PermissionModel>(dto)
            );
        }

        // =========================
        // GET BY CATEGORY
        // =========================
        public Result<List<PermissionModel>> GetByCategory(string category)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<PermissionModel>>.Failure("Access denied");

            var dtos = _repo.GetByCategory(category);

            return Result<List<PermissionModel>>.Success(
                ReflectionMapper.MapList<PermissionDto, PermissionModel>(dtos)
            );
        }

        // =========================
        // EXISTS
        // =========================
        public Result<bool> IsCodeExists(string code)
        {
            return Result<bool>.Success(_repo.IsCodeExists(code));
        }
    }
}
