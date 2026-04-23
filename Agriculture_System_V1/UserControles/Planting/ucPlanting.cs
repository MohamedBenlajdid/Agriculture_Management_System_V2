using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Planting
{
    public partial class ucPlanting : UserControl
    {
        private PlantingModel _entity;
        private bool _isEditMode;

        public ucPlanting()
        {
            InitializeComponent();

            LoadStatusCombo();
        }

        // =====================================================
        // 🔹 DELEGATION (PlantingId access outside control)
        // =====================================================
        public int PlantingId => _entity?.PlantingId ?? 0;

        public event Action<int> OnPlantingIdChanged;

        private void RaisePlantingIdChanged()
        {
            OnPlantingIdChanged?.Invoke(PlantingId);
        }

        // =====================================================
        // 🔹 PARCEL / CROP SELECTION EVENTS
        // =====================================================
        public event Action OnSelectParcelRequested;
        public event Action OnSelectCropRequested;

        private void linkSelectParcel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectParcelRequested?.Invoke();
        }

        private void linkSelectCrop_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectCropRequested?.Invoke();
        }

        // =====================================================
        // STATUS COMBO (ENUM)
        // =====================================================
        private void LoadStatusCombo()
        {
            cbStatusId.DataSource = Enum.GetValues(typeof(PlantingStatus))
                .Cast<PlantingStatus>()
                .Select(x => new
                {
                    Id = (int)x,
                    Name = x.ToString()
                })
                .ToList();

            cbStatusId.DisplayMember = "Name";
            cbStatusId.ValueMember = "Id";
        }

        // =====================================================
        // PLANTING ID HANDLING
        // =====================================================
        public void SetPlantingId(int plantingId)
        {
            if (_entity == null)
                _entity = new PlantingModel();

            _entity.PlantingId = plantingId;

            lblPlantingId.Text = plantingId > 0 ? plantingId.ToString() : "N/A";

            RaisePlantingIdChanged();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(PlantingModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetPlantingId(entity.PlantingId);

            // CORE
            SetParcel(entity.ParcelId);
            SetCrop(entity.CropId);

            dtpStartDate.Value = entity.StartDate;

            if (entity.EndDate.HasValue)
                dtpEndDate.Value = entity.EndDate.Value;
            else
                dtpEndDate.Checked = false;

            cbStatusId.SelectedValue = entity.StatusId;

            ApplyMode();
        }

        // =====================================================
        // PARCEL / CROP SETTERS (IMPORTANT)
        // =====================================================
        public void SetParcel(int parcelId)
        {
            if (_entity == null)
                _entity = new PlantingModel();

            _entity.ParcelId = parcelId;

            lblParcelId.Text = parcelId > 0
                ? $"{parcelId} "
                : "Select Parcel";
        }

        public void SetCrop(int cropId)
        {
            if (_entity == null)
                _entity = new PlantingModel();

            _entity.CropId = cropId;

            lblCropId.Text = cropId > 0
                ? $"{cropId}"
                : "Select Crop";
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public PlantingModel GetEntity(int tenantId)
        {
            if (_entity == null)
                _entity = new PlantingModel();

            _entity.PlantingId = PlantingId;
            _entity.TenantId = tenantId;

            _entity.ParcelId = _entity.ParcelId;
            _entity.CropId = _entity.CropId;

            _entity.StartDate = dtpStartDate.Value;

            _entity.EndDate = dtpEndDate.Checked
                ? dtpEndDate.Value
                : null;

            _entity.StatusId = Convert.ToInt32(cbStatusId.SelectedValue);

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (_entity == null || _entity.ParcelId <= 0)
            {
                MessageBox.Show("Parcel is required");
                return false;
            }

            if (_entity.CropId <= 0)
            {
                MessageBox.Show("Crop is required");
                return false;
            }

            if (dtpEndDate.Checked && dtpEndDate.Value < dtpStartDate.Value)
            {
                MessageBox.Show("End date cannot be before start date");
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

            SetPlantingId(0);

            lblParcelId.Text = "Select Parcel";
            lblCropId.Text = "Select Crop";

            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Checked = false;

            if (cbStatusId.Items.Count > 0)
                cbStatusId.SelectedIndex = 0;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            // You can extend later (readonly for view mode, etc.)
            dtpStartDate.Enabled = true;
            dtpEndDate.Enabled = true;
            cbStatusId.Enabled = true;
        }
    }


}
