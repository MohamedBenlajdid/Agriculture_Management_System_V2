using Agriculture_System_V1_BLL.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.ucPerson
{
    public partial class ucPerson : UserControl
    {
        private PersonModel _currentPerson;

        public ucPerson()
        {
            InitializeComponent();
            this.cbCountries.LoadCountriesAsync();
        }

        // =====================================================
        // LOAD DATA INTO UI
        // =====================================================
        public void LoadPerson(PersonModel person)
        {
            if (person == null)
                return;

            _currentPerson = person;

            txtFirstName.Text = person.FirstName;
            txtLastName.Text = person.LastName;
            txtPhone.Text = person.Phone;
            txtEmail.Text = person.Email;

            this.cbCountries.SelectById(person.CountryId);
        }

        // =====================================================
        // GET MODEL FROM UI
        // =====================================================
        public PersonModel GetPerson()
        {
            return new PersonModel
            {
                PersonId = _currentPerson?.PersonId ?? 0,

                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),

                CountryId = cbCountries.SelectedCountryId,

                IsActive = true
            };
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last name is required");
                return false;
            }

            if (cbCountries.SelectedCountryId == -1)
            {
                MessageBox.Show("Please select a country");
                return false;
            }

            return true;
        }

        // =====================================================
        // CLEAR FORM (ADD MODE)
        // =====================================================
        public void Clear()
        {
            _currentPerson = null;

            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            cbCountries.ResetSelection();
        }
    }
}
