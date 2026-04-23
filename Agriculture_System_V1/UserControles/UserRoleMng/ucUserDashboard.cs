using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.UserRoleMng
{
    public partial class ucUserDashboard : UserControl
    {
        private  CurrentUser _currentUser;
        private  UserService _userService;

        public ucUserDashboard()
        {
            InitializeComponent();


        }

        public void Init(CurrentUser currentUser,
            UserService userService)
        {
            this._currentUser = currentUser;
            this._userService = userService;
        }

        public void LoadDashboard()
        {
            if (!_currentUser.IsAuthenticated)
                return;

            // Username
            lblUsername.Text = _currentUser.Username;

            // Date (dynamic)
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMM yyyy");

            // Get full user data
            var result = _userService.GetByUsername(_currentUser.Username);

            if (!result.IsSuccess)
            {
                lblFullName.Text = "Unknown";
                return;
            }

            lblFullName.Text = result.Data.PersonFullName;
        }

        private void StartClock()
        {
            _timer.Interval = 1000; // 1 second
            _timer.Tick += (s, e) =>
            {
                lblDate.Text = DateTime.Now.ToString("dddd, dd MMM yyyy HH:mm:ss");
            };
            _timer.Start();
        }


    }


}
