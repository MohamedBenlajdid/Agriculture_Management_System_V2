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
    public class TenantService
    {
        private readonly TenantRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public const string INSERT_PERMISSION = "TENANT_CREATE";
        public const string UPDATE_PERMISSION = "TENANT_UPDATE";
        public const string DELETE_PERMISSION = "TENANT_DELETE";
        public const string VIEW_PERMISSION = "TENANT_VIEW";

        public TenantService(
            TenantRepository repo,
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
        private ValidationResult ValidateTenant( TenantDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Tenant name is required");

            var excludedId = isUpdate ? (int?)dto.TenantId : null;

            if (!string.IsNullOrWhiteSpace(dto.Name) &&
                _repo.IsNameExists(db, dto.Name, excludedId))
            {
                result.Add("Tenant name already exists");
            }

            return result;
        }

        // =========================
        // INSERT (DB REQUIRED)
        // =========================
        public Result<int> Insert( TenantModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<TenantModel, TenantDto>(model);

            var validation = ValidateTenant( dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var tenantId = _repo.Insert(dto);

            if (tenantId <= 0)
                return Result<int>.Failure("Failed to create tenant");

            _audit.Insert(new AuditDto
            {
                TableName = "Tenant",
                RecordId = tenantId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(tenantId);
        }

        // =========================
        // UPDATE (DB REQUIRED)
        // =========================
        public Result<int> Update( TenantModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<TenantModel, TenantDto>(model);

            var validation = ValidateTenant( dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var updated = _repo.Update(dto);

            if (updated <= 0)
                return Result<int>.Failure("Update failed or no changes");

            _audit.Insert(new AuditDto
            {
                TableName = "Tenant",
                RecordId = model.TenantId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(updated);
        }

        // =========================
        // DELETE (NO DB PARAM AS YOU DID NOT REQUEST CHANGE)
        // =========================
        public Result<bool> Delete(int id)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id);
            if (existing == null)
                return Result<bool>.Failure("Tenant not found");

            _repo.Delete(id);

            _audit.Insert(new AuditDto
            {
                TableName = "Tenant",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<TenantModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<TenantModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<TenantModel>.Failure("Tenant not found");

            return Result<TenantModel>.Success(
                ReflectionMapper.Map<TenantDto, TenantModel>(dto)
            );
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<TenantModel> GetByName(string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<TenantModel>.Failure("Access denied");

            var dto = _repo.GetByName(name);

            if (dto == null)
                return Result<TenantModel>.Failure("Tenant not found");

            return Result<TenantModel>.Success(
                ReflectionMapper.Map<TenantDto, TenantModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<TenantModel>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result < List<TenantModel>>.Failure("Access denied");

            var dtos = _repo.GetAll();

            return Result < List<TenantModel>>.Success(
                ReflectionMapper.MapList<TenantDto, TenantModel>(dtos)
            );
        }

        // =========================
        // EXISTS CHECK (DB INCLUDED)
        // =========================
        public Result<bool> IsNameExists(DbExecutor db, string name)
        {
            return Result<bool>.Success(
                _repo.IsNameExists(db, name)
            );
        }
    }
}
