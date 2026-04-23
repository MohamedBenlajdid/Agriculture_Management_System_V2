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

namespace Agriculture_System_V1.UserControles.Parcels
{
    public partial class ucParcelDetails : UserControl
    {
        private ParcelService _parcelService;
        private CurrentUser _currentUser;

        private ParcelModel _parcel;

        public ucParcelDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (ParcelId access outside control)
        // =====================================
        public int ParcelId => _parcel?.ParcelId ?? 0;

        public event Action<int> OnParcelLoaded;

        private void RaiseParcelLoaded()
        {
            OnParcelLoaded?.Invoke(ParcelId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(ParcelService parcelService, CurrentUser currentUser)
        {
            _parcelService = parcelService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD PARCEL DATA
        // =====================================
        public Result<bool> LoadParcel(int parcelId)
        {
            if (_parcelService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _parcelService.GetById(parcelId ,
                _currentUser.TenantId);

            if (!result.IsSuccess)
            {
                _parcel = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _parcel = result.Data;

            BindData(_parcel);

            RaiseParcelLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(ParcelModel parcel)
        {
            lblParcelId.Text = parcel.ParcelId.ToString();
            lblFarmName.Text =  parcel.FarmName?? "-";
            lblName.Text = parcel.Name ?? "-";
            lblArea.Text = parcel.Area.ToString("0.##");
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblParcelId.Text = "-";
            lblFarmName.Text = "-";
            lblName.Text = "-";
            lblArea.Text = "-";
        }
    }


}
