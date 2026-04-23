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

namespace Agriculture_System_V1.TenantCreation
{
    public partial class frmTenantFinder : Form
    {
        private TenantService _tenantService;
        private CurrentUser _currentUser;

        private int _selectedTenantId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnTenantSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleTenantMode = false;
        private int _forcedTenantId = 0;

        public frmTenantFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(TenantService tenantService, CurrentUser currentUser)
        {
            _tenantService = tenantService;
            _currentUser = currentUser;

            ucTenantDetails1.Init(_tenantService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one tenant, no search)
        // =====================================================
        public void LoadSingleTenant(int tenantId)
        {
            _forceSingleTenantMode = true;
            _forcedTenantId = tenantId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadTenant(tenantId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Tenant ID");
            cbFilterBy.Items.Add("Tenant Name");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleTenantMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            if (cbFilterBy.SelectedIndex == 0) // ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Tenant ID");
                    return;
                }

                LoadTenant(id);
            }
            else // Name
            {
                var result = _tenantService.GetByName(filter);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindTenant(result.Data);
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadTenant(int tenantId)
        {
            var result = _tenantService.GetById(tenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Tenant not found");
                return;
            }

            BindTenant(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindTenant(TenantModel tenant)
        {
            _selectedTenantId = tenant.TenantId;

            ucTenantDetails1.LoadTenant(tenant.TenantId);

            OnTenantSelected?.Invoke(_selectedTenantId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedTenantId <= 0)
            {
                MessageBox.Show("No tenant selected");
                return;
            }

            OnTenantSelected?.Invoke(_selectedTenantId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
