using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.StockMovements
{
    public partial class ucStockMovementDetails : UserControl
    {
        private StockMovementService _movementService;
        private CurrentUser _currentUser;

        private StockMovementModel _movement;

        public ucStockMovementDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (StockMovementId access)
        // =====================================
        public int StockMovementId => _movement?.StockMovementId ?? 0;

        public event Action<int> OnStockMovementLoaded;

        private void RaiseStockMovementLoaded()
        {
            OnStockMovementLoaded?.Invoke(StockMovementId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(StockMovementService movementService, CurrentUser currentUser)
        {
            _movementService = movementService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD DATA
        // =====================================
        public Result<bool> LoadStockMovement(int stockMovementId)
        {
            if (_movementService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _movementService.GetById(stockMovementId, _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                _movement = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _movement = result.Data;

            BindData(_movement);

            RaiseStockMovementLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(StockMovementModel movement)
        {
            lblStockMovementId.Text = movement.StockMovementId.ToString();

            lblProductName.Text = string.IsNullOrWhiteSpace(movement.ProductName)
                ? "-"
                : movement.ProductName;

            lblFarmName.Text = string.IsNullOrWhiteSpace(movement.FarmName)
                ? "-"
                : movement.FarmName;

            lblQuantity.Text = movement.Quantity.ToString("0.##");

            lblMovementTypeName.Text = GetMovementTypeName(movement.MovementTypeId);

            lblReferenceTypeName.Text = GetReferenceTypeName(movement.ReferenceTypeId);

            lblReferenceId.Text = movement.ReferenceId.HasValue
                ? movement.ReferenceId.Value.ToString()
                : "-";

            lblMovementDate.Text = movement.MovementDate == default
                ? "-"
                : movement.MovementDate.ToString("yyyy-MM-dd");
        }

        // =====================================
        // ENUM HELPERS
        // =====================================
        private string GetMovementTypeName(int movementTypeId)
        {
            byte value = Convert.ToByte(movementTypeId);

            return Enum.IsDefined(typeof(StockMovementType), value)
                ? ((StockMovementType)value).ToString()
                : "-";
        }

        private string GetReferenceTypeName(int? referenceTypeId)
        {
            if (!referenceTypeId.HasValue)
                return "-";

            byte value = Convert.ToByte(referenceTypeId.Value);

            return Enum.IsDefined(typeof(StockReferenceType), value)
                ? ((StockReferenceType)value).ToString()
                : "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblStockMovementId.Text = "-";
            lblProductName.Text = "-";
            lblFarmName.Text = "-";
            lblQuantity.Text = "-";
            lblMovementTypeName.Text = "-";
            lblReferenceTypeName.Text = "-";
            lblReferenceId.Text = "-";
            lblMovementDate.Text = "-";
        }
    }
}
