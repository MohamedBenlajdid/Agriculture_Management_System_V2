using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Attendences
{
    public partial class ucAttendenceDetails : UserControl
    {
        private AttendanceService _attendanceService;
        private CurrentUser _currentUser;

        private AttendanceModel _attendance;

        public ucAttendenceDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (AttendanceId access outside control)
        // =====================================
        public int AttendanceId => _attendance?.AttendanceId ?? 0;

        public event Action<int> OnAttendanceLoaded;

        private void RaiseAttendanceLoaded()
        {
            OnAttendanceLoaded?.Invoke(AttendanceId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(AttendanceService attendanceService, CurrentUser currentUser)
        {
            _attendanceService = attendanceService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD ATTENDANCE DATA
        // =====================================
        public Result<bool> LoadAttendance(int attendanceId)
        {
            if (_attendanceService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _attendanceService.GetById(attendanceId);

            if (!result.IsSuccess)
            {
                _attendance = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _attendance = result.Data;

            BindData(_attendance);

            RaiseAttendanceLoaded();

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(AttendanceModel attendance)
        {
            lblAttendenceId.Text = attendance.AttendanceId.ToString();
            lblWorkerName.Text = attendance.WorkerName ?? "-";
            lblHoursWorked.Text = attendance.HoursWorked.ToString("0.##");
            lblWorkDate.Text = attendance.WorkDate.ToShortDateString();
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblAttendenceId.Text = "-";
            lblWorkerName.Text = "-";
            lblHoursWorked.Text = "-";
            lblWorkDate.Text = "-";
        }
    }


}
