using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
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
    public partial class frmParcelFinder : Form
    {
        private ParcelService _parcelService;
        private CurrentUser _currentUser;

        private int _selectedParcelId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnParcelSelected;

        // =====================================================
        // MODE (READ ONLY / SINGLE MODE)
        // =====================================================
        private bool _forceSingleParcelMode = false;
        private int _forcedParcelId = 0;

        public frmParcelFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(ParcelService parcelService, CurrentUser currentUser)
        {
            _parcelService = parcelService;
            _currentUser = currentUser;

            ucParcelDetails1.Init(_parcelService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one parcel, no search)
        // =====================================================
        public void LoadSingleParcel(int parcelId)
        {
            _forceSingleParcelMode = true;
            _forcedParcelId = parcelId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadParcel(parcelId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Parcel ID");
            cbFilterBy.Items.Add("Parcel Name");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleParcelMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            // =========================
            // FILTER BY ID
            // =========================
            if (cbFilterBy.SelectedIndex == 0)
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Parcel ID");
                    return;
                }

                LoadParcel(id);
            }
            // =========================
            // FILTER BY NAME
            // =========================
            else
            {
                var result = _parcelService.GetByName(filter,
                    _currentUser.TenantId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindParcel(result.Data);
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadParcel(int parcelId)
        {
            var result = _parcelService.GetById(parcelId,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Parcel not found");
                return;
            }

            BindParcel(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindParcel(ParcelModel parcel)
        {
            _selectedParcelId = parcel.ParcelId;

            ucParcelDetails1.LoadParcel(parcel.ParcelId);

            OnParcelSelected?.Invoke(_selectedParcelId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedParcelId <= 0)
            {
                MessageBox.Show("No parcel selected");
                return;
            }

            OnParcelSelected?.Invoke(_selectedParcelId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }


}
