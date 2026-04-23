using Agriculture_System_V1.ProductCreation;
using Agriculture_System_V1.SalesOrderCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agriculture_System_V1.SalesOrderItemCreation
{
    public partial class frmSalesOrderItem : Form
    {
        private SalesOrderItemService _salesOrderItemService;
        private CurrentUser _currentUser;
        private ProductService _productService;
        private SalesOrderService _salesOrderService;

        private int _currentSalesOrderItemId = 0;
        private bool _isEditMode = false;

        public frmSalesOrderItem()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(SalesOrderItemService salesOrderItemService,
            ProductService productService,
            SalesOrderService salesOrderService
            , CurrentUser currentUser)
        {
            _salesOrderItemService = salesOrderItemService;
            _currentUser = currentUser;
            _productService = productService;
            _salesOrderService = salesOrderService;

            ucSalesOrderItem1.OnSalesOrderItemIdChanged += OnSalesOrderItemIdChanged;
            ucSalesOrderItem1.OnProductIdChanged += OnProductIdChanged;
            ucSalesOrderItem1.OnSalesOrderIdChanged += OnSalesOrderIdChanged;

            ucSalesOrderItem1.OnSelectProductClicked += OpenProductSelector;
            ucSalesOrderItem1.OnSelectSalesOrderClicked += OpenSalesOrderSelector;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucSalesOrderItem
        // =====================================
        private void OnSalesOrderItemIdChanged(int id)
        {
            _currentSalesOrderItemId = id;
        }

        private void OnProductIdChanged(int productId)
        {
            // optional tracking
        }

        private void OnSalesOrderIdChanged(int salesOrderId)
        {
            // optional tracking
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadSalesOrderItem(int salesOrderItemId)
        {
            var result = _salesOrderItemService.GetById(salesOrderItemId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Sales order item not found");
                return;
            }

            _isEditMode = true;

            ucSalesOrderItem1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucSalesOrderItem1.ValidateData())
                return;

            var model = ucSalesOrderItem1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _salesOrderItemService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Sales order item updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _salesOrderItemService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newId = result.Data;

                // 🔥 send ID back to UC
                ucSalesOrderItem1.SetSalesOrderItemId(newId);

                _isEditMode = true;

                MessageBox.Show("Sales order item created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentSalesOrderItemId = 0;

            ucSalesOrderItem1.Clear();
        }

        // =====================================
        // PRODUCT SELECTOR
        // =====================================
        private void OpenProductSelector()
        {
            var frm = new frmProductFinder();
            frm.Init(_productService, _currentUser);
            frm.OnProductSelected += (productId) =>
            {

                ucSalesOrderItem1.SetProduct(productId);
            };

            frm.ShowDialog();
        }

        // =====================================
        // SALES ORDER SELECTOR
        // =====================================
        private void OpenSalesOrderSelector()
        {
            var frm = new frmSalesOrderFinder();
            frm.Init(_salesOrderService, _currentUser);
            frm.OnSalesOrderSelected += (salesOrderId) =>
            {
                ucSalesOrderItem1.SetSalesOrder(salesOrderId);
            };

            frm.ShowDialog();
        }
    }


}
