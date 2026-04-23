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

namespace Agriculture_System_V1.UserControles.Customers
{
    public partial class ucCustomerDetails : UserControl
    {
        private CustomerService _customerService;
        private CurrentUser _currentUser;

        private CustomerModel _customer;

        public ucCustomerDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (CustomerId access outside control)
        // =====================================
        public int CustomerId => _customer?.CustomerId ?? 0;

        public event Action<int> OnCustomerLoaded;

        private void RaiseCustomerLoaded()
        {
            OnCustomerLoaded?.Invoke(CustomerId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(CustomerService customerService, CurrentUser currentUser)
        {
            _customerService = customerService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD CUSTOMER DATA
        // =====================================
        public Result<bool> LoadCustomer(int customerId)
        {
            if (_customerService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _customerService.GetById(customerId);

            if (!result.IsSuccess)
            {
                _customer = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _customer = result.Data;

            BindData(_customer);

            RaiseCustomerLoaded();

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(CustomerModel customer)
        {
            lblCustomerId.Text = customer.CustomerId.ToString();
            lblName.Text = customer.Name ?? "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblCustomerId.Text = "-";
            lblName.Text = "-";
        }
    }


}
