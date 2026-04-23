using Agriculture_System_V1_BLL.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Tenants
{
    public partial class ucTenant : UserControl
    {
        private TenantModel _entity;
        private bool _isEditMode;

        public ucTenant()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (TenantId access outside control)
        // =====================================================
        public int TenantId => _entity?.TenantId ?? 0;

        public event Action<int> OnTenantIdChanged;

        private void RaiseTenantIdChanged()
        {
            OnTenantIdChanged?.Invoke(TenantId);
        }

        // =====================================================
        // TENANT ID HANDLING
        // =====================================================
        public void SetTenantId(int tenantId)
        {
            if (_entity == null)
                _entity = new TenantModel();

            _entity.TenantId = tenantId;

            lblTenantId.Text = tenantId > 0 ? tenantId.ToString() : "N/A";

            RaiseTenantIdChanged(); // 🔥 notify listeners
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(TenantModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetTenantId(entity.TenantId);

            txtTenantName.Text = entity.Name;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public TenantModel GetEntity()
        {
            if (_entity == null)
                _entity = new TenantModel();

            _entity.TenantId = TenantId;
            _entity.Name = txtTenantName.Text.Trim();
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
            if (string.IsNullOrWhiteSpace(txtTenantName.Text))
            {
                MessageBox.Show("Tenant name is required");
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

            SetTenantId(0);

            txtTenantName.Clear();
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            txtTenantName.ReadOnly = false;
        }
    }
}
