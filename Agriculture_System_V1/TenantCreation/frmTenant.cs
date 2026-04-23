using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.TenantCreation
{
    public partial class frmTenant : Form
    {
        private TenantService _tenantService;
        private CurrentUser _currentUser;

        private int _currentTenantId = 0;
        private bool _isEditMode = false;

        public frmTenant()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(TenantService tenantService, CurrentUser currentUser)
        {
            _tenantService = tenantService;
            _currentUser = currentUser;

            ucTenant1.OnTenantIdChanged += OnTenantIdChanged;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucTenant
        // =====================================
        private void OnTenantIdChanged(int tenantId)
        {
            _currentTenantId = tenantId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadTenant(int tenantId)
        {
            var result = _tenantService.GetById(tenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Tenant not found");
                return;
            }

            _isEditMode = true;

            ucTenant1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucTenant1.ValidateData())
                return;

            var model = ucTenant1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _tenantService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Tenant updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _tenantService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newTenantId = result.Data;

                // 🔥 IMPORTANT: send ID back to UserControl
                ucTenant1.SetTenantId(newTenantId);

                _isEditMode = true;

                MessageBox.Show("Tenant created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentTenantId = 0;

            ucTenant1.Clear();
        }
    }
}
