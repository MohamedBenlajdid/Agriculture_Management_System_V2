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

namespace Agriculture_System_V1.PlantingCreation
{
    public partial class frmPlantingFinder : Form
    {
        private PlantingService _plantingService;
        private CurrentUser _currentUser;

        private int _selectedPlantingId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnPlantingSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleMode = false;
        private int _forcedPlantingId = 0;

        public frmPlantingFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(PlantingService plantingService, CurrentUser currentUser)
        {
            _plantingService = plantingService;
            _currentUser = currentUser;

            ucPlantingDetails1.Init(_plantingService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one planting, no search)
        // =====================================================
        public void LoadSinglePlanting(int plantingId)
        {
            _forceSingleMode = true;
            _forcedPlantingId = plantingId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadPlanting(plantingId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Planting ID");

            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter Planting ID");
                return;
            }

            if (!int.TryParse(filter, out int id))
            {
                MessageBox.Show("Invalid Planting ID");
                return;
            }

            LoadPlanting(id);
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadPlanting(int plantingId)
        {
            var result = _plantingService.GetById(plantingId
                ,_currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Planting not found");
                return;
            }

            BindPlanting(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindPlanting(PlantingModel planting)
        {
            _selectedPlantingId = planting.PlantingId;

            ucPlantingDetails1.LoadPlanting(planting.PlantingId);

            OnPlantingSelected?.Invoke(_selectedPlantingId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedPlantingId <= 0)
            {
                MessageBox.Show("No planting selected");
                return;
            }

            OnPlantingSelected?.Invoke(_selectedPlantingId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }


}
