using Agriculture_System_V1.FarmCreation;
using Agriculture_System_V1.HarvestCreation;
using Agriculture_System_V1.ProductCreation;
using Agriculture_System_V1.SalesOrderCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.StockMovementCreation
{
    public partial class frmStockMovement : Form
    {
        private StockMovementService _movementService;
        private CurrentUser _currentUser;
        private ProductService _productService;
        private FarmService _farmService;
        private SalesOrderService _salesOrderService;
        private HarvestService _harvestService;

        private int _currentMovementId = 0;
        private bool _isEditMode = false;

        public frmStockMovement()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(StockMovementService movementService, 
            ProductService productService,
            FarmService farmService ,
            SalesOrderService salesOrderService,
            HarvestService harvestService,
            CurrentUser currentUser)
        {
            _movementService = movementService;
            _currentUser = currentUser;
            _productService = productService;
            _farmService = farmService;
            _salesOrderService = salesOrderService;
            _harvestService = harvestService;   
            

            ucStockMovement1.OnStockMovementIdChanged += OnStockMovementIdChanged;

            ucStockMovement1.OnSelectProductRequested += OnSelectProductRequested;
            ucStockMovement1.OnSelectFarmRequested += OnSelectFarmRequested;
            ucStockMovement1.OnSelectReferenceRequested += OnSelectReferenceRequested;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucStockMovement
        // =====================================
        private void OnStockMovementIdChanged(int id)
        {
            _currentMovementId = id;
        }

        // =====================================
        // 🔹 PRODUCT SELECTION
        // =====================================
        private void OnSelectProductRequested()
        {
            var frm = new frmProductFinder();
            frm.Init(_productService,_currentUser);

            int selectedId = 0;
            string name = null;

            frm.OnProductSelected += (id) =>
            {
                selectedId = id;
            };

            frm.ShowDialog();

            if (selectedId > 0)
                ucStockMovement1.SetProduct(selectedId, name);
        }

        // =====================================
        // 🔹 FARM SELECTION
        // =====================================
        private void OnSelectFarmRequested()
        {
            var frm = new frmFarmFinder();
            frm.Init(_farmService,_currentUser);

            int selectedId = 0;
            string name = null;

            frm.OnFarmSelected += (id) =>
            {
                selectedId = id;
            };

            frm.ShowDialog();

            if (selectedId > 0)
                ucStockMovement1.SetFarm(selectedId, name);
        }

        // =====================================
        // 🔹 REFERENCE SELECTION
        // =====================================
        private void OnSelectReferenceRequested()
        {
            // ⚠️ This depends on selected ReferenceType
            var model = ucStockMovement1.GetEntity();

            if (model.ReferenceTypeId == null || model.ReferenceTypeId == 0)
            {
                MessageBox.Show("Select reference type first");
                return;
            }

            int selectedRefId = 0;

            switch ((StockReferenceType)model.ReferenceTypeId)
            {
                case StockReferenceType.Harvest:
                    var frmHarvest = new frmHarvestFinder();
                    frmHarvest.Init(_harvestService, _currentUser);
                    frmHarvest.OnHarvestSelected += (id) => selectedRefId = id;
                    frmHarvest.ShowDialog();
                    break;

                case StockReferenceType.Sale:
                    frmSalesOrderFinder frmSale = new frmSalesOrderFinder();
                    frmSale.Init(_salesOrderService, _currentUser);
                    frmSale.OnSalesOrderSelected += (id) => selectedRefId = id;
                    frmSale.ShowDialog();
                    break;

                //case StockReferenceType.Purchase:
                //    var frmPurchase = new frmPurchaseFinder();
                //    frmPurchase.OnPurchaseSelected += (id) => selectedRefId = id;
                //    frmPurchase.ShowDialog();
                //    break;

                default:
                    MessageBox.Show("Reference selection not supported for this type");
                    return;
            }

            if (selectedRefId > 0)
                ucStockMovement1.SetReference(selectedRefId);
        }

        // =====================================
        // LOAD FOR VIEW (NO EDIT)
        // =====================================
        public void LoadStockMovement(int id)
        {
            var result = _movementService.GetById(id, _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Stock movement not found");
                return;
            }

            _isEditMode = true;

            ucStockMovement1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT ONLY – IMPORTANT)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucStockMovement1.ValidateData())
                return;

            if (_isEditMode)
            {
                MessageBox.Show("Stock movements cannot be edited");
                return;
            }

            var model = ucStockMovement1.GetEntity();

            // 🔥 enforce tenant
            model.TenantId = _currentUser.TenantId;

            var result = _movementService.Create(model);

            if (!result.IsSuccess)
            {
                MessageBox.Show(string.Join("\n", result.Errors));
                return;
            }

            int newId = result.Data;

            ucStockMovement1.SetStockMovementId(newId);

            _isEditMode = true;

            MessageBox.Show("Stock movement created successfully");
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentMovementId = 0;

            ucStockMovement1.Clear();
        }
    }
}
