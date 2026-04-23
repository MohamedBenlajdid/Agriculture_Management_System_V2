using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Stocks
{
    public partial class ucStock : UserControl
    {
        private StockModel _entity;
        private bool _isEditMode;

        public ucStock()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (Composite Key Access)
        // =====================================================
        public int ProductId => _entity?.ProductId ?? 0;
        public int FarmId => _entity?.FarmId ?? 0;

        public event Action<int, int> OnStockKeyChanged;

        private void RaiseStockKeyChanged()
        {
            OnStockKeyChanged?.Invoke(ProductId, FarmId);
        }

        // =====================================================
        // 🔹 PRODUCT SELECTION
        // =====================================================
        public event Action OnSelectProductRequested;

        private void linkSelectProduct_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectProductRequested?.Invoke();
        }

        public void SetProductId(int productId, string productName = null)
        {
            if (_entity == null)
                _entity = new StockModel();

            _entity.ProductId = productId;

            lblProductId.Text = productId > 0
                ? $"{productId} - {productName}"
                : "N/A";

            RaiseStockKeyChanged();
        }

        // =====================================================
        // 🔹 FARM SELECTION
        // =====================================================
        public event Action OnSelectFarmRequested;

        private void linkSelectFarm_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectFarmRequested?.Invoke();
        }

        public void SetFarmId(int farmId, string farmName = null)
        {
            if (_entity == null)
                _entity = new StockModel();

            _entity.FarmId = farmId;

            lblFarmId.Text = farmId > 0
                ? $"{farmId} - {farmName}"
                : "N/A";

            RaiseStockKeyChanged();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(StockModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetProductId(entity.ProductId, entity.ProductName);
            SetFarmId(entity.FarmId, entity.FarmName);

            nudQuantityOnHand.Value = entity.QuantityOnHand > 0
                ? entity.QuantityOnHand
                : 0;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public StockModel GetEntity()
        {
            if (_entity == null)
                _entity = new StockModel();

            _entity.ProductId = ProductId;
            _entity.FarmId = FarmId;
            _entity.QuantityOnHand = nudQuantityOnHand.Value;
            _entity.TenantId = ServiceFactory._currentUser.TenantId;


            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (ProductId <= 0)
            {
                MessageBox.Show("Product must be selected");
                return false;
            }

            if (FarmId <= 0)
            {
                MessageBox.Show("Farm must be selected");
                return false;
            }

            if (nudQuantityOnHand.Value < 0)
            {
                MessageBox.Show("Quantity cannot be negative");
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
            SetFarmId(0);

            nudQuantityOnHand.Value = 0;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            // Stock is usually editable, but you can restrict later
            nudQuantityOnHand.Enabled = true;

            linkSelectProduct.Enabled = true;
            linkSelectFarm.Enabled = true;
        }
    }


}
