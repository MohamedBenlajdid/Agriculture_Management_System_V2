using Agriculture_System_V1_BLL.CurrentUserSystem;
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
    public partial class frmProduct : Form
    {
        private ProductService _productService;
        private CurrentUser _currentUser;

        private int _currentProductId = 0;
        private bool _isEditMode = false;

        public frmProduct()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(ProductService productService, CurrentUser currentUser)
        {
            _productService = productService;
            _currentUser = currentUser;

            ucProduct1.OnProductIdChanged += OnProductIdChanged;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucProduct
        // =====================================
        private void OnProductIdChanged(int productId)
        {
            _currentProductId = productId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadProduct(int productId)
        {
            if (_productService == null || _currentUser == null)
            {
                MessageBox.Show("Form not initialized");
                return;
            }

            var result = _productService.GetById(productId, _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Product not found");
                return;
            }

            _isEditMode = true;

            ucProduct1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucProduct1.ValidateData())
                return;

            var model = ucProduct1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _productService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Product updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _productService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newProductId = result.Data;

                // 🔥 IMPORTANT: send ID back to UserControl
                ucProduct1.SetProductId(newProductId);

                _isEditMode = true;

                MessageBox.Show("Product created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentProductId = 0;

            ucProduct1.Clear();
        }
    }
}
