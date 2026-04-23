using Agriculture_System_V1.FarmCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.ParcelCreation
{
    public partial class frmParcel : Form
    {
        private ParcelService _parcelService;
        private FarmService _farmService;
        private CurrentUser _currentUser;

        private int _currentParcelId = 0;
        private bool _isEditMode = false;

        public frmParcel()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(
            ParcelService parcelService,
            FarmService farmService,
            CurrentUser currentUser)
        {
            _parcelService = parcelService;
            _farmService = farmService;
            _currentUser = currentUser;

            // 🔹 UC EVENTS
            ucParcel1.OnParcelIdChanged += OnParcelIdChanged;
            ucParcel1.OnFarmSelectionRequested += OnFarmSelectionRequested;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucParcel
        // =====================================
        private void OnParcelIdChanged(int parcelId)
        {
            _currentParcelId = parcelId;
        }

        private void OnFarmSelectionRequested()
        {
            using (var frm = new frmFarmFinder())
            {
                frm.Init(_farmService, _currentUser);

                frm.OnFarmSelected += (farmId) =>
                {
                    ucParcel1.SetFarmId(farmId);
                };

                frm.ShowDialog();
            }
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadParcel(int parcelId)
        {
            var result = _parcelService.GetById(parcelId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Parcel not found");
                return;
            }

            _isEditMode = true;

            ucParcel1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucParcel1.ValidateData())
                return;

            var model = ucParcel1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _parcelService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Parcel updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _parcelService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newParcelId = result.Data;

                // 🔥 IMPORTANT: sync UC
                ucParcel1.SetParcelId(newParcelId);

                _isEditMode = true;

                MessageBox.Show("Parcel created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentParcelId = 0;

            ucParcel1.Clear();
        }
    }

}
