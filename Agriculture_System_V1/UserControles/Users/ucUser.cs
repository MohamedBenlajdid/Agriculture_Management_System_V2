using Agriculture_System_V1.TenantCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Users
{
    public partial class ucUser : UserControl
    {
        private UserModel _entity;
        private bool _isEditMode;

        // =====================================================
        // EVENTS (NEW)
        // =====================================================
        public event EventHandler RequestSelectTenant;
        public event EventHandler RequestNewTenant;

     
        public ucUser()
        {
            InitializeComponent();
        }


        // =====================================================
        // PERSON LINK (CORE)
        // =====================================================
        public int PersonId { get; private set; }

        public void SetPersonId(int personId)
        {
            PersonId = personId;
            lblPersonId.Text = personId > 0 ? personId.ToString() : "N/A";
        }

        // =====================================================
        // TENANT LINK (CORE)
        // =====================================================
        public int TenantId { get; private set; }

        public void SetTenantId(int tenantId)
        {
            TenantId = tenantId;

            if (_entity == null)
                _entity = new UserModel();

            _entity.TenantId = tenantId;

            lblTenantId.Text = tenantId > 0 ? tenantId.ToString() : "N/A";
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(UserModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetPersonId(entity.PersonId);
            SetTenantId(entity.TenantId);

            txtUsername.Text = entity.Username;
            txtPassword.Text = entity.Password;
            txtPasswordConfirme.Text = entity.Password;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public UserModel GetEntity()
        {
            if (_entity == null)
                _entity = new UserModel();

            _entity.PersonId = PersonId;
            _entity.TenantId = TenantId;

            _entity.Username = txtUsername.Text.Trim();
            _entity.Password = txtPassword.Text;
            _entity.IsActive = true;

            if (!_isEditMode)
                _entity.CreatedAt = DateTime.Now;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (TenantId <= 0)
            {
                MessageBox.Show("Tenant is required");
                return false;
            }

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

            if (txtPassword.Text != txtPasswordConfirme.Text)
            {
                MessageBox.Show("Passwords do not match");
                return false;
            }

            return true;
        }

        // =====================================================
        // CLEAR
        // =====================================================
        public void Clear()
        {
            _entity = null;
            _isEditMode = false;

            SetPersonId(0);
            SetTenantId(0);

            txtUsername.Clear();
            txtPassword.Clear();
            txtPasswordConfirme.Clear();
        }

        // =====================================================
        // MODE HANDLING
        // =====================================================
        private void ApplyMode()
        {
            txtUsername.ReadOnly = _isEditMode;
        }

        // =====================================================
        // SELECT EXISTING TENANT
        // =====================================================
        private void linkSelectTenant_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RequestSelectTenant?.Invoke(this, EventArgs.Empty);
        }
        // =====================================================
        // CREATE NEW TENANT
        // =====================================================
        private void linkNewTenant_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RequestNewTenant?.Invoke(this, EventArgs.Empty);
        }
    }

}
