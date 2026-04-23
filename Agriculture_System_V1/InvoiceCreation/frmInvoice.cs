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

namespace Agriculture_System_V1.InvoiceCreation
{
    public partial class frmInvoice : Form
    {
        private InvoiceService _invoiceService;
        private CurrentUser _currentUser;
        private SalesOrderService _salesOrderService;

        private int _currentInvoiceId = 0;
        private bool _isEditMode = false;

        public frmInvoice()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(InvoiceService invoiceService,
            SalesOrderService salesOrderService, CurrentUser currentUser)
        {
            _invoiceService = invoiceService;
            _currentUser = currentUser;
            _salesOrderService = salesOrderService;

            ucInvoice1.OnInvoiceIdChanged += OnInvoiceIdChanged;
            ucInvoice1.OnSelectSalesOrderClicked += OpenSalesOrderSelector;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucInvoice
        // =====================================
        private void OnInvoiceIdChanged(int invoiceId)
        {
            _currentInvoiceId = invoiceId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadInvoice(int invoiceId)
        {
            var result = _invoiceService.GetById(invoiceId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Invoice not found");
                return;
            }

            _isEditMode = true;

            ucInvoice1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucInvoice1.ValidateData())
                return;

            var model = ucInvoice1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _invoiceService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Invoice updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _invoiceService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newId = result.Data;

                // 🔥 send ID back to UC
                ucInvoice1.SetInvoiceId(newId);

                _isEditMode = true;

                MessageBox.Show("Invoice created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentInvoiceId = 0;

            ucInvoice1.Clear();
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
                ucInvoice1.SetSalesOrder(salesOrderId);
            };

            frm.ShowDialog();
        }
    }
}
