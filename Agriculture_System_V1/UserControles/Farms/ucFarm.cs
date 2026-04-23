using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Farms
{
    public partial class ucFarm : UserControl
    {
        private FarmModel _entity;
        private bool _isEditMode;

        public ucFarm()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (FarmId access outside control)
        // =====================================================
        public int FarmId => _entity?.FarmId ?? 0;

        public event Action<int> OnFarmIdChanged;

        private void RaiseFarmIdChanged()
        {
            OnFarmIdChanged?.Invoke(FarmId);
        }

        // =====================================================
        // FARM ID HANDLING
        // =====================================================
        public void SetFarmId(int farmId)
        {
            if (_entity == null)
                _entity = new FarmModel();

            _entity.FarmId = farmId;

            lblFarmId.Text = farmId > 0 ? farmId.ToString() : "N/A";

            RaiseFarmIdChanged(); // 🔥 notify listeners
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(FarmModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetFarmId(entity.FarmId);

            txtName.Text = entity.Name;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public FarmModel GetEntity()
        {
            if (_entity == null)
                _entity = new FarmModel();

            _entity.FarmId = FarmId;

            // 🔥 IMPORTANT: Tenant comes from current user (NOT UI)
            _entity.TenantId = ServiceFactory._currentUser.TenantId;

            _entity.Name = txtName.Text.Trim();

            if (!_isEditMode)
                _entity.CreatedAt = DateTime.Now;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Farm name is required");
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

            SetFarmId(0);

            txtName.Clear();
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            txtName.ReadOnly = false;
        }
    }


}
