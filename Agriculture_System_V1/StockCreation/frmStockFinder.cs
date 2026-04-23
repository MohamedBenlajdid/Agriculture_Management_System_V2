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

namespace Agriculture_System_V1.StockCreation
{
    public partial class frmStockFinder : Form
    {
        private StockService _stockService;
        private CurrentUser _currentUser;

        private int _selectedProductId = 0;
        private int _selectedFarmId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int, int> OnStockSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleStockMode = false;
        private int _forcedProductId = 0;
        private int _forcedFarmId = 0;

        public frmStockFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(StockService stockService, CurrentUser currentUser)
        {
            _stockService = stockService;
            _currentUser = currentUser;

            ucStockDetails1.Init(_stockService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one stock, no search)
        // =====================================================
        public void LoadSingleStock(int productId, int farmId)
        {
            _forceSingleStockMode = true;
            _forcedProductId = productId;
            _forcedFarmId = farmId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadStock(productId, farmId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Product ID + Farm ID");
            cbFilterBy.Items.Add("Product ID");

            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleStockMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            if (cbFilterBy.SelectedIndex == 0) // ProductId + FarmId
            {
                var parts = filter.Split(',');

                if (parts.Length != 2 ||
                    !int.TryParse(parts[0].Trim(), out int productId) ||
                    !int.TryParse(parts[1].Trim(), out int farmId))
                {
                    MessageBox.Show("Enter values like: ProductId, FarmId");
                    return;
                }

                LoadStock(productId, farmId);
            }
            
        }

        // =====================================================
        // LOAD BY KEY
        // =====================================================
        private void LoadStock(int productId, int farmId)
        {
            var result = _stockService.Get(
                _currentUser.TenantId,productId, farmId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Stock not found");
                return;
            }

            BindStock(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindStock(StockModel stock)
        {
            _selectedProductId = stock.ProductId;
            _selectedFarmId = stock.FarmId;

            ucStockDetails1.LoadStock(stock.ProductId, stock.FarmId);

            OnStockSelected?.Invoke(_selectedProductId, _selectedFarmId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0 || _selectedFarmId <= 0)
            {
                MessageBox.Show("No stock selected");
                return;
            }

            OnStockSelected?.Invoke(_selectedProductId, _selectedFarmId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
