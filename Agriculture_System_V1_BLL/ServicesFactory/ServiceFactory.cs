using Agriculture_System_V1_BLL.Authentication;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_DAL.ConnectionString;
using Agriculture_System_V1_DAL.Executor;
using Agriculture_System_V1_DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.ServicesFactory
{
    public static class ServiceFactory
    {
        // =====================================================
        // CORE
        // =====================================================
        private static DbExecutor CreateExecutor()
            => new DbExecutor(AppConfig.ConnectionString);

        public static readonly CurrentUser _currentUser = new CurrentUser();

        private static AuditRepository CreateAudit(DbExecutor executor)
            => new AuditRepository(executor);

        // =====================================================
        // SECURITY / CORE DOMAIN
        // =====================================================

        public static CountryService CreateCountryService()
        {
            var ex = CreateExecutor();
            return new CountryService(new CountryRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static PermissionService CreatePermissionService()
        {
            var ex = CreateExecutor();
            return new PermissionService(new PermissionRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static PersonService CreatePersonService()
        {
            var ex = CreateExecutor();
            return new PersonService(new PersonRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static RoleService CreateRoleService()
        {
            var ex = CreateExecutor();
            return new RoleService(new RoleRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static RolePermissionService CreateRolePermissionService()
        {
            var ex = CreateExecutor();
            return new RolePermissionService(new RolePermissionRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static UserService CreateUserService()
        {
            var ex = CreateExecutor();
            return new UserService(new UserRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static UserRoleService CreateUserRoleService()
        {
            var ex = CreateExecutor();
            return new UserRoleService(new UserRoleRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static UserOverridePermissionService CreateUserOverridePermissionService()
        {
            var ex = CreateExecutor();
            return new UserOverridePermissionService(new UserOverridePermissionRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static AuthenticationService CreateAuthenticationService()
        {
            var ex = CreateExecutor();
            return new AuthenticationService(
                new UserRepository(ex),
                new UserRoleRepository(ex),
                _currentUser
            );
        }

        // =====================================================
        // TENANT / STRUCTURE
        // =====================================================

        public static TenantService CreateTenantService()
        {
            var ex = CreateExecutor();
            return new TenantService(new TenantRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static FarmService CreateFarmService()
        {
            var ex = CreateExecutor();
            return new FarmService(new FarmRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static ParcelService CreateParcelService()
        {
            var ex = CreateExecutor();
            return new ParcelService(new ParcelRepository(ex), CreateAudit(ex), _currentUser);
        }

        // =====================================================
        // AGRICULTURE DOMAIN
        // =====================================================

        public static CropService CreateCropService()
        {
            var ex = CreateExecutor();
            return new CropService(new CropRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static PlantingService CreatePlantingService()
        {
            var ex = CreateExecutor();
            return new PlantingService(new PlantingRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static HarvestService CreateHarvestService()
        {
            var ex = CreateExecutor();
            return new HarvestService(new HarvestRepository(ex), CreateAudit(ex), _currentUser);
        }

        // =====================================================
        // WORKFORCE
        // =====================================================

        public static WorkerService CreateWorkerService()
        {
            var ex = CreateExecutor();
            return new WorkerService(new WorkerRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static AttendanceService CreateAttendanceService()
        {
            var ex = CreateExecutor();
            return new AttendanceService(new AttendanceRepository(ex), CreateAudit(ex), _currentUser);
        }

        // =====================================================
        // TASK MANAGEMENT
        // =====================================================

        public static TaskService CreateTaskService()
        {
            var ex = CreateExecutor();
            return new TaskService(new TaskRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static TaskAssignmentService CreateTaskAssignmentService()
        {
            var ex = CreateExecutor();
            return new TaskAssignmentService(new TaskAssignmentRepository(ex), CreateAudit(ex), _currentUser);
        }

        // =====================================================
        // INVENTORY
        // =====================================================

        public static ProductService CreateProductService()
        {
            var ex = CreateExecutor();
            return new ProductService(new ProductRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static StockService CreateStockService()
        {
            var ex = CreateExecutor();
            return new StockService(new StockRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static StockMovementService CreateStockMovementService()
        {
            var ex = CreateExecutor();
            return new StockMovementService(
                new StockMovementRepository(ex),
                new StockRepository(ex),
                CreateAudit(ex),
                _currentUser,
                ex
            );
        }

        // =====================================================
        // SALES
        // =====================================================

        public static CustomerService CreateCustomerService()
        {
            var ex = CreateExecutor();
            return new CustomerService(new CustomerRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static SalesOrderService CreateSalesOrderService()
        {
            var ex = CreateExecutor();
            return new SalesOrderService(new SalesOrderRepository(ex), CreateAudit(ex), _currentUser);
        }

        public static SalesOrderItemService CreateSalesOrderItemService()
        {
            var ex = CreateExecutor();
            return new SalesOrderItemService(
                new SalesOrderItemRepository(ex),
                CreateAudit(ex),
                _currentUser
            );
        }

        // =====================================================
        // FINANCIAL
        // =====================================================

        public static InvoiceService CreateInvoiceService()
        {
            var ex = CreateExecutor();

            return new InvoiceService(
                new InvoiceRepository(ex),
                new SalesOrderItemRepository(ex),   // 🔥 required
                new SalesOrderRepository(ex),       // 🔥 required
                CreateAudit(ex),
                _currentUser
            );
        }
    }
}
