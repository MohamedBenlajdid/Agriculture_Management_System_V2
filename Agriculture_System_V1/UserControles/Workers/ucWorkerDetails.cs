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

namespace Agriculture_System_V1.UserControles.Workers
{
    public partial class ucWorkerDetails : UserControl
    {
        private WorkerService _workerService;
        private CurrentUser _currentUser;

        private WorkerModel _worker;

        public ucWorkerDetails()
        {
            InitializeComponent();
        }

        // =====================================
        // 🔹 DELEGATION (WorkerId access outside control)
        // =====================================
        public int WorkerId => _worker?.WorkerId ?? 0;

        public event Action<int> OnWorkerLoaded;

        private void RaiseWorkerLoaded()
        {
            OnWorkerLoaded?.Invoke(WorkerId);
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(WorkerService workerService, CurrentUser currentUser)
        {
            _workerService = workerService;
            _currentUser = currentUser;
        }

        // =====================================
        // LOAD WORKER DATA
        // =====================================
        public Result<bool> LoadWorker(int workerId)
        {
            if (_workerService == null || _currentUser == null)
                return Result<bool>.Failure("Control not initialized");

            var result = _workerService.GetById(workerId);

            if (!result.IsSuccess)
            {
                _worker = null;
                ClearLabels();
                return Result<bool>.Failure(result.Errors);
            }

            _worker = result.Data;

            BindData(_worker);

            RaiseWorkerLoaded(); // 🔥 notify outside world

            return Result<bool>.Success(true);
        }

        // =====================================
        // BIND DATA TO UI
        // =====================================
        private void BindData(WorkerModel worker)
        {
            lblWorkerId.Text = worker.WorkerId.ToString();
            lblFarmName.Text =  worker.FarmName;
            lblFullName.Text = worker.FullName ?? "-";
        }

        // =====================================
        // CLEAR UI
        // =====================================
        private void ClearLabels()
        {
            lblWorkerId.Text = "-";
            lblFarmName.Text = "-";
            lblFullName.Text = "-";
        }
    }
}
