using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.WorkerCreation
{
    public partial class frmWorkerFinder : Form
    {
        private WorkerService _workerService;
        private CurrentUser _currentUser;

        private int _selectedWorkerId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnWorkerSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleWorkerMode = false;
        private int _forcedWorkerId = 0;

        public frmWorkerFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(WorkerService workerService, CurrentUser currentUser)
        {
            _workerService = workerService;
            _currentUser = currentUser;

            ucWorkerDetails1.Init(_workerService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one worker, no search)
        // =====================================================
        public void LoadSingleWorker(int workerId)
        {
            _forceSingleWorkerMode = true;
            _forcedWorkerId = workerId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadWorker(workerId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Worker ID");
            cbFilterBy.Items.Add("Full Name");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleWorkerMode)
                return;

            string filter = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            if (cbFilterBy.SelectedIndex == 0) // ID
            {
                if (!int.TryParse(filter, out int id))
                {
                    MessageBox.Show("Invalid Worker ID");
                    return;
                }

                LoadWorker(id);
            }
            else // Full Name
            {
                var result = _workerService.GetByFullName(filter);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                BindWorker(result.Data);
            }
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadWorker(int workerId)
        {
            var result = _workerService.GetById(workerId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Worker not found");
                return;
            }

            BindWorker(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindWorker(WorkerModel worker)
        {
            _selectedWorkerId = worker.WorkerId;

            ucWorkerDetails1.LoadWorker(worker.WorkerId);

            OnWorkerSelected?.Invoke(_selectedWorkerId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedWorkerId <= 0)
            {
                MessageBox.Show("No worker selected");
                return;
            }

            OnWorkerSelected?.Invoke(_selectedWorkerId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }


}
