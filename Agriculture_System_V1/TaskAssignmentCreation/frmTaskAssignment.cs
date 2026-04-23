using Agriculture_System_V1.TaskCreation;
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

namespace Agriculture_System_V1.TaskAssignmentCreation
{
    public partial class frmTaskAssignment : Form
    {
        private TaskAssignmentService _taskAssignmentService;
        private CurrentUser _currentUser;
        private TaskService _taskService;
        private WorkerService _workerService;

        private int _currentTaskId = 0;
        private int _currentWorkerId = 0;
        private bool _isEditMode = false;

        public frmTaskAssignment()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(TaskAssignmentService taskAssignmentService,
            TaskService taskService,
            WorkerService workerService
            , CurrentUser currentUser)
        {
            _taskAssignmentService = taskAssignmentService;
            _currentUser = currentUser;
            _taskService = taskService;
            _workerService = workerService;

            ucTaskAssignment1.OnTaskIdChanged += OnTaskIdChanged;
            ucTaskAssignment1.OnWorkerIdChanged += OnWorkerIdChanged;

            ucTaskAssignment1.OnSelectTaskClicked += OpenTaskSelector;
            ucTaskAssignment1.OnSelectWorkerClicked += OpenWorkerSelector;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucTaskAssignment
        // =====================================
        private void OnTaskIdChanged(int taskId)
        {
            _currentTaskId = taskId;
        }

        private void OnWorkerIdChanged(int workerId)
        {
            _currentWorkerId = workerId;
        }


        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucTaskAssignment1.ValidateData())
                return;

            var model = ucTaskAssignment1.GetEntity();

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _taskAssignmentService.AssignWorker(model.TaskId,
                    model.WorkerId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Task assignment updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _taskAssignmentService.AssignWorker(model.TaskId,
                    model.WorkerId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                _isEditMode = true;

                // 🔥 optional refresh UI after insert
                ucTaskAssignment1.LoadEntity(model, true);

                MessageBox.Show("Task assignment created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentTaskId = 0;
            _currentWorkerId = 0;

            ucTaskAssignment1.Clear();
        }

        // =====================================
        // TASK SELECTOR
        // =====================================
        private void OpenTaskSelector()
        {
            var frm = new frmTaskFinder();

            frm.Init(_taskService, _currentUser);

            frm.OnTaskSelected += (taskId) =>
            {

                ucTaskAssignment1.SetTaskId(taskId);
            };

            frm.ShowDialog();
        }

        // =====================================
        // WORKER SELECTOR
        // =====================================
        private void OpenWorkerSelector()
        {
            var frm = new frmWorkerFinder();

            frm.Init(_workerService, _currentUser);

            frm.OnWorkerSelected += (workerId) =>
            {
                ucTaskAssignment1.SetWorkerId(workerId);
            };

            frm.ShowDialog();
        }



    }


}
