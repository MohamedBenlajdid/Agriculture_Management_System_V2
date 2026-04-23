using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Parcels
{
    public partial class ucParcel : UserControl
    {
        private ParcelModel _entity;
        private bool _isEditMode;

        public ucParcel()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (ParcelId access outside control)
        // =====================================================
        public int ParcelId => _entity?.ParcelId ?? 0;

        public event Action<int> OnParcelIdChanged;

        private void RaiseParcelIdChanged()
        {
            OnParcelIdChanged?.Invoke(ParcelId);
        }

        // =====================================================
        // 🔹 FARM SELECTION DELEGATION
        // =====================================================
        public event Action OnFarmSelectionRequested;
        public event Action<int> OnFarmIdChanged;

        private void RaiseFarmSelectionRequested()
        {
            OnFarmSelectionRequested?.Invoke();
        }

        private void RaiseFarmIdChanged()
        {
            OnFarmIdChanged?.Invoke(_entity?.FarmId ?? 0);
        }

        // =====================================================
        // PARCEL ID HANDLING
        // =====================================================
        public void SetParcelId(int parcelId)
        {
            if (_entity == null)
                _entity = new ParcelModel();

            _entity.ParcelId = parcelId;

            lblParcelId.Text = parcelId > 0 ? parcelId.ToString() : "N/A";

            RaiseParcelIdChanged();
        }

        // =====================================================
        // FARM ID HANDLING
        // =====================================================
        public void SetFarmId(int farmId, string farmName = null)
        {
            if (_entity == null)
                _entity = new ParcelModel();

            _entity.FarmId = farmId;

            lblFarmId.Text = farmId > 0 ? farmId.ToString() : "N/A";

            if (!string.IsNullOrWhiteSpace(farmName))
                lblFarmId.Text = $"{farmId} - {farmName}";

            RaiseFarmIdChanged();
        }

        // =====================================================
        // FARM LINK CLICK
        // =====================================================
        private void linkSelectFarm_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RaiseFarmSelectionRequested();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(ParcelModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetParcelId(entity.ParcelId);

            SetFarmId(entity.FarmId, entity.FarmName);

            txtName.Text = entity.Name;
            txtArea.Text = entity.Area.ToString();

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public ParcelModel GetEntity()
        {
            if (_entity == null)
                _entity = new ParcelModel();

            _entity.ParcelId = ParcelId;

            _entity.TenantId = ServiceFactory._currentUser.TenantId; // 🔥 IMPORTANT

            _entity.FarmId = _entity.FarmId;

            _entity.Name = txtName.Text.Trim();

            if (decimal.TryParse(txtArea.Text, out decimal area))
                _entity.Area = area;
            else
                _entity.Area = 0;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Parcel name is required");
                return false;
            }

            if (_entity == null || _entity.FarmId <= 0)
            {
                MessageBox.Show("Please select a farm");
                return false;
            }

            if (!decimal.TryParse(txtArea.Text, out _))
            {
                MessageBox.Show("Invalid area value");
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

            SetParcelId(0);

            lblFarmId.Text = "N/A";

            txtName.Clear();
            txtArea.Clear();
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            txtName.ReadOnly = false;
            txtArea.ReadOnly = false;
        }
    }



}
