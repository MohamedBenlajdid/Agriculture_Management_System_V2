using Agriculture_System_V1.CustomerCreation;
using Agriculture_System_V1.FarmCreation;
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

namespace Agriculture_System_V1.SalesOrderCreation
{
    public partial class frmSalesOrder : Form
    {
        private SalesOrderService _salesOrderService;
        private CurrentUser _currentUser;
        private CustomerService _customerService;
        private FarmService _farmService;

        private int _currentSalesOrderId = 0;
        private bool _isEditMode = false;

        public frmSalesOrder()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(SalesOrderService salesOrderService,
            CustomerService customerService,
            FarmService farmService
            , CurrentUser currentUser)
        {
            _salesOrderService = salesOrderService;
            _currentUser = currentUser;
            _customerService = customerService;
            _farmService = farmService;

            ucSalesOrder1.OnSalesOrderIdChanged += OnSalesOrderIdChanged;
            ucSalesOrder1.OnCustomerIdChanged += OnCustomerIdChanged;
            ucSalesOrder1.OnFarmIdChanged += OnFarmIdChanged;

            ucSalesOrder1.OnSelectCustomerClicked += OpenCustomerSelector;
            ucSalesOrder1.OnSelectFarmClicked += OpenFarmSelector;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucSalesOrder
        // =====================================
        private void OnSalesOrderIdChanged(int salesOrderId)
        {
            _currentSalesOrderId = salesOrderId;
        }

        private void OnCustomerIdChanged(int customerId)
        {
            // optional tracking if needed
        }

        private void OnFarmIdChanged(int farmId)
        {
            // optional tracking if needed
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadSalesOrder(int salesOrderId)
        {
            var result = _salesOrderService.GetById(salesOrderId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Sales Order not found");
                return;
            }

            _isEditMode = true;

            ucSalesOrder1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucSalesOrder1.ValidateData())
                return;

            var model = ucSalesOrder1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _salesOrderService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Sales order updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _salesOrderService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newId = result.Data;

                // 🔥 send ID back to UC
                ucSalesOrder1.SetSalesOrderId(newId);

                _isEditMode = true;

                MessageBox.Show("Sales order created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentSalesOrderId = 0;

            ucSalesOrder1.Clear();
        }

        // =====================================
        // CUSTOMER SELECTOR
        // =====================================
        private void OpenCustomerSelector()
        {
            frmCustomerFinder frm = new frmCustomerFinder();
            frm.Init(_customerService,_currentUser);
            frm.OnCustomerSelected += (customerId) =>
            {

                ucSalesOrder1.SetCustomer(customerId);
            };

            frm.ShowDialog();
        }

        // =====================================
        // FARM SELECTOR
        // =====================================
        private void OpenFarmSelector()
        {
            var frm = new frmFarmFinder();
            frm.Init(_farmService,_currentUser);
            frm.OnFarmSelected += (farmId) =>
            {

                ucSalesOrder1.SetFarm(farmId);
            };

            frm.ShowDialog();
        }
    }


}
