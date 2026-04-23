using Agriculture_System_V1.CropCreation;
using Agriculture_System_V1.ParcelCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.PlantingCreation
{
    public partial class frmPlanting : Form
    {
        private PlantingService _plantingService;
        private ParcelService _parcelService;
        private CropService _cropService;
        private CurrentUser _currentUser;

        private int _currentPlantingId = 0;
        private bool _isEditMode = false;

        public frmPlanting()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(PlantingService plantingService,
            ParcelService parcelService,
            CropService cropService
            , CurrentUser currentUser)
        {
            _plantingService = plantingService;
            this._parcelService = parcelService;
            this._cropService = cropService;
            _currentUser = currentUser;

            ucPlanting1.OnPlantingIdChanged += OnPlantingIdChanged;

            // 🔥 Selection hooks
            ucPlanting1.OnSelectParcelRequested += OnSelectParcelRequested;
            ucPlanting1.OnSelectCropRequested += OnSelectCropRequested;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucPlanting
        // =====================================
        private void OnPlantingIdChanged(int plantingId)
        {
            _currentPlantingId = plantingId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadPlanting(int plantingId)
        {
            var result = _plantingService.GetById(plantingId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Planting not found");
                return;
            }

            _isEditMode = true;

            ucPlanting1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucPlanting1.ValidateData())
                return;

            var model = ucPlanting1.GetEntity(_currentUser.TenantId);

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _plantingService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Planting updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _plantingService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newPlantingId = result.Data;

                // 🔥 IMPORTANT: send ID back to UserControl
                ucPlanting1.SetPlantingId(newPlantingId);

                _isEditMode = true;

                MessageBox.Show("Planting created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentPlantingId = 0;

            ucPlanting1.Clear();
        }

        // =====================================
        // 🔹 PARCEL SELECTION (HOOK)
        // =====================================
        private void OnSelectParcelRequested()
        {
            // TODO: Replace with your real finder form
            var frm = new frmParcelFinder();
            frm.Init(_parcelService, _currentUser);

            frm.OnParcelSelected += (parcelId) =>
            {
                ucPlanting1.SetParcel(parcelId);
            };

            frm.ShowDialog();
        }

        // =====================================
        // 🔹 CROP SELECTION (HOOK)
        // =====================================
        private void OnSelectCropRequested()
        {
            // TODO: Replace with your real finder form
            var frm = new frmCropFinder();

            frm.Init(_cropService, _currentUser);

            frm.OnCropSelected += (cropId) =>
            {
                ucPlanting1.SetCrop(cropId);
            };

            frm.ShowDialog();
        }
    }
}
