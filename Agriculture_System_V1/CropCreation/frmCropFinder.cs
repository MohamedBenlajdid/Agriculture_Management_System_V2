using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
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
    public partial class frmCropFinder : Form
    {
        private CropService _cropService;
        private CurrentUser _currentUser;

        private int _selectedCropId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnCropSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleCropMode = false;
        private int _forcedCropId = 0;

        public frmCropFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(CropService cropService, CurrentUser currentUser)
        {
            _cropService = cropService;
            _currentUser = currentUser;

            ucCropDetails1.Init(_cropService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one crop, no search)
        // =====================================================
        public void LoadSingleCrop(int cropId)
        {
            _forceSingleCropMode = true;
            _forcedCropId = cropId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadCrop(cropId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Crop ID");
            cbFilterBy.Items.Add("Crop Name");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleCropMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            if (cbFilterBy.SelectedIndex == 0) // ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Crop ID");
                    return;
                }

                LoadCrop(id);
            }
            else // Name
            {
                var result = _cropService.GetByName(filter,
                _currentUser.TenantId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindCrop(result.Data);
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadCrop(int cropId)
        {
            var result = _cropService.GetById(cropId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Crop not found");
                return;
            }

            BindCrop(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindCrop(CropModel crop)
        {
            _selectedCropId = crop.CropId;

            ucCropDetails1.LoadCrop(crop.CropId);

            OnCropSelected?.Invoke(_selectedCropId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedCropId <= 0)
            {
                MessageBox.Show("No crop selected");
                return;
            }

            OnCropSelected?.Invoke(_selectedCropId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }


}
