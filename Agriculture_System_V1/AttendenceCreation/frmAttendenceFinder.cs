using Agriculture_System_V1.UserControles.Attendences;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Agriculture_System_V1.AttendenceCreation
{
    public partial class frmAttendenceFinder : Form
    {
        private AttendanceService _attendanceService;
        private CurrentUser _currentUser;

        private int _selectedAttendanceId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnAttendanceSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleAttendanceMode = false;
        private int _forcedAttendanceId = 0;

        public frmAttendenceFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(AttendanceService attendanceService, CurrentUser currentUser)
        {
            _attendanceService = attendanceService;
            _currentUser = currentUser;

            ucAttendenceDetails1.Init(_attendanceService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one attendance, no search)
        // =====================================================
        public void LoadSingleAttendance(int attendanceId)
        {
            _forceSingleAttendanceMode = true;
            _forcedAttendanceId = attendanceId;

            groupBox1.Enabled = false; // disable search panel

            LoadAttendance(attendanceId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Attendance ID");
            cbFilterBy.Items.Add("Worker Name");
            cbFilterBy.Items.Add("Date");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleAttendanceMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            if (cbFilterBy.SelectedIndex == 0) // ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Attendance ID");
                    return;
                }

                LoadAttendance(id);
            }
            //else // Worker Name or Date (simple example)
            //{
            //    var result = _attendanceService.GetByDateRange(filter);

            //    if (!result.IsSuccess)
            //    {
            //        MessageBox.Show(string.Join("\n", result.Errors));
            //        return;
            //    }

            //    BindAttendance(result.Data);
            //}
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadAttendance(int attendanceId)
        {
            var result = _attendanceService.GetById(attendanceId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Attendance not found");
                return;
            }

            BindAttendance(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindAttendance(AttendanceModel attendance)
        {
            _selectedAttendanceId = attendance.AttendanceId;

            ucAttendenceDetails1.LoadAttendance(attendance.AttendanceId);

            OnAttendanceSelected?.Invoke(_selectedAttendanceId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedAttendanceId <= 0)
            {
                MessageBox.Show("No attendance selected");
                return;
            }

            OnAttendanceSelected?.Invoke(_selectedAttendanceId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
