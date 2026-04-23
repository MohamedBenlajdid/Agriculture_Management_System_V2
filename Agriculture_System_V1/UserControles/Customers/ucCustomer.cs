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

namespace Agriculture_System_V1.UserControles.Customers
{
    public partial class ucCustomer : UserControl
    {
        private CustomerModel _entity;
        private bool _isEditMode;

        public ucCustomer()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (CustomerId access outside control)
        // =====================================================
        public int CustomerId => _entity?.CustomerId ?? 0;

        public event Action<int> OnCustomerIdChanged;

        private void RaiseCustomerIdChanged()
        {
            OnCustomerIdChanged?.Invoke(CustomerId);
        }

        // =====================================================
        // CUSTOMER ID HANDLING
        // =====================================================
        public void SetCustomerId(int customerId)
        {
            if (_entity == null)
                _entity = new CustomerModel();

            _entity.CustomerId = customerId;

            lblCustomerId.Text = customerId > 0 ? customerId.ToString() : "N/A";

            RaiseCustomerIdChanged(); // 🔥 notify listeners
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(CustomerModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetCustomerId(entity.CustomerId);

            txtName.Text = entity.Name;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public CustomerModel GetEntity()
        {
            if (_entity == null)
                _entity = new CustomerModel();

            _entity.CustomerId = CustomerId;
            _entity.Name = txtName.Text.Trim();
            _entity.TenantId = ServiceFactory._currentUser.TenantId;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Customer name is required");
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

            SetCustomerId(0);

            txtName.Clear();
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            txtName.ReadOnly = false;
        }
    }


}
