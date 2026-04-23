using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.StockMovements
{
    public partial class ucStockMovement : UserControl
    {
        private StockMovementModel _entity;
        private bool _isEditMode;

        public ucStockMovement()
        {
            InitializeComponent();
            LoadCombos();
        }

        // =====================================================
        // 🔹 DELEGATION (StockMovementId)
        // =====================================================
        public int StockMovementId => _entity?.StockMovementId ?? 0;

        public event Action<int> OnStockMovementIdChanged;

        private void RaiseStockMovementIdChanged()
        {
            OnStockMovementIdChanged?.Invoke(StockMovementId);
        }

        // =====================================================
        // 🔹 SELECTION EVENTS
        // =====================================================
        public event Action OnSelectProductRequested;
        public event Action OnSelectFarmRequested;
        public event Action OnSelectReferenceRequested;

        private void linkSelectProduct_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            => OnSelectProductRequested?.Invoke();

        private void linkSelectFarm_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            => OnSelectFarmRequested?.Invoke();

        private void linkSelectReference_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            => OnSelectReferenceRequested?.Invoke();

        // =====================================================
        // ID HANDLING
        // =====================================================
        public void SetStockMovementId(int id)
        {
            if (_entity == null)
                _entity = new StockMovementModel();

            _entity.StockMovementId = id;

            lblStockMovementId.Text = id > 0 ? id.ToString() : "N/A";

            RaiseStockMovementIdChanged();
        }

        public void SetProduct(int productId, string productName = null)
        {
            if (_entity == null)
                _entity = new StockMovementModel();

            _entity.ProductId = productId;

            lblProductId.Text = productId > 0
                ? $"{productId} - {productName}"
                : "N/A";
        }

        public void SetFarm(int farmId, string farmName = null)
        {
            if (_entity == null)
                _entity = new StockMovementModel();

            _entity.FarmId = farmId;

            lblFarmId.Text = farmId > 0
                ? $"{farmId} - {farmName}"
                : "N/A";
        }

        public void SetReference(int? referenceId)
        {
            if (_entity == null)
                _entity = new StockMovementModel();

            _entity.ReferenceId = referenceId;

            lblReferenceId.Text = referenceId.HasValue
                ? referenceId.Value.ToString()
                : "N/A";
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(StockMovementModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetStockMovementId(entity.StockMovementId);
            SetProduct(entity.ProductId, entity.ProductName);
            SetFarm(entity.FarmId, entity.FarmName);
            SetReference(entity.ReferenceId);

            cbMovementTypeId.SelectedValue = entity.MovementTypeId;
            cbReferenceTypeId.SelectedValue = entity.ReferenceTypeId ?? 0;

            nudQuantity.Value = entity.Quantity > 0 ? entity.Quantity : 0;
            dtpMovementDate.Value = entity.MovementDate == default
                ? DateTime.Now
                : entity.MovementDate;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public StockMovementModel GetEntity()
        {
            if (_entity == null)
                _entity = new StockMovementModel();

            _entity.StockMovementId = StockMovementId;
            _entity.ProductId = _entity.ProductId;
            _entity.FarmId = _entity.FarmId;

            _entity.MovementTypeId = (int)cbMovementTypeId.SelectedValue;
            _entity.Quantity = nudQuantity.Value;

            _entity.ReferenceTypeId = (int?)cbReferenceTypeId.SelectedValue;
            _entity.ReferenceId = GetReferenceId();

            _entity.MovementDate = dtpMovementDate.Value;

            _entity.TenantId = ServiceFactory._currentUser.TenantId;


            return _entity;
        }

        private int? GetReferenceId()
        {
            return _entity?.ReferenceId;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (_entity == null || _entity.ProductId <= 0)
            {
                MessageBox.Show("Product is required");
                return false;
            }

            if (_entity.FarmId <= 0)
            {
                MessageBox.Show("Farm is required");
                return false;
            }

            if (cbMovementTypeId.SelectedIndex < 0)
            {
                MessageBox.Show("Movement type is required");
                return false;
            }

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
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

            SetStockMovementId(0);
            SetProduct(0);
            SetFarm(0);
            SetReference(null);

            cbMovementTypeId.SelectedIndex = -1;
            cbReferenceTypeId.SelectedIndex = 0;

            nudQuantity.Value = 0;
            dtpMovementDate.Value = DateTime.Now;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            // Movement records usually should not be edited later
            bool isEditable = !_isEditMode;

            cbMovementTypeId.Enabled = isEditable;
            linkSelectProduct.Enabled = isEditable;
            linkSelectFarm.Enabled = isEditable;
            linkSelectReference.Enabled = isEditable;

            nudQuantity.Enabled = true;
            dtpMovementDate.Enabled = true;
        }

        // =====================================================
        // COMBO LOADING
        // =====================================================
        private void LoadCombos()
        {
            // Movement Type
            cbMovementTypeId.DataSource = Enum.GetValues(typeof(StockMovementType))
                .Cast<StockMovementType>()
                .Select(x => new
                {
                    Id = (int)x,
                    Name = x.ToString()
                })
                .ToList();

            cbMovementTypeId.DisplayMember = "Name";
            cbMovementTypeId.ValueMember = "Id";

            // Reference Type
            cbReferenceTypeId.DataSource = Enum.GetValues(typeof(StockReferenceType))
                .Cast<StockReferenceType>()
                .Select(x => new
                {
                    Id = (int)x,
                    Name = x.ToString()
                })
                .ToList();

            cbReferenceTypeId.DisplayMember = "Name";
            cbReferenceTypeId.ValueMember = "Id";
        }
    }
}
