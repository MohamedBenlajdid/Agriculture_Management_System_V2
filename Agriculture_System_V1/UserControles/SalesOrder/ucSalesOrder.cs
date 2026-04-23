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

namespace Agriculture_System_V1.UserControles.SalesOrder
{
    public partial class ucSalesOrder : UserControl
    {
        private SalesOrderModel _entity;
        private bool _isEditMode;

        public ucSalesOrder()
        {
            InitializeComponent();
            LoadStatusEnum();
        }

        // =====================================================
        // 🔹 DELEGATION (IDs access outside control)
        // =====================================================
        public int SalesOrderId => _entity?.SalesOrderId ?? 0;
        public int CustomerId => _entity?.CustomerId ?? 0;
        public int FarmId => _entity?.FarmId ?? 0;

        public event Action<int> OnSalesOrderIdChanged;
        public event Action<int> OnCustomerIdChanged;
        public event Action<int> OnFarmIdChanged;

        private void RaiseSalesOrderIdChanged()
        {
            OnSalesOrderIdChanged?.Invoke(SalesOrderId);
        }

        private void RaiseCustomerIdChanged()
        {
            OnCustomerIdChanged?.Invoke(CustomerId);
        }

        private void RaiseFarmIdChanged()
        {
            OnFarmIdChanged?.Invoke(FarmId);
        }

        // =====================================================
        // SALES ORDER ID HANDLING
        // =====================================================
        public void SetSalesOrderId(int salesOrderId)
        {
            if (_entity == null)
                _entity = new SalesOrderModel();

            _entity.SalesOrderId = salesOrderId;

            lblSalesOrderId.Text = salesOrderId > 0 ? salesOrderId.ToString() : "N/A";

            RaiseSalesOrderIdChanged();
        }

        // =====================================================
        // CUSTOMER HANDLING
        // =====================================================
        public void SetCustomer(int customerId)
        {
            if (_entity == null)
                _entity = new SalesOrderModel();

            _entity.CustomerId = customerId;

            lblCustomerId.Text = customerId > 0
                ? $"{customerId}"
                : "N/A";

            RaiseCustomerIdChanged();
        }

        // =====================================================
        // FARM HANDLING
        // =====================================================
        public void SetFarm(int farmId)
        {
            if (_entity == null)
                _entity = new SalesOrderModel();

            _entity.FarmId = farmId;

            lblFarmId.Text = farmId > 0
                ? $"{farmId} "
                : "N/A";

            RaiseFarmIdChanged();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(SalesOrderModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetSalesOrderId(entity.SalesOrderId);
            SetCustomer(entity.CustomerId);
            SetFarm(entity.FarmId);

            dtpOrderDate.Value = entity.OrderDate == default
                ? DateTime.Now
                : entity.OrderDate;

            cbStatusId.SelectedValue = entity.StatusId;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public SalesOrderModel GetEntity()
        {
            if (_entity == null)
                _entity = new SalesOrderModel();

            _entity.SalesOrderId = SalesOrderId;
            _entity.CustomerId = CustomerId;
            _entity.FarmId = FarmId;
            _entity.TenantId = ServiceFactory._currentUser.TenantId;

            _entity.OrderDate = dtpOrderDate.Value;
            _entity.StatusId = Convert.ToInt32(cbStatusId.SelectedValue);

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (CustomerId <= 0)
            {
                MessageBox.Show("Customer is required");
                return false;
            }

            if (FarmId <= 0)
            {
                MessageBox.Show("Farm is required");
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

            SetSalesOrderId(0);
            SetCustomer(0);
            SetFarm(0);

            dtpOrderDate.Value = DateTime.Now;
            cbStatusId.SelectedIndex = -1;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            dtpOrderDate.Enabled = true;
            cbStatusId.Enabled = true;
        }

        // =====================================================
        // STATUS ENUM BINDING
        // =====================================================
        private void LoadStatusEnum()
        {
            cbStatusId.DataSource = Enum.GetValues(typeof(SalesOrderStatus))
                .Cast<SalesOrderStatus>()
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
        public event Action OnSelectCustomerClicked;
        public event Action OnSelectFarmClicked;

        private void linkSelectCustomer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectCustomerClicked?.Invoke();
        }

        private void linkSelectFarm_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectFarmClicked?.Invoke();
        }
    }


}
