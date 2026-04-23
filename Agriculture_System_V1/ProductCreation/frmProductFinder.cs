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

namespace Agriculture_System_V1.ProductCreation
{
    public partial class frmProductFinder : Form
    {
        private ProductService _productService;
        private CurrentUser _currentUser;

        private int _selectedProductId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnProductSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleProductMode = false;
        private int _forcedProductId = 0;

        public frmProductFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(ProductService productService, CurrentUser currentUser)
        {
            _productService = productService;
            _currentUser = currentUser;

            ucProductDetails1.Init(_productService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one product, no search)
        // =====================================================
        public void LoadSingleProduct(int productId)
        {
            _forceSingleProductMode = true;
            _forcedProductId = productId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadProduct(productId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Product ID");
            cbFilterBy.Items.Add("Product Name");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleProductMode)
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
                    MessageBox.Show("Invalid Product ID");
                    return;
                }

                LoadProduct(id);
            }
            else // Name
            {
                var result = _productService.GetByName(_currentUser.TenantId, filter);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindProduct(result.Data);
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadProduct(int productId)
        {
            var result = _productService.GetById(productId, _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Product not found");
                return;
            }

            BindProduct(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindProduct(ProductModel product)
        {
            _selectedProductId = product.ProductId;

            ucProductDetails1.LoadProduct(product.ProductId);

            OnProductSelected?.Invoke(_selectedProductId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("No product selected");
                return;
            }

            OnProductSelected?.Invoke(_selectedProductId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
