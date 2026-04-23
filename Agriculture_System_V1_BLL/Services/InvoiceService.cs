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


    public enum InvoiceStatus
    {
        Draft = 0,

        Issued = 1,

        PartiallyPaid = 2,

        Paid = 3,

        Overdue = 4,

        Cancelled = 5
    }


    public class InvoiceService
    {
        private readonly InvoiceRepository _repo;
        private readonly SalesOrderItemRepository _itemRepo;
        private readonly SalesOrderRepository _orderRepo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string INSERT_PERMISSION = "INVOICE_CREATE";
        public const string UPDATE_PERMISSION = "INVOICE_UPDATE";
        public const string DELETE_PERMISSION = "INVOICE_DELETE";
        public const string VIEW_PERMISSION = "INVOICE_VIEW";

        public InvoiceService(
            InvoiceRepository repo,
            SalesOrderItemRepository itemRepo,
            SalesOrderRepository orderRepo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _itemRepo = itemRepo;
            _orderRepo = orderRepo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult ValidateInvoice(InvoiceDto dto)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.SalesOrderId <= 0)
                result.Add("Sales order is required");

            if (dto.StatusId < 0)
                result.Add("Status is required");

            return result;
        }

        // =========================
        // INSERT (AUTO CALCULATED TOTAL)
        // =========================
        public Result<int> Insert(InvoiceModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var order = _orderRepo.GetById(model.SalesOrderId);
            if (order == null)
                return Result<int>.Failure("Sales order not found");

            // 🔥 AUTO CALCULATE TOTAL
            var total = _itemRepo.GetOrderTotal(model.SalesOrderId);

            var dto = new InvoiceDto
            {
                TenantId = model.TenantId,
                SalesOrderId = model.SalesOrderId,
                TotalAmount = total,
                StatusId = model.StatusId
            };

            var validation = ValidateInvoice(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Failed to create invoice");

            _audit.Insert(new AuditDto
            {
                TableName = "Invoice",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE (RECALCULATE TOTAL)
        // =========================
        public Result<int> Update(InvoiceModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var existing = _repo.GetById(model.InvoiceId);
            if (existing == null)
                return Result<int>.Failure("Invoice not found");

            // 🔥 ALWAYS RECALCULATE
            var total = _itemRepo.GetOrderTotal(model.SalesOrderId);

            var dto = new InvoiceDto
            {
                InvoiceId = model.InvoiceId,
                TenantId = model.TenantId,
                SalesOrderId = model.SalesOrderId,
                TotalAmount = total,
                StatusId = model.StatusId,
                RowVersion = model.RowVersion
            };

            var validation = ValidateInvoice(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed or concurrency conflict");

            _audit.Insert(new AuditDto
            {
                TableName = "Invoice",
                RecordId = model.InvoiceId,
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
                return Result<bool>.Failure("Invoice not found");

            var rows = _repo.Delete(id);

            if (rows <= 0)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Invoice",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<InvoiceModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<InvoiceModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<InvoiceModel>.Failure("Invoice not found");

            return Result<InvoiceModel>.Success(
                ReflectionMapper.Map<InvoiceDto, InvoiceModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<InvoiceModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<InvoiceModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            return Result<List<InvoiceModel>>.Success(
                ReflectionMapper.MapList<InvoiceDto, InvoiceModel>(dtos)
            );
        }

        // =========================
        // GET BY SALES ORDER
        // =========================
        public Result<List<InvoiceModel>> GetBySalesOrder(int salesOrderId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<InvoiceModel>>.Failure("Access denied");

            var dtos = _repo.GetBySalesOrder(salesOrderId);

            return Result<List<InvoiceModel>>.Success(
                ReflectionMapper.MapList<InvoiceDto, InvoiceModel>(dtos)
            );
        }

        // =========================
        // GET BY STATUS
        // =========================
        public Result<List<InvoiceModel>> GetByStatus(int tenantId, int statusId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<InvoiceModel>>.Failure("Access denied");

            var dtos = _repo.GetByStatus(tenantId, statusId);

            return Result<List<InvoiceModel>>.Success(
                ReflectionMapper.MapList<InvoiceDto, InvoiceModel>(dtos)
            );
        }

        // =========================
        // COUNT
        // =========================
        public Result<int> CountByTenant(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<int>.Failure("Access denied");

            return Result<int>.Success(_repo.CountByTenant(tenantId));
        }
    }
}
