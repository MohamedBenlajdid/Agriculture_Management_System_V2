using Agriculture_System_V1.AttendenceCreation;
using Agriculture_System_V1.CropCreation;
using Agriculture_System_V1.HarvestCreation;
using Agriculture_System_V1.ParcelCreation;
using Agriculture_System_V1.PlantingCreation;
using Agriculture_System_V1.ProductCreation;
using Agriculture_System_V1.TaskAssignmentCreation;
using Agriculture_System_V1.TaskCreation;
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

namespace Agriculture_System_V1.FarmManagement
{
    public partial class frmFarmManagement : Form
    {
        private CurrentUser _currentUser;
        private UserService _userService;
        private PersonService _personService;
        private UserRoleService _userRoleService;

        // 🔥 ADDED: Product Service
        private ProductService _productService;
        private FarmService _farmService;
        private CropService _cropService;
        private ParcelService _parcelService;
        private PlantingService _plantingService;
        private WorkerService _workerService;
        private AttendanceService _attendanceService;
        private TaskService _taskService;
        private TaskAssignmentService _taskAssignmentService;
        private HarvestService _harvestService;
        private TenantService _tenantService;



        public frmFarmManagement()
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
            this._cropService = ServiceFactory.CreateCropService();
            this._parcelService = ServiceFactory.CreateParcelService();
            this._plantingService = ServiceFactory.CreatePlantingService();
            this._workerService = ServiceFactory.CreateWorkerService();
            this._attendanceService = ServiceFactory.CreateAttendanceService();
            this._taskService = ServiceFactory.CreateTaskService();
            this._taskAssignmentService = ServiceFactory.CreateTaskAssignmentService();
            this._harvestService = ServiceFactory.CreateHarvestService();
            this._tenantService = ServiceFactory.CreateTenantService();

        }

        // =====================================
        // DASHBOARD
        // =====================================
        private void InitializeDashboard()
        {
            ucUserDashboard1.Init(_currentUser, _userService);
            ucUserDashboard1.LoadDashboard();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmProduct frm = new frmProduct();
            frm.Init(_productService, _currentUser);
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmProductFinder frm = new frmProductFinder();
            frm.Init(this._productService, _currentUser);
            frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmWorker frm = new frmWorker();
            frm.Init(_workerService,_farmService, _currentUser);
            frm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmWorkerFinder frm = new frmWorkerFinder();
            frm.Init(_workerService, _currentUser);
            frm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmParcel frm = new frmParcel();
            frm.Init(_parcelService, _farmService, _currentUser);
            frm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmParcelFinder frm = new frmParcelFinder();
            frm.Init(_parcelService, _currentUser);
            frm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            frmAttendence frm = new frmAttendence();
            frm.Init(_attendanceService,_workerService, _currentUser);
            frm.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            frmAttendenceFinder frm = new frmAttendenceFinder();
            frm.Init(_attendanceService, _currentUser);
            frm.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            frmTask frm = new frmTask();
            frm.Init(_taskService,_parcelService,
                _plantingService, _currentUser);
            frm.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            frmTaskFinder frm = new frmTaskFinder();
            frm.Init(_taskService, _currentUser);
            frm.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            frmTaskAssignment frm = new frmTaskAssignment();
            frm.Init(_taskAssignmentService,
                _taskService,_workerService, _currentUser);
            frm.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            frmCrop frm = new frmCrop();
            frm.Init(_cropService, _currentUser);
            frm.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            frmCropFinder frm = new frmCropFinder();
            frm.Init(_cropService, _currentUser);
            frm.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            frmHarvest frm = new frmHarvest();
            frm.Init(_harvestService,_plantingService, _currentUser);
            frm.ShowDialog();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            frmHarvestFinder frm = new frmHarvestFinder();
            frm.Init(_harvestService, _currentUser);
            frm.ShowDialog();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            frmPlanting frm = new frmPlanting();
            frm.Init(_plantingService, _parcelService,
                _cropService, _currentUser);
            frm.ShowDialog();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            frmPlantingFinder frm = new frmPlantingFinder();
            frm.Init(_plantingService, _currentUser);
            frm.ShowDialog();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            frmTenant frm = new frmTenant();
            frm.Init(_tenantService, _currentUser);
            frm.ShowDialog();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            frmTenantFinder frm = new frmTenantFinder();
            frm.Init(_tenantService, _currentUser);
            frm.ShowDialog();
        }
    }



}
