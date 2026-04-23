using Agriculture_System_V1.CropCreation;
using Agriculture_System_V1.FarmCreation;
using Agriculture_System_V1.FarmManagement;
using Agriculture_System_V1.ParcelCreation;
using Agriculture_System_V1.PlantingCreation;
using Agriculture_System_V1.ProductCreation;
using Agriculture_System_V1.StationsManagement;
using Agriculture_System_V1.UserAccountManagement;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.ServicesFactory;
using Agriculture_System_V1_DAL.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace Agriculture_System_V1.MainForm
{
    public partial class frmMainForm : Form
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


        public frmMainForm()
        {
            InitializeComponent();

            InitializeServices();
            InitializeDashboard();
        }

        // =====================================
        // INIT SERVICES
        // =====================================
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
        }

        // =====================================
        // DASHBOARD
        // =====================================
        private void InitializeDashboard()
        {
            ucUserDashboard1.Init(_currentUser, _userService);
            ucUserDashboard1.LoadDashboard();
        }

        // =====================================
        // USER ACCOUNT
        // =====================================
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmUserAccount frm = new frmUserAccount();

            UserModel user = _userService.GetById(_currentUser.UserId).Data;
            PersonModel person = _personService.GetById(user.PersonId).Data;

            UserRoleModel userrole = new UserRoleModel
            {
                UserId = user.UserId,
                RoleId = _userRoleService
                            .GetRolesByUser(user.UserId)
                            .Data.FirstOrDefault().RoleId
            };

            frm.LoadDataAsync(person, user, userrole);

            frm.ShowDialog();
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private void frmMainForm_Load(object sender, EventArgs e)
        {

        }

        // =====================================
        // USER DETAILS
        // =====================================
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmUserDetails frm = new frmUserDetails(_currentUser.UserId);
            frm.ShowDialog();
        }

        // =====================================
        // OPEN PRODUCT FORM (CREATE / EDIT)
        // =====================================
        private void button1_Click(object sender, EventArgs e)
        {
            frmFarmManagement frm = new frmFarmManagement();
            frm.ShowDialog();

        }

        // =====================================
        // OPEN PRODUCT FINDER
        // =====================================
        private void button2_Click(object sender, EventArgs e)
        {
            frmPlantingFinder frm = new frmPlantingFinder();

            // 🔥 IMPORTANT: inject dependencies
            frm.Init(_plantingService, _currentUser);

            // 🔥 HANDLE SELECTION (optional but useful)
            frm.OnPlantingSelected += (productId) =>
            {
                MessageBox.Show($"Selected Product ID: {productId}");
            };

            frm.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            frmStationManagement frm = new frmStationManagement();
            frm.ShowDialog(this);
        }
    }

}
