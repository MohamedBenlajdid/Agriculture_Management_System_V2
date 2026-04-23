using Agriculture_System_V1.MainForm;
using Agriculture_System_V1.UserAccountManagement;
using Agriculture_System_V1_BLL.Authentication;
using Agriculture_System_V1_BLL.ServicesFactory;
using Agriculture_System_V1_BLL.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.LoginForm
{
    public partial class frmLogin : Form
    {
        private bool _isPasswordVisible = false;

        private readonly AuthenticationService _authService;

        public frmLogin()
        {
            InitializeComponent();

            _authService = ServiceFactory.CreateAuthenticationService();
        }

        // =====================================================
        // FORM LOAD
        // =====================================================
        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            btnShowHide.Text = "Show";

            LoadRememberedUser();
        }

        // =====================================================
        // LOAD REMEMBER ME DATA
        // =====================================================
        private void LoadRememberedUser()
        {
            var data = RememberMeManager.Load();

            if (data == null)
                return;

            txtUsername.Text = data.Username;
            txtPassword.Text = data.Password;
            chkRememberMe.Checked = true;
        }

        // =====================================================
        // LOGIN BUTTON
        // =====================================================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            var result = _authService.Login(
                txtUsername.Text.Trim(),
                txtPassword.Text
            );

            if (!result.IsSuccess)
            {
                MessageBox.Show(
                    result.Error,
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            SaveRememberMe();

            OpenMainForm();
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required");
                return false;
            }

            return true;
        }

        // =====================================================
        // REMEMBER ME SAVE
        // =====================================================
        private void SaveRememberMe()
        {
            RememberMeManager.Save(
                txtUsername.Text.Trim(),
                txtPassword.Text,
                chkRememberMe.Checked
            );
        }

        // =====================================================
        // OPEN MAIN FORM
        // =====================================================
        private void OpenMainForm()
        {
            var mainForm = new frmMainForm();
            mainForm.Show();

            this.Hide();
        }

        // =====================================================
        // SHOW / HIDE PASSWORD
        // =====================================================
        private void btnShowHide_Click(object sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            txtPassword.UseSystemPasswordChar = !_isPasswordVisible;

            btnShowHide.Text = _isPasswordVisible ? "Hide" : "Show";
        }

        private void btnCreateeAcoount_Click(object sender, EventArgs e)
        {
            frmUserAccount frm = new frmUserAccount();
            frm.ShowDialog();
            
        }
    }
}
