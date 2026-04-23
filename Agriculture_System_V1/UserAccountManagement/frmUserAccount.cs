using Agriculture_System_V1.TenantCreation;
using Agriculture_System_V1.UserControles.Users;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserAccountManagement
{
    public partial class frmUserAccount : Form
    {
        private readonly UserAccountService _accountService;
        private readonly TenantService _tenantService; // ✅ ADD
        private readonly CurrentUser _currentUser;      // (recommended for consistency)

        public frmUserAccount()
        {
            InitializeComponent();

            _accountService = new UserAccountService();

            // =====================================================
            // 🔥 CREATE TENANT SERVICE (IMPORTANT FIX)
            // =====================================================
            _tenantService = ServiceFactory.CreateTenantService();
            _currentUser = ServiceFactory._currentUser;

            ucUser1.RequestSelectTenant += UcUser_RequestSelectTenant;
            ucUser1.RequestNewTenant += UcUser_RequestNewTenant;
        }

        // =====================================================
        // LOAD EXISTING DATA (EDIT MODE)
        // =====================================================
        public async Task LoadDataAsync(
            PersonModel person,
            UserModel user,
            UserRoleModel userRole)
        {
            if (person != null)
                ucPerson1.LoadPerson(person);

            if (user != null)
                ucUser1.LoadEntity(user, isEditMode: true);

            if (userRole != null)
                await ucUserRole1.LoadEntityAsync(userRole);
        }

        // =====================================================
        // SAVE BUTTON
        // =====================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            // =====================================
            // VALIDATION
            // =====================================
            if (!ucPerson1.ValidateData())
                return;

            if (!ucUser1.ValidateData())
                return;

            if (!ucUserRole1.ValidateData())
                return;

            try
            {
                // =====================================
                // BUILD MODELS
                // =====================================
                var person = ucPerson1.GetPerson();
                var user = ucUser1.GetEntity();
                var userRole = ucUserRole1.GetEntity();

                // =====================================
                // SAVE TRANSACTION
                // =====================================
                var result = _accountService.SaveUserAccount(person, user, userRole);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join(',', result.Errors),
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("User account saved successfully",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Unexpected Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void UcUser_RequestSelectTenant(object sender, EventArgs e)
        {
            var finder = new frmTenantFinder();
            finder.Init(_tenantService, _currentUser);

            finder.OnTenantSelected += (tenantId) =>
            {
                ucUser1.SetTenantId(tenantId);
            };

            finder.ShowDialog();
        }


        private void UcUser_RequestNewTenant(object sender, EventArgs e)
        {
            var form = new frmTenant();
            form.Init(_tenantService, _currentUser);

            form.FormClosed += (s, args) =>
            {
                if (form.Tag is int newTenantId && newTenantId > 0)
                {
                    ucUser1.SetTenantId(newTenantId);
                }
            };

            form.ShowDialog();
        }



    }

}
