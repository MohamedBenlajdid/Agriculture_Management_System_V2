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
    public class CustomerService
    {
        private readonly CustomerRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public const string INSERT_PERMISSION = "CUSTOMER_CREATE";
        public const string UPDATE_PERMISSION = "CUSTOMER_UPDATE";
        public const string DELETE_PERMISSION = "CUSTOMER_DELETE";
        public const string VIEW_PERMISSION = "CUSTOMER_VIEW";

        public CustomerService(
            CustomerRepository repo,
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
        private ValidationResult ValidateCustomer(CustomerDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Customer name is required");

            var excludedId = isUpdate ? (int?)dto.CustomerId : null;

            if (!string.IsNullOrWhiteSpace(dto.Name) &&
                _repo.IsNameExists(db, dto.TenantId, dto.Name, excludedId))
            {
                result.Add("Customer name already exists");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(CustomerModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<CustomerModel, CustomerDto>(model);

            var validation = ValidateCustomer(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Failed to create customer");

            _audit.Insert(new AuditDto
            {
                TableName = "Customer",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(CustomerModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<CustomerModel, CustomerDto>(model);

            var validation = ValidateCustomer(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed or no changes");

            _audit.Insert(new AuditDto
            {
                TableName = "Customer",
                RecordId = model.CustomerId,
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
                return Result<bool>.Failure("Customer not found");

            var rows = _repo.Delete(id);

            if (rows <= 0)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Customer",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<CustomerModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<CustomerModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<CustomerModel>.Failure("Customer not found");

            return Result<CustomerModel>.Success(
                ReflectionMapper.Map<CustomerDto, CustomerModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<CustomerModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<CustomerModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            return Result<List<CustomerModel>>.Success(
                ReflectionMapper.MapList<CustomerDto, CustomerModel>(dtos)
            );
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<CustomerModel> GetByName(int tenantId, string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<CustomerModel>.Failure("Access denied");

            var dto = _repo.GetByName(tenantId, name);

            if (dto == null)
                return Result<CustomerModel>.Failure("Customer not found");

            return Result<CustomerModel>.Success(
                ReflectionMapper.Map<CustomerDto, CustomerModel>(dto)
            );
        }
    }

}
