using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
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

namespace Agriculture_System_V1.UserControles.Invoices
{
    public partial class ucInvoice : UserControl
    {
        private InvoiceModel _entity;
        private bool _isEditMode;

        public ucInvoice()
        {
            InitializeComponent();
            LoadStatusEnum();
        }

        // =====================================================
        // 🔹 DELEGATION (InvoiceId access outside control)
        // =====================================================
        public int InvoiceId => _entity?.InvoiceId ?? 0;

        public event Action<int> OnInvoiceIdChanged;

        private void RaiseInvoiceIdChanged()
        {
            OnInvoiceIdChanged?.Invoke(InvoiceId);
        }

        // =====================================================
        // INVOICE ID HANDLING
        // =====================================================
        public void SetInvoiceId(int invoiceId)
        {
            if (_entity == null)
                _entity = new InvoiceModel();

            _entity.InvoiceId = invoiceId;

            lblInvoiceId.Text = invoiceId > 0 ? invoiceId.ToString() : "N/A";

            RaiseInvoiceIdChanged();
        }

        // =====================================================
        // SALES ORDER HANDLING
        // =====================================================
        public void SetSalesOrder(int salesOrderId)
        {
            if (_entity == null)
                _entity = new InvoiceModel();

            _entity.SalesOrderId = salesOrderId;

            lblSalesOrderId.Text = salesOrderId > 0
                ? salesOrderId.ToString()
                : "N/A";
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(InvoiceModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetInvoiceId(entity.InvoiceId);
            SetSalesOrder(entity.SalesOrderId);

            nudTotalAmount.Value = entity.TotalAmount;

            cbStatusId.SelectedValue = entity.StatusId;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public InvoiceModel GetEntity()
        {
            if (_entity == null)
                _entity = new InvoiceModel();

            _entity.InvoiceId = InvoiceId;
            _entity.SalesOrderId = _entity.SalesOrderId;

            _entity.TotalAmount = nudTotalAmount.Value;
            _entity.StatusId = Convert.ToInt32(cbStatusId.SelectedValue);
            _entity.TenantId = ServiceFactory._currentUser.TenantId;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (_entity.SalesOrderId <= 0)
            {
                MessageBox.Show("Sales order is required");
                return false;
            }

            if (nudTotalAmount.Value <= 0)
            {
                MessageBox.Show("Total amount must be greater than 0");
                return false;
            }

            if (cbStatusId.SelectedValue == null)
            {
                MessageBox.Show("Status is required");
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

            SetInvoiceId(0);
            SetSalesOrder(0);

            nudTotalAmount.Value = 0;
            cbStatusId.SelectedIndex = -1;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            nudTotalAmount.Enabled = true;
            cbStatusId.Enabled = true;
            linkSelectSalesOrder.Enabled = true;
        }

        // =====================================================
        // STATUS ENUM BINDING
        // =====================================================
        private void LoadStatusEnum()
        {
            cbStatusId.DataSource = Enum.GetValues(typeof(InvoiceStatus))
                .Cast<InvoiceStatus>()
                .Select(e => new
                {
                    Id = (int)e,
                    Name = e.ToString()
                })
                .ToList();

            cbStatusId.DisplayMember = "Name";
            cbStatusId.ValueMember = "Id";
        }

        // =====================================================
        // LINK EVENTS
        // =====================================================
        public event Action OnSelectSalesOrderClicked;

        private void linkSelectSalesOrder_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectSalesOrderClicked?.Invoke();
        }
    }


}
