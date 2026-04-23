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
    public enum StockMovementType : byte
    {
        // =========================
        // INBOUND (Increase Stock)
        // =========================
        Harvest = 1,          // From planting/harvest
        Purchase = 2,         // Buying from supplier
        TransferIn = 3,       // From another farm/location
        AdjustmentIn = 4,     // Manual correction (+)

        // =========================
        // OUTBOUND (Decrease Stock)
        // =========================
        Sale = 5,             // Sold to customer
        Consumption = 6,      // Used internally (e.g., seeds, feed)
        TransferOut = 7,      // Sent to another farm/location
        Waste = 8,            // Damaged / expired
        AdjustmentOut = 9     // Manual correction (-)
    }

    public enum StockReferenceType : byte
    {
        None = 0,

        // =========================
        // CORE MODULES
        // =========================
        Harvest = 1,          // Linked to Harvest
        Sale = 2,             // Linked to Sale / Invoice
        Purchase = 3,         // Linked to Purchase

        // =========================
        // INTERNAL OPERATIONS
        // =========================
        Transfer = 4,         // Farm-to-farm transfer
        Adjustment = 5,       // Manual adjustment

        // =========================
        // SYSTEM / OTHER
        // =========================
        System = 6            // System-generated (initial stock, corrections)
    }


    public class StockMovementService
    {
        private readonly StockMovementRepository _movementRepo;
        private readonly StockRepository _stockRepo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;
        private readonly DbExecutor _db;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "STOCK_MOVEMENT_CREATE";
        public const string VIEW_PERMISSION = "STOCK_MOVEMENT_VIEW";

        public StockMovementService(
            StockMovementRepository movementRepo,
            StockRepository stockRepo,
            AuditRepository audit,
            CurrentUser currentUser,
            DbExecutor db)
        {
            _movementRepo = movementRepo;
            _stockRepo = stockRepo;
            _audit = audit;
            _currentUser = currentUser;
            _db = db;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(StockMovementDto dto)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (dto.ProductId <= 0)
                result.Add("Product is required");

            if (dto.FarmId <= 0)
                result.Add("Farm is required");

            if (dto.Quantity <= 0)
                result.Add("Quantity must be positive");

            return result;
        }

        // =========================
        // MAIN CREATE METHOD
        // =========================
        public Result<int> Create(StockMovementModel model)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<StockMovementModel, StockMovementDto>(model);

            var validation = Validate(dto);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            try
            {
                _db.BeginTransaction();

                // =========================
                // 1. INSERT MOVEMENT
                // =========================
                var movementId = _movementRepo.Insert(dto);

                if (movementId <= 0)
                {
                    _db.Rollback();
                    return Result<int>.Failure("Failed to insert movement");
                }

                // =========================
                // 2. UPDATE STOCK LOGIC
                // =========================
                ApplyStockChange(dto);

                // =========================
                // 3. AUDIT
                // =========================
                _audit.Insert(new AuditDto
                {
                    TableName = "StockMovement",
                    RecordId = movementId,
                    ActionType = "INSERT",
                    ChangedByUserId = _currentUser.UserId
                });

                _db.Commit();

                return Result<int>.Success(movementId);
            }
            catch
            {
                _db.Rollback();
                return Result<int>.Failure("Transaction failed");
            }
        }

        // =========================
        // STOCK LOGIC (CLEAN CORE)
        // =========================
        private void ApplyStockChange(StockMovementDto dto)
        {
            var type = (StockMovementType)dto.MovementTypeId;

            switch (type)
            {
                // =========================
                // INBOUND
                // =========================
                case StockMovementType.Harvest:
                case StockMovementType.Purchase:
                case StockMovementType.TransferIn:
                case StockMovementType.AdjustmentIn:
                    HandleIn(dto);
                    break;

                // =========================
                // OUTBOUND
                // =========================
                case StockMovementType.Sale:
                case StockMovementType.Consumption:
                case StockMovementType.TransferOut:
                case StockMovementType.Waste:
                case StockMovementType.AdjustmentOut:
                    HandleOut(dto);
                    break;

                default:
                    throw new Exception("Invalid movement type");
            }
        }

        // =========================
        // IN STOCK
        // =========================
        private void HandleIn(StockMovementDto dto)
        {
            if (!_stockRepo.Exists(dto.TenantId, dto.ProductId, dto.FarmId))
            {
                _stockRepo.Insert(new StockDto
                {
                    TenantId = dto.TenantId,
                    ProductId = dto.ProductId,
                    FarmId = dto.FarmId,
                    QuantityOnHand = dto.Quantity
                });
            }
            else
            {
                _stockRepo.AddQuantity(dto.TenantId, dto.ProductId, dto.FarmId, dto.Quantity);
            }
        }

        // =========================
        // OUT STOCK
        // =========================
        private void HandleOut(StockMovementDto dto)
        {
            var success = _stockRepo.RemoveQuantity(
                dto.TenantId,
                dto.ProductId,
                dto.FarmId,
                dto.Quantity
            );

            if (success <=0)
                throw new Exception("Not enough stock");
        }

        // =========================
        // ADJUST STOCK
        // =========================
        private void HandleAdjust(StockMovementDto dto)
        {
            _stockRepo.AddQuantity(dto.TenantId, dto.ProductId, dto.FarmId, dto.Quantity);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<StockMovementModel> GetById(int id, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<StockMovementModel>.Failure("Access denied");

            var dto = _movementRepo.GetById(id, tenantId);

            if (dto == null)
                return Result<StockMovementModel>.Failure("Not found");

            var model = ReflectionMapper.Map<StockMovementDto, StockMovementModel>(dto);

            return Result<StockMovementModel>.Success(model);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<StockMovementModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<StockMovementModel>>.Failure("Access denied");

            var dtos = _movementRepo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<StockMovementDto, StockMovementModel>(dtos);

            return Result<List<StockMovementModel>>.Success(models);
        }

        // =========================
        // GET BY PRODUCT
        // =========================
        public Result<List<StockMovementModel>> GetByProduct(int tenantId, int productId)
        {
            var dtos = _movementRepo.GetByProduct(tenantId, productId);

            var models = ReflectionMapper.MapList<StockMovementDto, StockMovementModel>(dtos);

            return Result<List<StockMovementModel>>.Success(models);
        }

        // =========================
        // GET BY FARM
        // =========================
        public Result<List<StockMovementModel>> GetByFarm(int tenantId, int farmId)
        {
            var dtos = _movementRepo.GetByFarm(tenantId, farmId);

            var models = ReflectionMapper.MapList<StockMovementDto, StockMovementModel>(dtos);

            return Result<List<StockMovementModel>>.Success(models);
        }

        // =========================
        // GET BY DATE
        // =========================
        public Result<List<StockMovementModel>> GetByDateRange(int tenantId, DateTime start, DateTime end)
        {
            var dtos = _movementRepo.GetByDateRange(tenantId, start, end);

            var models = ReflectionMapper.MapList<StockMovementDto, StockMovementModel>(dtos);

            return Result<List<StockMovementModel>>.Success(models);
        }
    }


}
