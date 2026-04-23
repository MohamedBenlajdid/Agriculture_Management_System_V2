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

namespace Agriculture_System_V1.UserControles.SalesOrder
{
    public partial class ucSalesOrderDetails : UserControl
    {
        private SalesOrderService _salesOrderService;
        private CurrentUser _currentUser;

        private SalesOrderModel _salesOrder;

        public ucSalesOrderDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (SalesOrderId access outside control)
        // =====================================
        public int SalesOrderId => _salesOrder?.SalesOrderId ?? 0;

        public event Action<int> OnSalesOrderLoaded;

        private void RaiseSalesOrderLoaded()
        {
            OnSalesOrderLoaded?.Invoke(SalesOrderId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(SalesOrderService salesOrderService, CurrentUser currentUser)
        {
            _salesOrderService = salesOrderService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD SALES ORDER DATA
        // =====================================
        public Result<bool> LoadSalesOrder(int salesOrderId)
        {
            if (_salesOrderService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _salesOrderService.GetById(salesOrderId);

            if (!result.IsSuccess)
            {
                _salesOrder = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _salesOrder = result.Data;

            BindData(_salesOrder);

            RaiseSalesOrderLoaded();

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(SalesOrderModel order)
        {
            lblSalesOrderId.Text = order.SalesOrderId.ToString();

            lblCustomerId.Text = order.CustomerId > 0
                ? $"{order.CustomerId} - {order.CustomerName}"
                : "-";

            lblFarmId.Text = order.FarmId > 0
                ? $"{order.FarmId} - {order.FarmName}"
                : "-";

            lblOrderDate.Text = order.OrderDate != default
                ? order.OrderDate.ToString("yyyy-MM-dd")
                : "-";

            lblStatus.Text = Enum.IsDefined(typeof(SalesOrderStatus), order.StatusId)
                       ? ((SalesOrderStatus)order.StatusId).ToString()
                       : "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblSalesOrderId.Text = "-";
            lblCustomerId.Text = "-";
            lblFarmId.Text = "-";
            lblOrderDate.Text = "-";
            lblStatus.Text = "-";
        }
    }
}
