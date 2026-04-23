using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.CropCreation
{
    public partial class frmCrop : Form
    {
        private CropService _cropService;
        private CurrentUser _currentUser;

        private int _currentCropId = 0;
        private bool _isEditMode = false;

        public frmCrop()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(CropService cropService, CurrentUser currentUser)
        {
            _cropService = cropService;
            _currentUser = currentUser;

            ucCrop1.OnCropIdChanged += OnCropIdChanged;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucCrop
        // =====================================
        private void OnCropIdChanged(int cropId)
        {
            _currentCropId = cropId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadCrop(int cropId)
        {
            var result = _cropService.GetById(cropId
                ,_currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Crop not found");
                return;
            }

            _isEditMode = true;

            ucCrop1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucCrop1.ValidateData())
                return;

            var model = ucCrop1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _cropService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Crop updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _cropService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newCropId = result.Data;

                // 🔥 IMPORTANT: send ID back to UserControl
                ucCrop1.SetCropId(newCropId);

                _isEditMode = true;

                MessageBox.Show("Crop created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentCropId = 0;

            ucCrop1.Clear();
        }
    }


}
