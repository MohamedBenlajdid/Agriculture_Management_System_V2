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

namespace Agriculture_System_V1.FarmCreation
{
    public partial class frmFarmFinder : Form
    {
        private FarmService _farmService;
        private CurrentUser _currentUser;

        private int _selectedFarmId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnFarmSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleFarmMode = false;
        private int _forcedFarmId = 0;

        public frmFarmFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(FarmService farmService, CurrentUser currentUser)
        {
            _farmService = farmService;
            _currentUser = currentUser;

            ucFarmDetails1.Init(_farmService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one farm, no search)
        // =====================================================
        public void LoadSingleFarm(int farmId)
        {
            _forceSingleFarmMode = true;
            _forcedFarmId = farmId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadFarm(farmId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Farm ID");
            cbFilterBy.Items.Add("Farm Name");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleFarmMode)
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
                    MessageBox.Show("Invalid Farm ID");
                    return;
                }

                LoadFarm(id);
            }
            else // Name
            {
                var result = _farmService.GetByName(filter,
                    _currentUser.TenantId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindFarm(result.Data);
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadFarm(int farmId)
        {
            var result = _farmService.GetById(farmId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Farm not found");
                return;
            }

            BindFarm(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindFarm(FarmModel farm)
        {
            _selectedFarmId = farm.FarmId;

            ucFarmDetails1.LoadFarm(farm.FarmId);

            OnFarmSelected?.Invoke(_selectedFarmId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedFarmId <= 0)
            {
                MessageBox.Show("No farm selected");
                return;
            }

            OnFarmSelected?.Invoke(_selectedFarmId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }


}
