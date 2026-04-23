using Agriculture_System_V1_BLL.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.TaskAssignment
{
    public partial class ucTaskAssignment : UserControl
    {
        private TaskAssignmentModel _entity;
        private bool _isEditMode;

        public ucTaskAssignment()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (TaskId + WorkerId access outside)
        // =====================================================
        public int TaskId => _entity?.TaskId ?? 0;
        public int WorkerId => _entity?.WorkerId ?? 0;

        public event Action<int> OnTaskIdChanged;
        public event Action<int> OnWorkerIdChanged;

        private void RaiseTaskIdChanged()
        {
            OnTaskIdChanged?.Invoke(TaskId);
        }

        private void RaiseWorkerIdChanged()
        {
            OnWorkerIdChanged?.Invoke(WorkerId);
        }

        // =====================================================
        // TASK ID HANDLING
        // =====================================================
        public void SetTaskId(int taskId)
        {
            if (_entity == null)
                _entity = new TaskAssignmentModel();

            _entity.TaskId = taskId;

            lblTaskId.Text = taskId > 0 ? taskId.ToString() : "N/A";

            RaiseTaskIdChanged();
        }

        // =====================================================
        // WORKER ID HANDLING
        // =====================================================
        public void SetWorkerId(int workerId, string workerName = null)
        {
            if (_entity == null)
                _entity = new TaskAssignmentModel();

            _entity.WorkerId = workerId;
            _entity.WorkerName = workerName;

            lblWorkerId.Text = workerId > 0
                ? $"{workerId} - {workerName}"
                : "N/A";

            RaiseWorkerIdChanged();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(TaskAssignmentModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetTaskId(entity.TaskId);
            SetWorkerId(entity.WorkerId, entity.WorkerName);

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public TaskAssignmentModel GetEntity()
        {
            if (_entity == null)
                _entity = new TaskAssignmentModel();

            _entity.TaskId = TaskId;
            _entity.WorkerId = WorkerId;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (TaskId <= 0)
            {
                MessageBox.Show("Task must be selected");
                return false;
            }

            if (WorkerId <= 0)
            {
                MessageBox.Show("Worker must be selected");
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

            SetTaskId(0);
            SetWorkerId(0);

            lblTaskId.Text = "N/A";
            lblWorkerId.Text = "N/A";
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            // selection links enabled only in edit mode
            linkSelectTask.Enabled = true;
            linkSelectWorker.Enabled = true;
        }

        // =====================================================
        // 🔗 LINK EVENTS (Selection triggers)
        // =====================================================
        public event Action OnSelectTaskClicked;
        public event Action OnSelectWorkerClicked;

        private void linkSelectTask_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectTaskClicked?.Invoke();
        }

        private void linkSelectWorker_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectWorkerClicked?.Invoke();
        }
    }



}
