using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.ServicesFactory;
using Agriculture_System_V1_DAL.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Agriculture_System_V1.CustomControles
{
    internal class cbCountries : ComboBox
    {
        private readonly CountryService _countryService;

        // 🔹 Store loaded data
        private List<CountryModel> _countries = new();

        public cbCountries()
        {
            // 🔥 Get service from factory
            _countryService = ServiceFactory.CreateCountryService();

            // UI settings
            this.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // =====================================================
        // LOAD DATA
        // =====================================================
        public async Task LoadCountriesAsync(bool includePlaceholder = true)
        {
            var result =  _countryService.GetAllActive();

            if (result == null)
                return;

            _countries = result.Data.ToList();

            if (includePlaceholder)
            {
                _countries.Insert(0, new CountryModel
                {
                    CountryId = -1,
                    Name = "-- Select Country --"
                });
            }

            BindData();
        }

        // =====================================================
        // BINDING
        // =====================================================
        private void BindData()
        {
            this.DataSource = null;
            this.DataSource = _countries;

            this.DisplayMember = nameof(CountryModel.Name);
            this.ValueMember = nameof(CountryModel.CountryId);
        }

        // =====================================================
        // SELECTED VALUE (CountryId)
        // =====================================================

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedCountryId
        {
            get
            {
                if (SelectedValue == null)
                    return -1;

                return (int)SelectedValue;
            }
            set
            {
                SelectedValue = value;
            }
        }

        // =====================================================
        // SELECTED ITEM (FULL OBJECT)
        // =====================================================
        public CountryModel? SelectedCountry
        {
            get => SelectedItem as CountryModel;
        }

        // =====================================================
        // SELECT BY ID
        // =====================================================
        public void SelectById(int countryId)
        {
            SelectedValue = countryId;
        }

        // =====================================================
        // RESET
        // =====================================================
        public void ResetSelection()
        {
            if (_countries.Any())
                SelectedIndex = 0;
        }
    }
}
