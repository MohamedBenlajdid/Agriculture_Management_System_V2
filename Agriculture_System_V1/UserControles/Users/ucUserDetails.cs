using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Users
{
    public partial class ucUserDetails : UserControl
    {
        private UserService _userService;
        private CurrentUser _currentUser;

        public ucUserDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(UserService userService, CurrentUser currentUser)
        {
            _userService = userService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD USER DATA
        // =====================================
        public Result<bool> LoadUser(int userId)
        {
            // Safety (Designer or not initialized)
            if (_userService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _userService.GetById(userId);

            if (!result.IsSuccess)
            {
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            BindData(result.Data);
            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(UserModel user)
        {
            lblUserId.Text = user.UserId.ToString();
            lblPersonId.Text = user.PersonId.ToString();
            lblUsername.Text = user.Username;

            lblFirstName.Text = user.FirstName ?? "-";
            lblLastName.Text = user.LastName ?? "-";
            lblTenantName.Text = user.TenantName ?? "-";

            lblCreatedAt.Text = user.CreatedAt.ToString("dd MMM yyyy");

            lblCountry.Text = user.CountryName ?? "-";
            lblEmail.Text = user.Email ?? "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblUserId.Text = "-";
            lblPersonId.Text = "-";
            lblUsername.Text = "-";
            lblFirstName.Text = "-";
            lblLastName.Text = "-";
            lblCreatedAt.Text = "-";
            lblCountry.Text = "-";
            lblTenantName.Text = "-";
            lblEmail.Text = "-";
        }
    }


}
