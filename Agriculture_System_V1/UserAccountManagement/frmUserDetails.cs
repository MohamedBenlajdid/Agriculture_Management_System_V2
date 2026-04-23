using Agriculture_System_V1_BLL.CurrentUserSystem;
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

namespace Agriculture_System_V1.UserAccountManagement
{
    public partial class frmUserDetails : Form
    {
        private CurrentUser _currentUser;
        private UserService _userService;

        private int _userId;

        public frmUserDetails(int userId)
        {
            InitializeComponent();

            _userId = userId;

            InitializeServices();
            InitializeControl();
            LoadData();
        }

        // =====================================
        // INIT SERVICES (internal)
        // =====================================
        private void InitializeServices()
        {
            _currentUser = ServiceFactory._currentUser;
            _userService = ServiceFactory.CreateUserService();
        }

        // =====================================
        // INIT USER CONTROL
        // =====================================
        private void InitializeControl()
        {
            ucUserDetails1.Init(_userService, _currentUser);
        }

        // =====================================
        // LOAD DATA
        // =====================================
        private void LoadData()
        {
            var result = ucUserDetails1.LoadUser(_userId);

            if (!result.IsSuccess)
            {
                MessageBox.Show(result.Error, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.Close();
            }
        }
    }


}
