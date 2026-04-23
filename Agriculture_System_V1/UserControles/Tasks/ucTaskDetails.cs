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

namespace Agriculture_System_V1.UserControles.Tasks
{
    public partial class ucTaskDetails : UserControl
    {
        private TaskService _taskService;
        private CurrentUser _currentUser;

        private TaskModel _task;

        public ucTaskDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (TaskId access outside control)
        // =====================================
        public int TaskId => _task?.TaskId ?? 0;

        public event Action<int> OnTaskLoaded;

        private void RaiseTaskLoaded()
        {
            OnTaskLoaded?.Invoke(TaskId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(TaskService taskService, CurrentUser currentUser)
        {
            _taskService = taskService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD TASK DATA
        // =====================================
        public Result<bool> LoadTask(int taskId)
        {
            if (_taskService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _taskService.GetById(taskId);

            if (!result.IsSuccess)
            {
                _task = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _task = result.Data;

            BindData(_task);

            RaiseTaskLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(TaskModel task)
        {
            lblTaskId.Text = task.TaskId.ToString();

            // From JOIN (Name = Parcel Name)
            lblParcelName.Text = !string.IsNullOrWhiteSpace(task.ParcelName)
                ? task.ParcelName
                : "-";

            lblPlantingId.Text = task.PlantingId > 0
                ? task.PlantingId.ToString()
                : "-";

            // Task Type enum name
            lblTaskType.Text = Enum.IsDefined(typeof(TaskType), task.TaskTypeId)
                ? ((TaskType)task.TaskTypeId).ToString()
                : "-";

            // Task Status enum name
            lblStatus.Text = Enum.IsDefined(typeof(
                Agriculture_System_V1_BLL.Services.TaskStatus), task.StatusId)
                ? ((Agriculture_System_V1_BLL.Services.TaskStatus)task.StatusId).ToString()
                : "-";

            lblScheduledDate.Text = task.ScheduledDate != default
                ? task.ScheduledDate.ToString("yyyy-MM-dd")
                : "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblTaskId.Text = "-";
            lblParcelName.Text = "-";
            lblPlantingId.Text = "-";
            lblTaskType.Text = "-";
            lblStatus.Text = "-";
            lblScheduledDate.Text = "-";
        }
    }
}
