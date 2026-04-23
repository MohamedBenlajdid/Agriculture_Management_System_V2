using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.SalesOrderItem
{
    public partial class ucSalesOrderItem : UserControl
    {
        private SalesOrderItemModel _entity;
        private bool _isEditMode;

        public ucSalesOrderItem()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (IDs access outside control)
        // =====================================================
        public int SalesOrderItemId => _entity?.SalesOrderItemId ?? 0;
        public int SalesOrderId => _entity?.SalesOrderId ?? 0;
        public int ProductId => _entity?.ProductId ?? 0;

        public event Action<int> OnSalesOrderItemIdChanged;
        public event Action<int> OnProductIdChanged;
        public event Action<int> OnSalesOrderIdChanged;

        private void RaiseSalesOrderItemIdChanged()
        {
            OnSalesOrderItemIdChanged?.Invoke(SalesOrderItemId);
        }

        private void RaiseProductIdChanged()
        {
            OnProductIdChanged?.Invoke(ProductId);
        }

        private void RaiseSalesOrderIdChanged()
        {
            OnSalesOrderIdChanged?.Invoke(SalesOrderId);
        }

        // =====================================================
        // SALES ORDER ITEM ID HANDLING
        // =====================================================
        public void SetSalesOrderItemId(int id)
        {
            if (_entity == null)
                _entity = new SalesOrderItemModel();

            _entity.SalesOrderItemId = id;

            lblSalesOrderItemId.Text = id > 0 ? id.ToString() : "N/A";

            RaiseSalesOrderItemIdChanged();
        }

        // =====================================================
        // PRODUCT HANDLING
        // =====================================================
        public void SetProduct(int productId)
        {
            if (_entity == null)
                _entity = new SalesOrderItemModel();

            _entity.ProductId = productId;

            lblProductId.Text = productId > 0
                ? $"{productId}"
                : "N/A";

            RaiseProductIdChanged();
        }

        // =====================================================
        // SALES ORDER HANDLING
        // =====================================================
        public void SetSalesOrder(int salesOrderId)
        {
            if (_entity == null)
                _entity = new SalesOrderItemModel();

            _entity.SalesOrderId = salesOrderId;

            lblSalesOrderId.Text = salesOrderId > 0
                ? salesOrderId.ToString()
                : "N/A";

            RaiseSalesOrderIdChanged();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(SalesOrderItemModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetSalesOrderItemId(entity.SalesOrderItemId);
            SetProduct(entity.ProductId);
            SetSalesOrder(entity.SalesOrderId);

            nudQuantity.Value = entity.Quantity;
            nudUnitPrice.Value = entity.UnitPrice;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public SalesOrderItemModel GetEntity()
        {
            if (_entity == null)
                _entity = new SalesOrderItemModel();

            _entity.SalesOrderItemId = SalesOrderItemId;
            _entity.ProductId = ProductId;
            _entity.SalesOrderId = SalesOrderId;


            _entity.Quantity = (int)nudQuantity.Value;
            _entity.UnitPrice = nudUnitPrice.Value;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (SalesOrderId <= 0)
            {
                MessageBox.Show("Sales order is required");
                return false;
            }

            if (ProductId <= 0)
            {
                MessageBox.Show("Product is required");
                return false;
            }

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
                return false;
            }

            if (nudUnitPrice.Value <= 0)
            {
                MessageBox.Show("Unit price must be greater than 0");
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

            SetSalesOrderItemId(0);
            SetProduct(0);
            SetSalesOrder(0);

            nudQuantity.Value = 1;
            nudUnitPrice.Value = 0;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            nudQuantity.Enabled = true;
            nudUnitPrice.Enabled = true;

            linkSelectProduct.Enabled = true;
            linkSelectSalesOrder.Enabled = true;
        }

        // =====================================================
        // LINK EVENTS
        // =====================================================
        public event Action OnSelectProductClicked;
        public event Action OnSelectSalesOrderClicked;

        private void linkSelectProduct_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectProductClicked?.Invoke();
        }

        private void linkSelectSalesOrder_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectSalesOrderClicked?.Invoke();
        }
    }
}
