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

namespace Agriculture_System_V1.UserControles.Products
{
    public partial class ucProductDetails : UserControl
    {
        private ProductService _productService;
        private CurrentUser _currentUser;

        private ProductModel _product;

        public ucProductDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (ProductId access outside control)
        // =====================================
        public int ProductId => _product?.ProductId ?? 0;

        public event Action<int> OnProductLoaded;

        private void RaiseProductLoaded()
        {
            OnProductLoaded?.Invoke(ProductId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(ProductService productService, CurrentUser currentUser)
        {
            _productService = productService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD PRODUCT DATA
        // =====================================
        public Result<bool> LoadProduct(int productId)
        {
            if (_productService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            // 🔥 Tenant ALWAYS from CurrentUser
            var result = _productService.GetById(productId, _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                _product = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _product = result.Data;

            BindData(_product);

            RaiseProductLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(ProductModel product)
        {
            lblProductId.Text = product.ProductId.ToString();
            lblName.Text = product.Name ?? "-";
            lblUnit.Text = product.Unit ?? "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblProductId.Text = "-";
            lblName.Text = "-";
            lblUnit.Text = "-";
        }
    }
}
