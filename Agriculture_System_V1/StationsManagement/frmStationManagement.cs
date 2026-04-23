using Agriculture_System_V1.CustomerCreation;
using Agriculture_System_V1.InvoiceCreation;
using Agriculture_System_V1.SalesOrderCreation;
using Agriculture_System_V1.SalesOrderItemCreation;
using Agriculture_System_V1.StockCreation;
using Agriculture_System_V1.StockMovementCreation;
using Agriculture_System_V1.TenantCreation;
using Agriculture_System_V1.WorkerCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agriculture_System_V1.StationsManagement
{
    public partial class frmStationManagement : Form
    {

        private CurrentUser _currentUser;
        private UserService _userService;
        private PersonService _personService;
        private UserRoleService _userRoleService;
        private CustomerService _customerService;
        private SalesOrderService _salesOrderService;
        private SalesOrderItemService _salesOrderItemService;
        private InvoiceService _invoiceService;
        private WorkerService _workerService;
        private StockService _stockService;
        private StockMovementService _stockMovementService;
        private TenantService _tenantService;
        private HarvestService _harvestService;


        // 🔥 ADDED: Product Service
        private ProductService _productService;
        private FarmService _farmService;

        public frmStationManagement()
        {
            InitializeComponent();

            InitializeServices();
            InitializeDashboard();

        }

        private void InitializeServices()
        {
            this._currentUser = ServiceFactory._currentUser;
            this._userService = ServiceFactory.CreateUserService();
            this._personService = ServiceFactory.CreatePersonService();
            this._userRoleService = ServiceFactory.CreateUserRoleService();

            // 🔥 ADDED
            this._productService = ServiceFactory.CreateProductService();
            this._farmService = ServiceFactory.CreateFarmService();
            this._customerService = ServiceFactory.CreateCustomerService();
            this._invoiceService = ServiceFactory.CreateInvoiceService();
            this._salesOrderItemService = ServiceFactory.CreateSalesOrderItemService();
            this._salesOrderService = ServiceFactory.CreateSalesOrderService();
            this._stockService = ServiceFactory.CreateStockService();
            this._stockMovementService = ServiceFactory.CreateStockMovementService();
            this._tenantService = ServiceFactory.CreateTenantService();
            this._harvestService = ServiceFactory.CreateHarvestService();


        }

        private void InitializeDashboard()
        {
            ucUserDashboard1.Init(_currentUser, _userService);
            ucUserDashboard1.LoadDashboard();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmCustomer frm = new frmCustomer();
            frm.Init(_customerService, _currentUser);
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmCustomerFinder frm = new frmCustomerFinder();
            frm.Init(this._customerService, _currentUser);
            frm.ShowDialog();
        }

        private void pnlSidePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmSalesOrder frm = new frmSalesOrder();
            frm.Init(_salesOrderService,
                _customerService,
                _farmService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmSalesOrderFinder frm = new frmSalesOrderFinder();
            frm.Init(_salesOrderService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmSalesOrderItem frm = new frmSalesOrderItem();
            frm.Init(_salesOrderItemService,
                _productService,
                _salesOrderService
                , _currentUser);
            frm.ShowDialog(this);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmSalesOrderItemFinder frm = new frmSalesOrderItemFinder();
            frm.Init(_salesOrderItemService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            frmStock frm = new frmStock();
            frm.Init(_stockService,_productService,
                _farmService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            frmStockFinder frm = new frmStockFinder();
            frm.Init(_stockService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            frmStockMovement frm = new frmStockMovement();
            frm.Init(_stockMovementService,
                _productService,
                _farmService,
                _salesOrderService,
                _harvestService
                , _currentUser);
            frm.ShowDialog(this);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            frmStockMovementFinder frm = new frmStockMovementFinder();
            frm.Init(_stockMovementService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            frmTenant frm = new frmTenant();
            frm.Init(_tenantService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            frmTenantFinder frm = new frmTenantFinder();
            frm.Init(_tenantService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            frmWorker frm = new frmWorker();
            frm.Init(_workerService, _farmService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            frmWorkerFinder frm = new frmWorkerFinder();
            frm.Init(_workerService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            frmInvoice frm = new frmInvoice();
            frm.Init(_invoiceService,_salesOrderService, _currentUser);
            frm.ShowDialog(this);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            frmInvoiceFinder frm = new frmInvoiceFinder();
            frm.Init(_invoiceService, _currentUser);
            frm.ShowDialog(this);
        }
    }


}
