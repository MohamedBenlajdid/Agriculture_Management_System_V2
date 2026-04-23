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

namespace Agriculture_System_V1.UserControles.Stocks
{
    public partial class ucStockDetails : UserControl
    {
        private StockService _stockService;
        private CurrentUser _currentUser;

        private StockModel _stock;

        public ucStockDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (Composite Key Access)
        // =====================================
        public int ProductId => _stock?.ProductId ?? 0;
        public int FarmId => _stock?.FarmId ?? 0;

        public event Action<int, int> OnStockLoaded;

        private void RaiseStockLoaded()
        {
            OnStockLoaded?.Invoke(ProductId, FarmId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(StockService stockService, CurrentUser currentUser)
        {
            _stockService = stockService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD STOCK DATA
        // =====================================
        public Result<bool> LoadStock(int productId, int farmId)
        {
            if (_stockService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _stockService.Get(_currentUser.TenantId
                ,productId, farmId);

            if (!result.IsSuccess)
            {
                _stock = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _stock = result.Data;

            BindData(_stock);

            RaiseStockLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(StockModel stock)
        {
            lblProductName.Text = string.IsNullOrWhiteSpace(stock.ProductName)
                ? "-"
                : stock.ProductName;

            lblFarmName.Text = string.IsNullOrWhiteSpace(stock.FarmName)
                ? "-"
                : stock.FarmName;

            lblQuantityOnHand.Text = stock.QuantityOnHand.ToString("0.##");
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblProductName.Text = "-";
            lblFarmName.Text = "-";
            lblQuantityOnHand.Text = "-";
        }
    }


}
