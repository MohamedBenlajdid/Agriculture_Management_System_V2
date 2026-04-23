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

namespace Agriculture_System_V1.UserControles.Farms
{
    public partial class ucFarmDetails : UserControl
    {
        private FarmService _farmService;
        private CurrentUser _currentUser;

        private FarmModel _farm;

        public ucFarmDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (FarmId access outside control)
        // =====================================
        public int FarmId => _farm?.FarmId ?? 0;

        public event Action<int> OnFarmLoaded;

        private void RaiseFarmLoaded()
        {
            OnFarmLoaded?.Invoke(FarmId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(FarmService farmService, CurrentUser currentUser)
        {
            _farmService = farmService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD FARM DATA
        // =====================================
        public Result<bool> LoadFarm(int farmId)
        {
            if (_farmService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _farmService.GetById(farmId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                _farm = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _farm = result.Data;

            BindData(_farm);

            RaiseFarmLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(FarmModel farm)
        {
            lblFarmId.Text = farm.FarmId.ToString();
            lblName.Text = farm.Name ?? "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblFarmId.Text = "-";
            lblName.Text = "-";
        }
    }


}
