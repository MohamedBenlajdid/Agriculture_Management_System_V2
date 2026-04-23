using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Tasks
{
    public partial class ucTask : UserControl
    {
        private TaskModel _entity;
        private bool _isEditMode;

        public ucTask()
        {
            InitializeComponent();

            LoadTaskTypes();
            LoadTaskStatuses();

        }

        private void LoadTaskTypes()
        {
            var taskTypes = Enum.GetValues(typeof(TaskType))
                .Cast<TaskType>()
                .Where(x => x != TaskType.Unknown)
                .Select(x => new
                {
                    Id = (int)x,
                    Name = x.ToString()
                })
                .ToList();

            cbTaskTypeId.DataSource = taskTypes;
            cbTaskTypeId.DisplayMember = "Name";
            cbTaskTypeId.ValueMember = "Id";
            cbTaskTypeId.SelectedIndex = -1;
        }

        private void LoadTaskStatuses()
        {
            var statuses = Enum.GetValues(typeof(
                Agriculture_System_V1_BLL.Services.TaskStatus))
                .Cast<Agriculture_System_V1_BLL.Services.TaskStatus>()
                .Where(x => x != Agriculture_System_V1_BLL.Services.TaskStatus
                .Unknown)
                .Select(x => new
                {
                    Id = (int)x,
                    Name = x.ToString()
                })
                .ToList();

            cbStatusId.DataSource = statuses;
            cbStatusId.DisplayMember = "Name";
            cbStatusId.ValueMember = "Id";
            cbStatusId.SelectedIndex = -1;
        }



        // =====================================================
        // 🔹 DELEGATION (TaskId access outside control)
        // =====================================================
        public int TaskId => _entity?.TaskId ?? 0;

        public event Action<int> OnTaskIdChanged;

        private void RaiseTaskIdChanged()
        {
            OnTaskIdChanged?.Invoke(TaskId);
        }

        // =====================================================
        // 🔹 PARCEL DELEGATION
        // =====================================================
        public int ParcelId => _entity?.ParcelId ?? 0;

        public event Action<int> OnParcelIdChanged;

        private void RaiseParcelIdChanged()
        {
            OnParcelIdChanged?.Invoke(ParcelId);
        }

        // =====================================================
        // 🔹 PLANTING DELEGATION
        // =====================================================
        public int PlantingId => _entity?.PlantingId ?? 0;

        public event Action<int> OnPlantingIdChanged;

        private void RaisePlantingIdChanged()
        {
            OnPlantingIdChanged?.Invoke(PlantingId);
        }

        // =====================================================
        // TASK ID HANDLING
        // =====================================================
        public void SetTaskId(int taskId)
        {
            if (_entity == null)
                _entity = new TaskModel();

            _entity.TaskId = taskId;

            lblTaskId.Text = taskId > 0 ? taskId.ToString() : "N/A";

            RaiseTaskIdChanged();
        }

        // =====================================================
        // PARCEL HANDLING
        // =====================================================
        public void SetParcel(int parcelId, string parcelName = null)
        {
            if (_entity == null)
                _entity = new TaskModel();

            _entity.ParcelId = parcelId;

            lblParcelId.Text = parcelId > 0 ? parcelId.ToString() : "N/A";

            RaiseParcelIdChanged();
        }

        // =====================================================
        // PLANTING HANDLING
        // =====================================================
        public void SetPlanting(int plantingId)
        {
            if (_entity == null)
                _entity = new TaskModel();

            _entity.PlantingId = plantingId;

            lblPlantingId.Text = plantingId > 0 ? plantingId.ToString() : "N/A";

            RaisePlantingIdChanged();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(TaskModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetTaskId(entity.TaskId);
            SetParcel(entity.ParcelId);
            SetPlanting(entity.PlantingId);

            cbTaskTypeId.SelectedValue = entity.TaskTypeId;
            cbStatusId.SelectedValue = entity.StatusId;
            dtpScheduledDate.Value = entity.ScheduledDate;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public TaskModel GetEntity()
        {
            if (_entity == null)
                _entity = new TaskModel();

            _entity.TaskId = TaskId;
            _entity.ParcelId = ParcelId;
            _entity.PlantingId = PlantingId;
            _entity.TaskTypeId = Convert.ToInt32(cbTaskTypeId.SelectedValue);
            _entity.StatusId = Convert.ToInt32(cbStatusId.SelectedValue);
            _entity.ScheduledDate = dtpScheduledDate.Value;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (ParcelId <= 0)
            {
                MessageBox.Show("Parcel must be selected");
                return false;
            }

            if (PlantingId <= 0)
            {
                MessageBox.Show("Planting must be selected");
                return false;
            }

            if (cbTaskTypeId.SelectedValue == null)
            {
                MessageBox.Show("Task type is required");
                return false;
            }

            if (cbStatusId.SelectedValue == null)
            {
                MessageBox.Show("Status is required");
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
            SetParcel(0);
            SetPlanting(0);

            cbTaskTypeId.SelectedIndex = -1;
            cbStatusId.SelectedIndex = -1;
            dtpScheduledDate.Value = DateTime.Now;
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            cbTaskTypeId.Enabled = true;
            cbStatusId.Enabled = true;
            dtpScheduledDate.Enabled = true;

            linkSelectParcel.Enabled = true;
            linkSelectPlanting.Enabled = true;
        }

        // =====================================================
        // 🔹 LINK EVENTS (OUTSIDE CONTROL HANDLING)
        // =====================================================
        public event Action OnSelectParcelClicked;
        public event Action OnSelectPlantingClicked;

        private void linkSelectParcel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectParcelClicked?.Invoke();
        }

        private void linkSelectPlanting_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectPlantingClicked?.Invoke();
        }
    }


}
