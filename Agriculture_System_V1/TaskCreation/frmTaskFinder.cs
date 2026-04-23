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

namespace Agriculture_System_V1.TaskCreation
{
    public partial class frmTaskFinder : Form
    {
        private TaskService _taskService;
        private CurrentUser _currentUser;

        private int _selectedTaskId = 0;

        // =====================================================
        // RESULT DELEGATION (IMPORTANT)
        // =====================================================
        public event Action<int> OnTaskSelected;

        // =====================================================
        // MODE (READ ONLY / NORMAL)
        // =====================================================
        private bool _forceSingleTaskMode = false;
        private int _forcedTaskId = 0;

        public frmTaskFinder()
        {
            InitializeComponent();
        }

        // =====================================================
        // INIT
        // =====================================================
        public void Init(TaskService taskService, CurrentUser currentUser)
        {
            _taskService = taskService;
            _currentUser = currentUser;

            ucTaskDetails1.Init(_taskService, _currentUser);

            ConfigureFilters();
        }

        // =====================================================
        // FORCE MODE (only show one task, no search)
        // =====================================================
        public void LoadSingleTask(int taskId)
        {
            _forceSingleTaskMode = true;
            _forcedTaskId = taskId;

            groupBox1.Enabled = false; // 🔥 disable search panel

            LoadTask(taskId);
        }

        // =====================================================
        // SEARCH CONFIG
        // =====================================================
        private void ConfigureFilters()
        {
            cbFilterBy.Items.Clear();
            cbFilterBy.Items.Add("Task ID");
            cbFilterBy.SelectedIndex = 0;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_forceSingleTaskMode)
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
                    MessageBox.Show("Invalid Task ID");
                    return;
                }

                LoadTask(id);
            }
           
        }

        // =====================================================
        // LOAD BY ID
        // =====================================================
        private void LoadTask(int taskId)
        {
            var result = _taskService.GetById(taskId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Task not found");
                return;
            }

            BindTask(result.Data);
        }

        // =====================================================
        // BIND TO DETAILS CONTROL
        // =====================================================
        private void BindTask(TaskModel task)
        {
            _selectedTaskId = task.TaskId;

            ucTaskDetails1.LoadTask(task.TaskId);

            OnTaskSelected?.Invoke(_selectedTaskId);
        }

        // =====================================================
        // SELECT BUTTON
        // =====================================================
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedTaskId <= 0)
            {
                MessageBox.Show("No task selected");
                return;
            }

            OnTaskSelected?.Invoke(_selectedTaskId);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
