using Agriculture_System_V1.FarmCreation;
using Agriculture_System_V1.ProductCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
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
    public partial class frmStock : Form
    {
        private StockService _stockService;
        private CurrentUser _currentUser;
        private ProductService _productService;
        private FarmService _farmService;

        private int _currentProductId = 0;
        private int _currentFarmId = 0;

        private bool _isEditMode = false;

        public frmStock()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(StockService stockService,
            ProductService productService,
            FarmService farmService,
            CurrentUser currentUser)
        {
            _stockService = stockService;
            _currentUser = currentUser;
            _productService = productService;
            _farmService = farmService;

            ucStock1.OnStockKeyChanged += OnStockKeyChanged;
            ucStock1.OnSelectProductRequested += OnSelectProductRequested;
            ucStock1.OnSelectFarmRequested += OnSelectFarmRequested;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucStock
        // =====================================
        private void OnStockKeyChanged(int productId, int farmId)
        {
            _currentProductId = productId;
            _currentFarmId = farmId;
        }

        // =====================================
        // 🔹 HANDLE PRODUCT SELECTION
        // =====================================
        private void OnSelectProductRequested()
        {
            var frm = new frmProductFinder();
            frm.Init(_productService,_currentUser);

            int selectedProductId = 0;
            string productName = null;

            frm.OnProductSelected += (id) =>
            {
                selectedProductId = id;
            };

            frm.ShowDialog();

            if (selectedProductId > 0)
            {
                ucStock1.SetProductId(selectedProductId, productName);
            }
        }

        // =====================================
        // 🔹 HANDLE FARM SELECTION
        // =====================================
        private void OnSelectFarmRequested()
        {
            var frm = new frmFarmFinder();
            frm.Init(_farmService,_currentUser);

            int selectedFarmId = 0;
            string farmName = null;

            frm.OnFarmSelected += (id) =>
            {
                selectedFarmId = id;
            };

            frm.ShowDialog();

            if (selectedFarmId > 0)
            {
                ucStock1.SetFarmId(selectedFarmId, farmName);
            }
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadStock(int productId, int farmId)
        {
            var result = _stockService.Get(_currentUser.TenantId
                , productId, farmId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Stock not found");
                return;
            }

            _isEditMode = true;

            ucStock1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucStock1.ValidateData())
                return;

            var model = ucStock1.GetEntity();

            // 🔥 IMPORTANT: enforce Tenant
            model.TenantId = _currentUser.TenantId;

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _stockService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Stock updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _stockService.AddStock(
                    _currentUser.TenantId,
                    model.ProductId,
                    model.FarmId,
                    model.QuantityOnHand);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                _isEditMode = true;

                MessageBox.Show("Stock created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;

            _currentProductId = 0;
            _currentFarmId = 0;

            ucStock1.Clear();
        }


    }



}
