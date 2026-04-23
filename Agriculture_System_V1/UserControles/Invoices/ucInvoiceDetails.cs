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

namespace Agriculture_System_V1.UserControles.Invoices
{
    public partial class ucInvoiceDetails : UserControl
    {
        private InvoiceService _invoiceService;
        private CurrentUser _currentUser;

        private InvoiceModel _invoice;

        public ucInvoiceDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (InvoiceId access outside control)
        // =====================================
        public int InvoiceId => _invoice?.InvoiceId ?? 0;

        public event Action<int> OnInvoiceLoaded;

        private void RaiseInvoiceLoaded()
        {
            OnInvoiceLoaded?.Invoke(InvoiceId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(InvoiceService invoiceService, CurrentUser currentUser)
        {
            _invoiceService = invoiceService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD INVOICE DATA
        // =====================================
        public Result<bool> LoadInvoice(int invoiceId)
        {
            if (_invoiceService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _invoiceService.GetById(invoiceId);

            if (!result.IsSuccess)
            {
                _invoice = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _invoice = result.Data;

            BindData(_invoice);

            RaiseInvoiceLoaded();

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(InvoiceModel invoice)
        {
            lblInvoiceId.Text = invoice.InvoiceId.ToString();

            lblSalesOrderId.Text = invoice.SalesOrderId > 0
                ? invoice.SalesOrderId.ToString()
                : "-";

            lblTotalAmount.Text = invoice.TotalAmount.ToString("0.00");

            lblStatus.Text = Enum.IsDefined(typeof(InvoiceStatus), invoice.StatusId)
                           ? ((InvoiceStatus)invoice.StatusId).ToString()
                           : "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblInvoiceId.Text = "-";
            lblSalesOrderId.Text = "-";
            lblTotalAmount.Text = "-";
            lblStatus.Text = "-";
        }
    }


}
