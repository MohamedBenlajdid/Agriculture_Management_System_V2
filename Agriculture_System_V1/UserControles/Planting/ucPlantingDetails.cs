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

namespace Agriculture_System_V1.UserControles.Planting
{
    public partial class ucPlantingDetails : UserControl
    {
        private PlantingService _plantingService;
        private CurrentUser _currentUser;

        private PlantingModel _planting;

        public ucPlantingDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (PlantingId access outside control)
        // =====================================
        public int PlantingId => _planting?.PlantingId ?? 0;

        public event Action<int> OnPlantingLoaded;

        private void RaisePlantingLoaded()
        {
            OnPlantingLoaded?.Invoke(PlantingId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(PlantingService plantingService, CurrentUser currentUser)
        {
            _plantingService = plantingService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD PLANTING DATA
        // =====================================
        public Result<bool> LoadPlanting(int plantingId)
        {
            if (_plantingService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _plantingService.GetById(plantingId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                _planting = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _planting = result.Data;

            BindData(_planting);

            RaisePlantingLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(PlantingModel planting)
        {
            lblPlantingId.Text = planting.PlantingId.ToString();

            lblParcelName.Text = planting.ParcelName;

            lblCropName.Text = planting.CropName;

            lblStartDate.Text = planting.StartDate.ToString("yyyy-MM-dd");

            lblEndDate.Text = planting.EndDate.HasValue
                ? planting.EndDate.Value.ToString("yyyy-MM-dd")
                : "-";

            lblStatus.Text = Enum.IsDefined(typeof(PlantingStatus), planting.StatusId)
                ? ((PlantingStatus)planting.StatusId).ToString()
                : "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblPlantingId.Text = "-";
            lblParcelName.Text = "-";
            lblCropName.Text = "-";
            lblStartDate.Text = "-";
            lblEndDate.Text = "-";
            lblStatus.Text = "-";
        }
    }



}
