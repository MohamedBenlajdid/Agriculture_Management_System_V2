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

namespace Agriculture_System_V1.UserControles.Harvests
{
    public partial class ucHarvestDetails : UserControl
    {
        private HarvestService _harvestService;
        private CurrentUser _currentUser;

        private HarvestModel _harvest;

        public ucHarvestDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (HarvestId access outside control)
        // =====================================
        public int HarvestId => _harvest?.HarvestId ?? 0;

        public event Action<int> OnHarvestLoaded;

        private void RaiseHarvestLoaded()
        {
            OnHarvestLoaded?.Invoke(HarvestId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(HarvestService harvestService, CurrentUser currentUser)
        {
            _harvestService = harvestService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD HARVEST DATA
        // =====================================
        public Result<bool> LoadHarvest(int harvestId)
        {
            if (_harvestService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _harvestService.GetById(harvestId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                _harvest = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _harvest = result.Data;

            BindData(_harvest);

            RaiseHarvestLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(HarvestModel harvest)
        {
            lblHarvestId.Text = harvest.HarvestId.ToString();

            lblCropName.Text = harvest.CropName;

            lblParcelName.Text  = harvest.ParcelName;

            lblQuantity.Text = harvest.Quantity.ToString("0.##");

            lblUnit.Text = string.IsNullOrWhiteSpace(harvest.Unit)
                ? "-"
                : harvest.Unit;

            lblHarvestDate.Text = harvest.HarvestDate == default
                ? "-"
                : harvest.HarvestDate.ToString("yyyy-MM-dd");
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblHarvestId.Text = "-";
            lblCropName.Text = "-";
            lblQuantity.Text = "-";
            lblUnit.Text = "-";
            lblHarvestDate.Text = "-";
        }
    }
}
