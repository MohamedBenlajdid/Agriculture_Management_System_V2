using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Products
{
    public partial class ucProduct : UserControl
    {
        private ProductModel _entity;
        private bool _isEditMode;

        private readonly CurrentUser _currentUser;

        public ucProduct()
        {
            InitializeComponent();

            // 🔹 Inject or resolve (depending your architecture)
            _currentUser = ServiceFactory._currentUser;
        }

        // =====================================================
        // 🔹 DELEGATION (ProductId access outside control)
        // =====================================================
        public int ProductId => _entity?.ProductId ?? 0;

        public event Action<int> OnProductIdChanged;

        private void RaiseProductIdChanged()
        {
            OnProductIdChanged?.Invoke(ProductId);
        }

        // =====================================================
        // PRODUCT ID HANDLING
        // =====================================================
        public void SetProductId(int productId)
        {
            if (_entity == null)
                _entity = new ProductModel();

            _entity.ProductId = productId;

            lblProductId.Text = productId > 0 ? productId.ToString() : "N/A";

            RaiseProductIdChanged(); // 🔥 notify listeners
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(ProductModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetProductId(entity.ProductId);

            txtName.Text = entity.Name;
            txtUnit.Text = entity.Unit;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public ProductModel GetEntity()
        {
            if (_entity == null)
                _entity = new ProductModel();

            _entity.ProductId = ProductId;

            // 🔥 IMPORTANT: Tenant ALWAYS from CurrentUser (NOT UI)
            _entity.TenantId = _currentUser.TenantId;

            _entity.Name = txtName.Text.Trim();
            _entity.Unit = txtUnit.Text.Trim();

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Product name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Unit is required");
                return false;
            }

            return true;
        }

        // =====================================================
        // CLEAR
        // =====================================================
        public void Clear()
        {
            _entity = null;
            _isEditMode = false;

            SetProductId(0);

            txtName.Clear();
            txtUnit.Clear();
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            txtName.ReadOnly = false;
            txtUnit.ReadOnly = false;
        }
    }
}
