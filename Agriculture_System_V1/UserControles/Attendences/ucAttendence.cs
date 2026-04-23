using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.ServicesFactory;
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
    public partial class ucAttendence : UserControl
    {
        private AttendanceModel _entity;
        private bool _isEditMode;

        public ucAttendence()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (AttendanceId access outside control)
        // =====================================================
        public int AttendanceId => _entity?.AttendanceId ?? 0;

        public event Action<int> OnAttendanceIdChanged;

        private void RaiseAttendanceIdChanged()
        {
            OnAttendanceIdChanged?.Invoke(AttendanceId);
        }

        // =====================================================
        // ATTENDANCE ID HANDLING
        // =====================================================
        public void SetAttendanceId(int attendanceId)
        {
            if (_entity == null)
                _entity = new AttendanceModel();

            _entity.AttendanceId = attendanceId;

            lblAttendenceId.Text = attendanceId > 0 ? attendanceId.ToString() : "N/A";

            RaiseAttendanceIdChanged();
        }

        // =====================================================
        // WORKER HANDLING
        // =====================================================
        public void SetWorker(int workerId, string workerName = null)
        {
            if (_entity == null)
                _entity = new AttendanceModel();

            _entity.WorkerId = workerId;
            _entity.WorkerName = workerName;

            lblWorkerId.Text = workerId > 0
                ? (workerName != null ? $"{workerId} - {workerName}" : workerId.ToString())
                : "N/A";
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(AttendanceModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetAttendanceId(entity.AttendanceId);
            SetWorker(entity.WorkerId, entity.WorkerName);

            nudHoursWorked.Value = entity.HoursWorked;
            dtpWorkingDate.Value = entity.WorkDate;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public AttendanceModel GetEntity()
        {
            if (_entity == null)
                _entity = new AttendanceModel();

            _entity.AttendanceId = AttendanceId;

            _entity.HoursWorked = nudHoursWorked.Value;
            _entity.WorkDate = dtpWorkingDate.Value;
            _entity.TenantId = ServiceFactory._currentUser.TenantId;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (_entity.WorkerId <= 0)
            {
                MessageBox.Show("Worker is required");
                return false;
            }

            if (nudHoursWorked.Value <= 0)
            {
                MessageBox.Show("Hours worked must be greater than 0");
                return false;
            }

            return true;
        }

        // =====================================================
        // CLEAR
        // =====================================================
        public void Clear()
        {
            _entity = null;
            _isEditMode = false;

            SetAttendanceId(0);
            SetWorker(0);

            nudHoursWorked.Value = 0;
            dtpWorkingDate.Value = DateTime.Now;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            nudHoursWorked.Enabled = true;
            dtpWorkingDate.Enabled = true;
            linkSelectWorker.Enabled = true;
        }

        // =====================================================
        // LINK EVENTS
        // =====================================================
        public event Action OnSelectWorkerClicked;

        private void linkSelectWorker_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectWorkerClicked?.Invoke();
        }
    }

}
