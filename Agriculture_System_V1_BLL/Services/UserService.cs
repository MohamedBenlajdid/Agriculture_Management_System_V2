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
    public class UserService
    {
        private readonly UserRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string INSERT_PERMISSION = "USER_CREATE";
        public const string UPDATE_PERMISSION = "USER_UPDATE";
        public const string DELETE_PERMISSION = "USER_DELETE";
        public const string VIEW_PERMISSION = "USER_VIEW";

        public UserService(
            UserRepository repo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION (DB REQUIRED)
        // =========================
        private ValidationResult ValidateUser(DbExecutor db, UserDto dto, bool isUpdate)
        {
            var result = new ValidationResult();

            if (dto.PersonId <= 0)
                result.Add("Person is required");

            if (string.IsNullOrWhiteSpace(dto.Username))
                result.Add("Username is required");

            if (string.IsNullOrWhiteSpace(dto.PasswordHash))
                result.Add("Password is required");

            dto.Username = dto.Username?.Trim().ToLower();

            var excludedId = isUpdate ? (int?)dto.UserId : null;

            if (_repo.IsUsernameExists(db, dto.Username, excludedId))
                result.Add("Username already exists");

            return result;
        }

        // =========================
        // INSERT (DB REQUIRED ONLY FOR VALIDATION)
        // =========================
        public Result<int> Insert(DbExecutor db, UserModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<UserModel, UserDto>(model);
            dto.PasswordHash = PasswordHasher.Hash(model.Password);

            var validation = ValidateUser(db, dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            // Repo handles DB internally
            var userId = _repo.Insert(dto);

            if (userId <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Users",
                RecordId = userId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(userId);
        }

        // =========================
        // UPDATE (DB REQUIRED ONLY FOR VALIDATION)
        // =========================
        public Result<int> Update(DbExecutor db, UserModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<UserModel, UserDto>(model);

            if (!string.IsNullOrWhiteSpace(model.Password))
                dto.PasswordHash = PasswordHasher.Hash(model.Password);

            var validation = ValidateUser(db, dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            // Repo handles DB internally
            var affectedId = _repo.Update(dto);

            if (affectedId <= 0)
                return Result<int>.Failure("Update failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Users",
                RecordId = model.UserId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(affectedId);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<UserModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<UserModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<UserModel>.Failure("User not found");

            return Result<UserModel>.Success(
                ReflectionMapper.Map<UserDto, UserModel>(dto)
            );
        }

        // =========================
        // GET BY USERNAME
        // =========================
        public Result<UserModel> GetByUsername(string username)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<UserModel>.Failure("Access denied");

            var dto = _repo.GetByUsername(username);

            if (dto == null)
                return Result<UserModel>.Failure("User not found");

            return Result<UserModel>.Success(
                ReflectionMapper.Map<UserDto, UserModel>(dto)
            );
        }

        // =========================
        // LOGIN
        // =========================
        public Result<UserModel> Login(string username, string password)
        {
            var passwordHash = PasswordHasher.Hash(password);

            var dto = _repo.Login(username, passwordHash);

            if (dto == null)
                return Result<UserModel>.Failure("Invalid credentials");

            return Result<UserModel>.Success(
                ReflectionMapper.Map<UserDto, UserModel>(dto)
            );
        }

        // =========================
        // PERMISSIONS
        // =========================
        public Result<List<PermissionDto>> GetEffectivePermissions(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<PermissionDto>>.Failure("Access denied");

            var perms = _repo.GetEffectivePermissions(userId);

            return Result<List<PermissionDto>>.Success(perms);
        }

        // =========================
        // CHECK USERNAME EXISTS
        // =========================
        public Result<bool> IsUsernameExists(DbExecutor db, string username)
        {
            return Result<bool>.Success(
                _repo.IsUsernameExists(db, username)
            );
        }
    }
}
