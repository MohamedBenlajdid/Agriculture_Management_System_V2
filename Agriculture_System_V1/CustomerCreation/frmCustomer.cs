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

namespace Agriculture_System_V1.CustomerCreation
{
    public partial class frmCustomer : Form
    {
        private CustomerService _customerService;
        private CurrentUser _currentUser;

        private int _currentCustomerId = 0;
        private bool _isEditMode = false;

        public frmCustomer()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(CustomerService customerService, CurrentUser currentUser)
        {
            _customerService = customerService;
            _currentUser = currentUser;

            ucCustomer1.OnCustomerIdChanged += OnCustomerIdChanged;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucCustomer
        // =====================================
        private void OnCustomerIdChanged(int customerId)
        {
            _currentCustomerId = customerId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadCustomer(int customerId)
        {
            var result = _customerService.GetById(customerId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Customer not found");
                return;
            }

            _isEditMode = true;

            ucCustomer1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucCustomer1.ValidateData())
                return;

            var model = ucCustomer1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _customerService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Customer updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _customerService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newCustomerId = result.Data;

                // 🔥 send ID back to UserControl
                ucCustomer1.SetCustomerId(newCustomerId);

                _isEditMode = true;

                MessageBox.Show("Customer created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentCustomerId = 0;

            ucCustomer1.Clear();
        }
    }

}
