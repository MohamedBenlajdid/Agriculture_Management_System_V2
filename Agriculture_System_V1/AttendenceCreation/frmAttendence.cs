using Agriculture_System_V1.UserControles.Attendences;
using Agriculture_System_V1.WorkerCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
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

namespace Agriculture_System_V1.AttendenceCreation
{
    public partial class frmAttendence : Form
    {
        private AttendanceService _attendanceService;
        private CurrentUser _currentUser;
        private WorkerService _workerService;

        private int _currentAttendanceId = 0;
        private bool _isEditMode = false;

        public frmAttendence()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(AttendanceService attendanceService,
            WorkerService workerService,CurrentUser currentUser)
        {
            _attendanceService = attendanceService;
            _currentUser = currentUser;
            _workerService = workerService;

            ucAttendence1.OnAttendanceIdChanged += OnAttendanceIdChanged;
            ucAttendence1.OnSelectWorkerClicked += OpenWorkerSelector;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucAttendance
        // =====================================
        private void OnAttendanceIdChanged(int attendanceId)
        {
            _currentAttendanceId = attendanceId;
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadAttendance(int attendanceId)
        {
            var result = _attendanceService.GetById(attendanceId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Attendance not found");
                return;
            }

            _isEditMode = true;

            ucAttendence1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucAttendence1.ValidateData())
                return;

            var model = ucAttendence1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _attendanceService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Attendance updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _attendanceService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newId = result.Data;

                // 🔥 send ID back to UC
                ucAttendence1.SetAttendanceId(newId);

                _isEditMode = true;

                MessageBox.Show("Attendance created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentAttendanceId = 0;

            ucAttendence1.Clear();
        }

        // =====================================
        // WORKER SELECTOR
        // =====================================
        private void OpenWorkerSelector()
        {
            var frm = new frmWorkerFinder();
            frm.Init(_workerService,_currentUser);

            frm.OnWorkerSelected += (workerId) =>
            {
                ucAttendence1.SetWorker(workerId);
            };

            frm.ShowDialog();
        }
    }

}
