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

namespace Agriculture_System_V1.StockMovementCreation
{
    public partial class frmStockMovementFinder : Form
    {
        private StockMovementService _movementService;
        private CurrentUser _currentUser;

        private int _selectedMovementId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnStockMovementSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleMode = false;
        private int _forcedId = 0;

        public frmStockMovementFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(StockMovementService movementService, CurrentUser currentUser)
        {
            _movementService = movementService;
            _currentUser = currentUser;

            ucStockMovementDetails1.Init(_movementService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (single record view only)
        // =====================================================
        public void LoadSingleStockMovement(int id)
        {
            _forceSingleMode = true;
            _forcedId = id;

            groupBox1.Enabled = false; // disable search

            LoadStockMovement(id);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Movement ID");
            cbFilterBy.Items.Add("Product ID");
            cbFilterBy.Items.Add("Farm ID");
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
                MessageBox.Show("Please enter search value");
                return;
            }

            // =========================
            // SEARCH BY ID
            // =========================
            if (cbFilterBy.SelectedIndex == 0)
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Movement ID");
                    return;
                }

                LoadStockMovement(id);
            }
            // =========================
            // SEARCH BY PRODUCT
            // =========================
            else if (cbFilterBy.SelectedIndex == 1)
            {
                if (!int.TryParse(filter, out int productId))
                {
                    MessageBox.Show("Invalid Product ID");
                    return;
                }

                var result = _movementService.GetByProduct(_currentUser.TenantId, productId);

                if (!result.IsSuccess || result.Data.Count == 0)
                {
                    MessageBox.Show("No movements found");
                    return;
                }

                BindMovement(result.Data.First());
            }
            // =========================
            // SEARCH BY FARM
            // =========================
            else
            {
                if (!int.TryParse(filter, out int farmId))
                {
                    MessageBox.Show("Invalid Farm ID");
                    return;
                }

                var result = _movementService.GetByFarm(_currentUser.TenantId, farmId);

                if (!result.IsSuccess || result.Data.Count == 0)
                {
                    MessageBox.Show("No movements found");
                    return;
                }

                BindMovement(result.Data.First());
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadStockMovement(int id)
        {
            var result = _movementService.GetById(id, _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Stock movement not found");
                return;
            }

            BindMovement(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindMovement(StockMovementModel movement)
        {
            _selectedMovementId = movement.StockMovementId;

            ucStockMovementDetails1.LoadStockMovement(movement.StockMovementId);

            OnStockMovementSelected?.Invoke(_selectedMovementId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedMovementId <= 0)
            {
                MessageBox.Show("No stock movement selected");
                return;
            }

            OnStockMovementSelected?.Invoke(_selectedMovementId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
