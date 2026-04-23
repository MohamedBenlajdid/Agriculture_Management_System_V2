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

    public enum SalesOrderStatus
    {
        Draft = 0,

        Pending = 1,

        Confirmed = 2,

        InProgress = 3,

        Delivered = 4,

        Completed = 5,

        Cancelled = 6
    }

    public class SalesOrderService
    {
        private readonly SalesOrderRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public const string INSERT_PERMISSION = "SALESORDER_CREATE";
        public const string UPDATE_PERMISSION = "SALESORDER_UPDATE";
        public const string DELETE_PERMISSION = "SALESORDER_DELETE";
        public const string VIEW_PERMISSION = "SALESORDER_VIEW";

        public SalesOrderService(
            SalesOrderRepository repo,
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
        private ValidationResult ValidateOrder(SalesOrderDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.CustomerId <= 0)
                result.Add("Customer is required");

            if (dto.FarmId <= 0)
                result.Add("Farm is required");

            if (dto.OrderDate == default)
                result.Add("Order date is required");

            if (dto.StatusId < 0)
                result.Add("Status is required");

            return result;
        }

        // =========================
        // INSERT ORDER
        // =========================
        public Result<int> Insert(SalesOrderModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<SalesOrderModel, SalesOrderDto>(model);

            var validation = ValidateOrder(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Failed to create sales order");

            _audit.Insert(new AuditDto
            {
                TableName = "SalesOrder",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE ORDER
        // =========================
        public Result<int> Update(SalesOrderModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<SalesOrderModel, SalesOrderDto>(model);

            var validation = ValidateOrder(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed or no changes (possible concurrency issue)");

            _audit.Insert(new AuditDto
            {
                TableName = "SalesOrder",
                RecordId = model.SalesOrderId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE ORDER
        // =========================
        public Result<bool> Delete(int id)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id);
            if (existing == null)
                return Result<bool>.Failure("Sales order not found");

            var rows = _repo.Delete(id);

            if (rows <= 0)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "SalesOrder",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<SalesOrderModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<SalesOrderModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<SalesOrderModel>.Failure("Sales order not found");

            return Result<SalesOrderModel>.Success(
                ReflectionMapper.Map<SalesOrderDto, SalesOrderModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<SalesOrderModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<SalesOrderModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            return Result<List<SalesOrderModel>>.Success(
                ReflectionMapper.MapList<SalesOrderDto, SalesOrderModel>(dtos)
            );
        }

        // =========================
        // GET BY CUSTOMER
        // =========================
        public Result<List<SalesOrderModel>> GetByCustomer(int customerId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<SalesOrderModel>>.Failure("Access denied");

            var dtos = _repo.GetByCustomer(customerId);

            return Result<List<SalesOrderModel>>.Success(
                ReflectionMapper.MapList<SalesOrderDto, SalesOrderModel>(dtos)
            );
        }

        // =========================
        // GET BY STATUS
        // =========================
        public Result<List<SalesOrderModel>> GetByStatus(int tenantId, int statusId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<SalesOrderModel>>.Failure("Access denied");

            var dtos = _repo.GetByStatus(tenantId, statusId);

            return Result<List<SalesOrderModel>>.Success(
                ReflectionMapper.MapList<SalesOrderDto, SalesOrderModel>(dtos)
            );
        }

        // =========================
        // COUNT ORDERS
        // =========================
        public Result<int> CountByTenant(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<int>.Failure("Access denied");

            return Result<int>.Success(_repo.CountByTenant(tenantId));
        }
    }
}
