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
    public class SalesOrderItemService
    {
        private readonly SalesOrderItemRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string INSERT_PERMISSION = "SALESORDERITEM_CREATE";
        public const string UPDATE_PERMISSION = "SALESORDERITEM_UPDATE";
        public const string DELETE_PERMISSION = "SALESORDERITEM_DELETE";
        public const string VIEW_PERMISSION = "SALESORDERITEM_VIEW";

        public SalesOrderItemService(
            SalesOrderItemRepository repo,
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
        private ValidationResult ValidateItem(SalesOrderItemDto dto)
        {
            var result = new ValidationResult();

            if (dto.SalesOrderId <= 0)
                result.Add("Sales order is required");

            if (dto.ProductId <= 0)
                result.Add("Product is required");

            if (dto.Quantity <= 0)
                result.Add("Quantity must be greater than 0");

            if (dto.UnitPrice < 0)
                result.Add("Unit price cannot be negative");

            return result;
        }

        // =========================
        // INSERT ITEM
        // =========================
        public Result<int> Insert(SalesOrderItemModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<SalesOrderItemModel, SalesOrderItemDto>(model);

            var validation = ValidateItem(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            // prevent duplicate product in same order
            var existingItems = _repo.GetByOrder(dto.SalesOrderId);

            if (existingItems.Any(x => x.ProductId == dto.ProductId))
                return Result<int>.Failure("Product already exists in this order");

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Failed to add order item");

            _audit.Insert(new AuditDto
            {
                TableName = "SalesOrderItem",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE ITEM
        // =========================
        public Result<int> Update(SalesOrderItemModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<SalesOrderItemModel, SalesOrderItemDto>(model);

            var validation = ValidateItem(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed or concurrency conflict");

            _audit.Insert(new AuditDto
            {
                TableName = "SalesOrderItem",
                RecordId = model.SalesOrderItemId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE ITEM
        // =========================
        public Result<bool> Delete(int id)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id);
            if (existing == null)
                return Result<bool>.Failure("Item not found");

            var rows = _repo.Delete(id);

            if (rows <= 0)
                return Result<bool>.Failure("Delete failed");

            _audit.Insert(new AuditDto
            {
                TableName = "SalesOrderItem",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ORDER (UI GRID)
        // =========================
        public Result<List<SalesOrderItemModel>> GetByOrder(int salesOrderId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<SalesOrderItemModel>>.Failure("Access denied");

            var dtos = _repo.GetByOrder(salesOrderId);

            return Result<List<SalesOrderItemModel>>.Success(
                ReflectionMapper.MapList<SalesOrderItemDto, SalesOrderItemModel>(dtos)
            );
        }

        // =========================
        // GET ITEM BY ID
        // =========================
        public Result<SalesOrderItemModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<SalesOrderItemModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<SalesOrderItemModel>.Failure("Item not found");

            return Result<SalesOrderItemModel>.Success(
                ReflectionMapper.Map<SalesOrderItemDto, SalesOrderItemModel>(dto)
            );
        }

        // =========================
        // DELETE ALL ITEMS (ORDER RESET)
        // =========================
        public Result<bool> DeleteByOrder(int salesOrderId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var rows = _repo.DeleteByOrder(salesOrderId);

            return Result<bool>.Success(rows > 0);
        }

        // =========================
        // GET ORDER TOTAL (IMPORTANT FOR UI)
        // =========================
        public Result<decimal> GetOrderTotal(int salesOrderId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<decimal>.Failure("Access denied");

            return Result<decimal>.Success(_repo.GetOrderTotal(salesOrderId));
        }
    }
}
