using Agriculture_System_V1.FarmCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.WorkerCreation
{
    public partial class frmWorker : Form
    {
        private WorkerService _workerService;
        private CurrentUser _currentUser;
        private FarmService _farmService;

        private int _currentWorkerId = 0;
        private bool _isEditMode = false;

        public frmWorker()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(WorkerService workerService,FarmService 
            farmService, CurrentUser currentUser)
        {
            _workerService = workerService;
            _currentUser = currentUser;
            _farmService = farmService;

            ucWorker1.OnWorkerIdChanged += OnWorkerIdChanged;
            ucWorker1.OnSelectFarmClicked += OnSelectFarmClicked;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucWorker
        // =====================================
        private void OnWorkerIdChanged(int workerId)
        {
            _currentWorkerId = workerId;
        }

        // =====================================
        // 🔹 FARM SELECTION
        // =====================================
        private void OnSelectFarmClicked()
        {
            var frm = new frmFarmFinder();

            frm.Init(_farmService, _currentUser);

            frm.OnFarmSelected += (farmId) =>
            {
                ucWorker1.SetFarm(farmId);
            };

            frm.ShowDialog();
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadWorker(int workerId)
        {
            var result = _workerService.GetById(workerId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Worker not found");
                return;
            }

            _isEditMode = true;

            ucWorker1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucWorker1.ValidateData())
                return;

            var model = ucWorker1.GetEntity();

            // 🔥 IMPORTANT (Tenant context)
            model.TenantId = _currentUser.TenantId;

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _workerService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Worker updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _workerService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newWorkerId = result.Data;

                // 🔥 IMPORTANT: sync ID back to UC
                ucWorker1.SetWorkerId(newWorkerId);

                _isEditMode = true;

                MessageBox.Show("Worker created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentWorkerId = 0;

            ucWorker1.Clear();
        }
    }


}
