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

namespace Agriculture_System_V1.CustomerCreation
{
    public partial class frmCustomerFinder : Form
    {
        private CustomerService _customerService;
        private CurrentUser _currentUser;

        private int _selectedCustomerId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnCustomerSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleMode = false;
        private int _forcedCustomerId = 0;

        public frmCustomerFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(CustomerService customerService, CurrentUser currentUser)
        {
            _customerService = customerService;
            _currentUser = currentUser;

            ucCustomerDetails1.Init(_customerService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one customer, no search)
        // =====================================================
        public void LoadSingleCustomer(int customerId)
        {
            _forceSingleMode = true;
            _forcedCustomerId = customerId;

            groupBox1.Enabled = false; // disable search panel

            LoadCustomer(customerId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Customer ID");
            cbFilterBy.Items.Add("Customer Name");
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

            if (cbFilterBy.SelectedIndex == 0) // ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Customer ID");
                    return;
                }

                LoadCustomer(id);
            }
            else // Name
            {
                var result = _customerService.GetByName(_currentUser.TenantId,
                    filter);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindCustomer(result.Data);
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadCustomer(int customerId)
        {
            var result = _customerService.GetById(customerId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Customer not found");
                return;
            }

            BindCustomer(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindCustomer(CustomerModel customer)
        {
            _selectedCustomerId = customer.CustomerId;

            ucCustomerDetails1.LoadCustomer(customer.CustomerId);

            OnCustomerSelected?.Invoke(_selectedCustomerId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId <= 0)
            {
                MessageBox.Show("No customer selected");
                return;
            }

            OnCustomerSelected?.Invoke(_selectedCustomerId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

}
