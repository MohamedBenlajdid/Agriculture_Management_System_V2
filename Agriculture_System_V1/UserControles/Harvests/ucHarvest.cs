using Agriculture_System_V1_BLL.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Harvests
{
    public partial class ucHarvest : UserControl
    {
        private HarvestModel _entity;
        private bool _isEditMode;

        public ucHarvest()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION
        // =====================================================
        public int HarvestId => _entity?.HarvestId ?? 0;

        public event Action<int> OnHarvestIdChanged;

        private void RaiseHarvestIdChanged()
        {
            OnHarvestIdChanged?.Invoke(HarvestId);
        }

        // =====================================================
        // 🔹 PLANTING SELECTION (IMPORTANT)
        // =====================================================
        public event Action OnSelectPlantingRequested;

        private void linkSelectPlanting_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectPlantingRequested?.Invoke();
        }

        // =====================================================
        // HARVEST ID HANDLING
        // =====================================================
        public void SetHarvestId(int harvestId)
        {
            if (_entity == null)
                _entity = new HarvestModel();

            _entity.HarvestId = harvestId;

            lblHarvestId.Text = harvestId > 0 ? harvestId.ToString() : "N/A";

            RaiseHarvestIdChanged();
        }

        // =====================================================
        // PLANTING ID HANDLING
        // =====================================================
        public void SetPlantingId(int plantingId, string plantingDisplay = null)
        {
            if (_entity == null)
                _entity = new HarvestModel();

            _entity.PlantingId = plantingId;

            lblPlantingId.Text = plantingId > 0
                ? $"{plantingId} - {plantingDisplay}"
                : "N/A";
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(HarvestModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetHarvestId(entity.HarvestId);
            SetPlantingId(entity.PlantingId, entity.CropName);

            nudQuantity.Value = entity.Quantity > 0 ? entity.Quantity : 0;
            txtUnit.Text = entity.Unit;
            dtpHarvestDate.Value = entity.HarvestDate == default
                ? DateTime.Now
                : entity.HarvestDate;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public HarvestModel GetEntity()
        {
            if (_entity == null)
                _entity = new HarvestModel();

            _entity.HarvestId = HarvestId;
            _entity.PlantingId = GetPlantingId();

            _entity.Quantity = nudQuantity.Value;
            _entity.Unit = txtUnit.Text.Trim();
            _entity.HarvestDate = dtpHarvestDate.Value;

            return _entity;
        }

        // =====================================================
        // HELPERS
        // =====================================================
        private int GetPlantingId()
        {
            return _entity?.PlantingId ?? 0;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (GetPlantingId() <= 0)
            {
                MessageBox.Show("Planting must be selected");
                return false;
            }

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Unit is required");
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

            SetHarvestId(0);
            SetPlantingId(0);

            nudQuantity.Value = 0;
            txtUnit.Clear();
            dtpHarvestDate.Value = DateTime.Now;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            // You can extend later if needed
            txtUnit.ReadOnly = false;
            nudQuantity.Enabled = true;
            dtpHarvestDate.Enabled = true;
            linkSelectPlanting.Enabled = true;
        }
    }


}
