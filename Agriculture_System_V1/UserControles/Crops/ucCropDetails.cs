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

namespace Agriculture_System_V1.UserControles.Crops
{
    public partial class ucCropDetails : UserControl
    {
        private CropService _cropService;
        private CurrentUser _currentUser;

        private CropModel _crop;

        public ucCropDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (CropId access outside control)
        // =====================================
        public int CropId => _crop?.CropId ?? 0;

        public event Action<int> OnCropLoaded;

        private void RaiseCropLoaded()
        {
            OnCropLoaded?.Invoke(CropId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(CropService cropService, CurrentUser currentUser)
        {
            _cropService = cropService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD CROP DATA
        // =====================================
        public Result<bool> LoadCrop(int cropId)
        {
            if (_cropService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _cropService.GetById(cropId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                _crop = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _crop = result.Data;

            BindData(_crop);

            RaiseCropLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(CropModel crop)
        {
            lblCropId.Text = crop.CropId.ToString();
            lblName.Text = crop.Name ?? "-";
            lblDefaultUnit.Text = crop.DefaultUnit ?? "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblCropId.Text = "-";
            lblName.Text = "-";
            lblDefaultUnit.Text = "-";
        }
    }


}
