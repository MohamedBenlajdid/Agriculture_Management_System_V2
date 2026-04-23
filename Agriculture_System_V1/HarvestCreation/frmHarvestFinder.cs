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

namespace Agriculture_System_V1.HarvestCreation
{
    public partial class frmHarvestFinder : Form
    {
        private HarvestService _harvestService;
        private CurrentUser _currentUser;

        private int _selectedHarvestId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnHarvestSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleHarvestMode = false;
        private int _forcedHarvestId = 0;

        public frmHarvestFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(HarvestService harvestService, CurrentUser currentUser)
        {
            _harvestService = harvestService;
            _currentUser = currentUser;

            ucHarvestDetails1.Init(_harvestService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one harvest, no search)
        // =====================================================
        public void LoadSingleHarvest(int harvestId)
        {
            _forceSingleHarvestMode = true;
            _forcedHarvestId = harvestId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadHarvest(harvestId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Harvest ID");
            cbFilterBy.Items.Add("Planting ID");

            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleHarvestMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            if (cbFilterBy.SelectedIndex == 0) // Harvest ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Harvest ID");
                    return;
                }

                LoadHarvest(id);
            }
            
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadHarvest(int harvestId)
        {
            var result = _harvestService.GetById(harvestId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Harvest not found");
                return;
            }

            BindHarvest(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindHarvest(HarvestModel harvest)
        {
            _selectedHarvestId = harvest.HarvestId;

            ucHarvestDetails1.LoadHarvest(harvest.HarvestId);

            OnHarvestSelected?.Invoke(_selectedHarvestId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedHarvestId <= 0)
            {
                MessageBox.Show("No harvest selected");
                return;
            }

            OnHarvestSelected?.Invoke(_selectedHarvestId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

}
