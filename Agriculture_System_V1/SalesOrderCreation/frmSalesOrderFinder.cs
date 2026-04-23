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

namespace Agriculture_System_V1.SalesOrderCreation
{
    public partial class frmSalesOrderFinder : Form
    {
        private SalesOrderService _salesOrderService;
        private CurrentUser _currentUser;

        private int _selectedSalesOrderId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnSalesOrderSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleMode = false;
        private int _forcedSalesOrderId = 0;

        public frmSalesOrderFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(SalesOrderService salesOrderService, CurrentUser currentUser)
        {
            _salesOrderService = salesOrderService;
            _currentUser = currentUser;

            ucSalesOrderDetails1.Init(_salesOrderService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only one sales order, no search)
        // =====================================================
        public void LoadSingleSalesOrder(int salesOrderId)
        {
            _forceSingleMode = true;
            _forcedSalesOrderId = salesOrderId;

            groupBox1.Enabled = false; // disable search panel

            LoadSalesOrder(salesOrderId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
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

            if (cbFilterBy.SelectedIndex == 0) // ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Sales Order ID");
                    return;
                }

                LoadSalesOrder(id);
            }
        //    else if (cbFilterBy.SelectedIndex == 1) // Customer Name
        //    {
        //        var result = _salesOrderService.GetByCustomerName(filter);

        //        if (!result.IsSuccess)
        //        {
        //            MessageBox.Show(string.Join("\n", result.Errors));
        //            return;
        //        }

        //        BindSalesOrder(result.Data);
        //    }
        //    else // Farm Name
        //    {
        //        var result = _salesOrderService.GetByFarmName(filter);

        //        if (!result.IsSuccess)
        //        {
        //            MessageBox.Show(string.Join("\n", result.Errors));
        //            return;
        //        }

        //        BindSalesOrder(result.Data);
        //    }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadSalesOrder(int salesOrderId)
        {
            var result = _salesOrderService.GetById(salesOrderId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Sales order not found");
                return;
            }

            BindSalesOrder(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindSalesOrder(SalesOrderModel order)
        {
            _selectedSalesOrderId = order.SalesOrderId;

            ucSalesOrderDetails1.LoadSalesOrder(order.SalesOrderId);

            OnSalesOrderSelected?.Invoke(_selectedSalesOrderId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedSalesOrderId <= 0)
            {
                MessageBox.Show("No sales order selected");
                return;
            }

            OnSalesOrderSelected?.Invoke(_selectedSalesOrderId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }


}
