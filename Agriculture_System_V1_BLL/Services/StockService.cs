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
    public class StockService
    {
        private readonly StockRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string VIEW_PERMISSION = "STOCK_VIEW";
        public const string UPDATE_PERMISSION = "STOCK_UPDATE";

        public StockService(
            StockRepository repo,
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
        private ValidationResult Validate(StockDto dto)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.ProductId <= 0)
                result.Add("Product is required");

            if (dto.FarmId <= 0)
                result.Add("Farm is required");

            return result;
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<StockModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<StockModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<StockDto, StockModel>(dtos);

            return Result<List<StockModel>>.Success(models);
        }

        // =========================
        // GET SINGLE
        // =========================
        public Result<StockModel> Get(int tenantId, int productId, int farmId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<StockModel>.Failure("Access denied");

            var dto = _repo.Get(tenantId, productId, farmId);

            if (dto == null)
                return Result<StockModel>.Failure("Stock not found");

            var model = ReflectionMapper.Map<StockDto, StockModel>(dto);

            return Result<StockModel>.Success(model);
        }

        // =========================
        // ADD STOCK (HARVEST / PURCHASE)
        // =========================
        public Result<bool> AddStock(int tenantId, int productId, int farmId, decimal quantity)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            if (quantity <= 0)
                return Result<bool>.Failure("Quantity must be positive");

            var exists = _repo.Exists(tenantId, productId, farmId);

            if (!exists)
            {
                _repo.Insert(new StockDto
                {
                    TenantId = tenantId,
                    ProductId = productId,
                    FarmId = farmId,
                    QuantityOnHand = quantity
                });
            }
            else
            {
                var rows = _repo.AddQuantity(tenantId, productId, farmId, quantity);

                if (rows <= 0)
                    return Result<bool>.Failure("Failed to add stock");
            }

            _audit.Insert(new AuditDto
            {
                TableName = "Stock",
                RecordId = productId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // REMOVE STOCK (SALE)
        // =========================
        public Result<bool> RemoveStock(int tenantId, int productId, int farmId, decimal quantity)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            if (quantity <= 0)
                return Result<bool>.Failure("Quantity must be positive");

            var rows = _repo.RemoveQuantity(tenantId, productId, farmId, quantity);

            if (rows <= 0)
                return Result<bool>.Failure("Not enough stock or operation failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Stock",
                RecordId = productId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // UPDATE (MANUAL ADJUSTMENT)
        // =========================
        public Result<int> Update(StockModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<StockModel, StockDto>(model);

            var validation = Validate(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed (concurrency conflict)");

            _audit.Insert(new AuditDto
            {
                TableName = "Stock",
                RecordId = model.ProductId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int tenantId, int productId, int farmId)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.Get(tenantId, productId, farmId);
            if (existing == null)
                return Result<bool>.Failure("Stock not found");

            _repo.Delete(tenantId, productId, farmId);

            _audit.Insert(new AuditDto
            {
                TableName = "Stock",
                RecordId = productId,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }
    }
}
