using Agriculture_System_V1_BLL.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.Workers
{
    public partial class ucWorker : UserControl
    {
        private WorkerModel _entity;
        private bool _isEditMode;

        public ucWorker()
        {
            InitializeComponent();
        }

        // =====================================================
        // 🔹 DELEGATION (WorkerId access outside control)
        // =====================================================
        public int WorkerId => _entity?.WorkerId ?? 0;

        public event Action<int> OnWorkerIdChanged;

        private void RaiseWorkerIdChanged()
        {
            OnWorkerIdChanged?.Invoke(WorkerId);
        }

        // =====================================================
        // 🔹 FARM DELEGATION (IMPORTANT)
        // =====================================================
        public int FarmId => _entity?.FarmId ?? 0;

        public event Action<int> OnFarmIdChanged;

        private void RaiseFarmIdChanged()
        {
            OnFarmIdChanged?.Invoke(FarmId);
        }

        // =====================================================
        // WORKER ID HANDLING
        // =====================================================
        public void SetWorkerId(int workerId)
        {
            if (_entity == null)
                _entity = new WorkerModel();

            _entity.WorkerId = workerId;

            lblWorkerId.Text = workerId > 0 ? workerId.ToString() : "N/A";

            RaiseWorkerIdChanged();
        }

        // =====================================================
        // FARM HANDLING
        // =====================================================
        public void SetFarm(int farmId)
        {
            if (_entity == null)
                _entity = new WorkerModel();

            _entity.FarmId = farmId;

            lblFarmId.Text = farmId > 0 ? farmId.ToString() : "N/A";

            RaiseFarmIdChanged();
        }

        // =====================================================
        // LOAD ENTITY (EDIT MODE)
        // =====================================================
        public void LoadEntity(WorkerModel entity, bool isEditMode = true)
        {
            if (entity == null)
                return;

            _entity = entity;
            _isEditMode = isEditMode;

            SetWorkerId(entity.WorkerId);
            SetFarm(entity.FarmId);

            txtFullName.Text = entity.FullName;

            ApplyMode();
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public WorkerModel GetEntity()
        {
            if (_entity == null)
                _entity = new WorkerModel();

            _entity.WorkerId = WorkerId;
            _entity.FarmId = FarmId;
            _entity.FullName = txtFullName.Text.Trim();
            _entity.IsDeleted = false;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Worker full name is required");
                return false;
            }

            if (FarmId <= 0)
            {
                MessageBox.Show("Farm must be selected");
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

            SetWorkerId(0);
            SetFarm(0);

            txtFullName.Clear();
        }

        // =====================================================
        // MODE
        // =====================================================
        private void ApplyMode()
        {
            txtFullName.ReadOnly = false;
            linkSelectFarm.Enabled = true;
        }

        // =====================================================
        // 🔹 FARM SELECTION (IMPORTANT HOOK)
        // =====================================================
        public event Action OnSelectFarmClicked;

        private void linkSelectFarm_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OnSelectFarmClicked?.Invoke();
        }
    }


}
