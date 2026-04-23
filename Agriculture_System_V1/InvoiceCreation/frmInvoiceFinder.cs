using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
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
    public partial class frmInvoiceFinder : Form
    {
        private InvoiceService _invoiceService;
        private CurrentUser _currentUser;

        private int _selectedInvoiceId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnInvoiceSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleMode = false;
        private int _forcedInvoiceId = 0;

        public frmInvoiceFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(InvoiceService invoiceService, CurrentUser currentUser)
        {
            _invoiceService = invoiceService;
            _currentUser = currentUser;

            ucInvoiceDetails1.Init(_invoiceService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only one invoice, no search)
        // =====================================================
        public void LoadSingleInvoice(int invoiceId)
        {
            _forceSingleMode = true;
            _forcedInvoiceId = invoiceId;

            groupBox1.Enabled = false; // disable search panel

            LoadInvoice(invoiceId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Invoice ID");
            cbFilterBy.Items.Add("Sales Order ID");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            if (cbFilterBy.SelectedIndex == 0) // Invoice ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Invoice ID");
                    return;
                }

                LoadInvoice(id);
            }
            else // Sales Order ID
            {
                if (!int.TryParse(filter, out int salesOrderId))
                {
                    MessageBox.Show("Invalid Sales Order ID");
                    return;
                }

                var result = _invoiceService.GetBySalesOrder(salesOrderId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindInvoice(result.Data.First());
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadInvoice(int invoiceId)
        {
            var result = _invoiceService.GetById(invoiceId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Invoice not found");
                return;
            }

            BindInvoice(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindInvoice(InvoiceModel invoice)
        {
            _selectedInvoiceId = invoice.InvoiceId;

            ucInvoiceDetails1.LoadInvoice(invoice.InvoiceId);

            OnInvoiceSelected?.Invoke(_selectedInvoiceId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedInvoiceId <= 0)
            {
                MessageBox.Show("No invoice selected");
                return;
            }

            OnInvoiceSelected?.Invoke(_selectedInvoiceId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
