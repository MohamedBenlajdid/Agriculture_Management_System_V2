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

namespace Agriculture_System_V1.UserControles.Tenants
{
    public partial class ucTenantDetails : UserControl
    {
        private TenantService _tenantService;
        private CurrentUser _currentUser;

        private TenantModel _tenant;

        public ucTenantDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (TenantId access outside control)
        // =====================================
        public int TenantId => _tenant?.TenantId ?? 0;

        public event Action<int> OnTenantLoaded;

        private void RaiseTenantLoaded()
        {
            OnTenantLoaded?.Invoke(TenantId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(TenantService tenantService, CurrentUser currentUser)
        {
            _tenantService = tenantService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD TENANT DATA
        // =====================================
        public Result<bool> LoadTenant(int tenantId)
        {
            if (_tenantService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _tenantService.GetById(tenantId);

            if (!result.IsSuccess)
            {
                _tenant = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _tenant = result.Data;

            BindData(_tenant);

            RaiseTenantLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(TenantModel tenant)
        {
            lblTenantId.Text = tenant.TenantId.ToString();
            lblTenantName.Text = tenant.Name ?? "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblTenantId.Text = "-";
            lblTenantName.Text = "-";
        }
    }
}
