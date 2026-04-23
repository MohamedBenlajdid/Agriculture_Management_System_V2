using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.FarmCreation
{
    public partial class frmFarm : Form
    {
        private FarmService _farmService;
        private CurrentUser _currentUser;

        private int _currentFarmId = 0;
        private bool _isEditMode = false;

        public frmFarm()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(FarmService farmService, CurrentUser currentUser)
        {
            _farmService = farmService;
            _currentUser = currentUser;

            ucFarm1.OnFarmIdChanged += OnFarmIdChanged;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucFarm
        // =====================================
        private void OnFarmIdChanged(int farmId)
        {
            _currentFarmId = farmId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadFarm(int farmId)
        {
            var result = _farmService.GetById(farmId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Farm not found");
                return;
            }

            _isEditMode = true;

            ucFarm1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucFarm1.ValidateData())
                return;

            var model = ucFarm1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _farmService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Farm updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _farmService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newFarmId = result.Data;

                // 🔥 IMPORTANT: send ID back to UserControl
                ucFarm1.SetFarmId(newFarmId);

                _isEditMode = true;

                MessageBox.Show("Farm created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentFarmId = 0;

            ucFarm1.Clear();
        }
    }

}
