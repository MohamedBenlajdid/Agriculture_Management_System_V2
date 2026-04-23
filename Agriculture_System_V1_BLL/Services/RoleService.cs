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
    public class RoleService
    {
        private readonly RoleRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string INSERT_PERMISSION = "ROLE_CREATE";
        public const string UPDATE_PERMISSION = "ROLE_UPDATE";
        public const string DELETE_PERMISSION = "ROLE_DELETE";
        public const string VIEW_PERMISSION = "ROLE_VIEW";

        public RoleService(
            RoleRepository repo,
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
        private ValidationResult ValidateRole(RoleDto dto, bool isUpdate)
        {
            var result = new ValidationResult();

            // REQUIRED
            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Role name is required");

            // FORMAT / CLEANUP
            dto.Name = dto.Name?.Trim();

            // UNIQUE
            var excludedId = isUpdate ? (int?)dto.RoleId : null;

            if (_repo.IsNameExists(dto.Name, excludedId))
                result.Add("Role name already exists");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(RoleModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<RoleModel, RoleDto>(model);

            var validation = ValidateRole(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var roleId = _repo.Insert(dto);

            if (roleId <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Roles",
                RecordId = roleId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(roleId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(RoleModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var dto = ReflectionMapper.Map<RoleModel, RoleDto>(model);

            var validation = ValidateRole(dto, true);
            if (!validation.IsSuccess)
                return Result<bool>.FromValidation(validation);

            var affected = _repo.Update(dto);

            if (affected <= 0)
                return Result<bool>.Failure("Update failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Roles",
                RecordId = model.RoleId,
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
                return Result<bool>.Failure("Role not found");

            _repo.Delete(id);

            var check = _repo.GetById(id);
            if (check != null)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Roles",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<RoleModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<RoleModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<RoleModel>.Failure("Role not found");

            return Result<RoleModel>.Success(
                ReflectionMapper.Map<RoleDto, RoleModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<RoleModel>> GetAll(int page, int size)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<RoleModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(page, size);

            return Result<List<RoleModel>>.Success(
                ReflectionMapper.MapList<RoleDto, RoleModel>(dtos)
            );
        }

        // =========================
        // GET ACTIVE (COMBO)
        // =========================
        public Result<List<RoleModel>> GetAllActive()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<RoleModel>>.Failure("Access denied");

            var dtos = _repo.GetAllActive();

            return Result<List<RoleModel>>.Success(
                ReflectionMapper.MapList<RoleDto, RoleModel>(dtos)
            );
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<RoleModel> GetByName(string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<RoleModel>.Failure("Access denied");

            var dto = _repo.GetByName(name);

            if (dto == null)
                return Result<RoleModel>.Failure("Role not found");

            return Result<RoleModel>.Success(
                ReflectionMapper.Map<RoleDto, RoleModel>(dto)
            );
        }

        // =========================
        // EXISTS
        // =========================
        public Result<bool> IsNameExists(string name)
        {
            return Result<bool>.Success(_repo.IsNameExists(name));
        }
    }
}
