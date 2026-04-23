using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Crops
{
    public partial class ucCrop : UserControl
    {
        private CropModel _entity;
        private bool _isEditMode;

        public ucCrop()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (CropId access outside control)
        // =====================================================
        public int CropId => _entity?.CropId ?? 0;

        public event Action<int> OnCropIdChanged;

        private void RaiseCropIdChanged()
        {
            OnCropIdChanged?.Invoke(CropId);
        }

        // =====================================================
        // CROP ID HANDLING
        // =====================================================
        public void SetCropId(int cropId)
        {
            if (_entity == null)
                _entity = new CropModel();

            _entity.CropId = cropId;

            lblCropId.Text = cropId > 0 ? cropId.ToString() : "N/A";

            RaiseCropIdChanged(); // 🔥 notify listeners
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(CropModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetCropId(entity.CropId);

            txtName.Text = entity.Name;
            txtDefaultUnit.Text = entity.DefaultUnit;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public CropModel GetEntity()
        {
            if (_entity == null)
                _entity = new CropModel();

            _entity.CropId = CropId;

            // 🔥 Tenant comes from current user
            _entity.TenantId = ServiceFactory._currentUser.TenantId;

            _entity.Name = txtName.Text.Trim();
            _entity.DefaultUnit = txtDefaultUnit.Text.Trim();

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Crop name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDefaultUnit.Text))
            {
                MessageBox.Show("Default unit is required");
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

            SetCropId(0);

            txtName.Clear();
            txtDefaultUnit.Clear();
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            txtName.ReadOnly = false;
            txtDefaultUnit.ReadOnly = false;
        }
    }


}
