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

namespace Agriculture_System_V1.SalesOrderItemCreation
{
    public partial class frmSalesOrderItemFinder : Form
    {
        private SalesOrderItemService _salesOrderItemService;
        private CurrentUser _currentUser;

        private int _selectedSalesOrderItemId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnSalesOrderItemSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleMode = false;
        private int _forcedSalesOrderItemId = 0;

        public frmSalesOrderItemFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(SalesOrderItemService salesOrderItemService, CurrentUser currentUser)
        {
            _salesOrderItemService = salesOrderItemService;
            _currentUser = currentUser;

            ucSalesOrderItemDetails1.Init(_salesOrderItemService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one item, no search)
        // =====================================================
        public void LoadSingleSalesOrderItem(int salesOrderItemId)
        {
            _forceSingleMode = true;
            _forcedSalesOrderItemId = salesOrderItemId;

            groupBox1.Enabled = false; // disable search panel

            LoadSalesOrderItem(salesOrderItemId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Item ID");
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
                    MessageBox.Show("Invalid Item ID");
                    return;
                }

                LoadSalesOrderItem(id);
            }
            //else if (cbFilterBy.SelectedIndex == 1) // Product Name
            //{
            //    var result = _salesOrderItemService.GetByProductName(filter);

            //    if (!result.IsSuccess)
            //    {
            //        MessageBox.Show(string.Join("\n", result.Errors));
            //        return;
            //    }

            //    BindSalesOrderItem(result.Data);
            //}
            //else // Sales Order ID
            //{
            //    if (!int.TryParse(filter, out int orderId))
            //    {
            //        MessageBox.Show("Invalid Sales Order ID");
            //        return;
            //    }

            //    var result = _salesOrderItemService.GetBySalesOrderId(orderId);

            //    if (!result.IsSuccess)
            //    {
            //        MessageBox.Show(string.Join("\n", result.Errors));
            //        return;
            //    }

            //    BindSalesOrderItem(result.Data);
            //}
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadSalesOrderItem(int salesOrderItemId)
        {
            var result = _salesOrderItemService.GetById(salesOrderItemId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Sales order item not found");
                return;
            }

            BindSalesOrderItem(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindSalesOrderItem(SalesOrderItemModel item)
        {
            _selectedSalesOrderItemId = item.SalesOrderItemId;

            ucSalesOrderItemDetails1.LoadSalesOrderItem(item.SalesOrderItemId);

            OnSalesOrderItemSelected?.Invoke(_selectedSalesOrderItemId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedSalesOrderItemId <= 0)
            {
                MessageBox.Show("No item selected");
                return;
            }

            OnSalesOrderItemSelected?.Invoke(_selectedSalesOrderItemId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
