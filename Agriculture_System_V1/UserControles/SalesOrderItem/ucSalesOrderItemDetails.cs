using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.Utils;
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
    public partial class ucSalesOrderItemDetails : UserControl
    {
        private SalesOrderItemService _salesOrderItemService;
        private CurrentUser _currentUser;

        private SalesOrderItemModel _item;

        public ucSalesOrderItemDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (SalesOrderItemId access outside control)
        // =====================================
        public int SalesOrderItemId => _item?.SalesOrderItemId ?? 0;

        public event Action<int> OnSalesOrderItemLoaded;

        private void RaiseSalesOrderItemLoaded()
        {
            OnSalesOrderItemLoaded?.Invoke(SalesOrderItemId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(SalesOrderItemService salesOrderItemService, CurrentUser currentUser)
        {
            _salesOrderItemService = salesOrderItemService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD SALES ORDER ITEM DATA
        // =====================================
        public Result<bool> LoadSalesOrderItem(int salesOrderItemId)
        {
            if (_salesOrderItemService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _salesOrderItemService.GetById(salesOrderItemId);

            if (!result.IsSuccess)
            {
                _item = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _item = result.Data;

            BindData(_item);

            RaiseSalesOrderItemLoaded();

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(SalesOrderItemModel item)
        {
            lblSalesOrderItemId.Text = item.SalesOrderItemId.ToString();

            lblProductName.Text = !string.IsNullOrWhiteSpace(item.ProductName)
                ? item.ProductName
                : "-";

            lblSalesOrderId.Text = item.SalesOrderId > 0
                ? item.SalesOrderId.ToString()
                : "-";

            lblQuantity.Text = item.Quantity.ToString();

            lblUnitPrice.Text = item.UnitPrice.ToString("0.00");
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblSalesOrderItemId.Text = "-";
            lblProductName.Text = "-";
            lblSalesOrderId.Text = "-";
            lblQuantity.Text = "-";
            lblUnitPrice.Text = "-";
        }
    }


}
