using Agriculture_System_V1.ParcelCreation;
using Agriculture_System_V1.PlantingCreation;
using Agriculture_System_V1_BLL;
using Agriculture_System_V1_BLL.CurrentUserSystem;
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
    public partial class frmTask : Form
    {
        private TaskService _taskService;
        private CurrentUser _currentUser;
        private ParcelService _parcelService;
        private PlantingService _plantingService;

        private int _currentTaskId = 0;
        private bool _isEditMode = false;

        public frmTask()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(TaskService taskService,ParcelService parcelService,
            PlantingService plantingService, CurrentUser currentUser)
        {
            _taskService = taskService;
            _currentUser = currentUser;
            _parcelService = parcelService;
            _plantingService = plantingService;

            ucTask1.OnTaskIdChanged += OnTaskIdChanged;

            // 🔥 Link delegation
            ucTask1.OnSelectParcelClicked += OnSelectParcelClicked;
            ucTask1.OnSelectPlantingClicked += OnSelectPlantingClicked;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucTask
        // =====================================
        private void OnTaskIdChanged(int taskId)
        {
            _currentTaskId = taskId;
        }

        // =====================================
        // 🔹 PARCEL SELECTION
        // =====================================
        private void OnSelectParcelClicked()
        {
            var frm = new frmParcelFinder();
            frm.Init(_parcelService,_currentUser);

            frm.OnParcelSelected += (parcelId) =>
            {
                ucTask1.SetParcel(parcelId);
            };

            frm.ShowDialog();
        }

        // =====================================
        // 🔹 PLANTING SELECTION
        // =====================================
        private void OnSelectPlantingClicked()
        {
            var frm = new frmPlantingFinder();
            frm.Init(_plantingService, _currentUser);

            frm.OnPlantingSelected += (plantingId) =>
            {
                ucTask1.SetPlanting(plantingId);
            };

            frm.ShowDialog();
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadTask(int taskId)
        {
            var result = _taskService.GetById(taskId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Task not found");
                return;
            }

            _isEditMode = true;

            ucTask1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucTask1.ValidateData())
                return;

            var model = ucTask1.GetEntity();

            // 🔥 Tenant context
            model.TenantId = _currentUser.TenantId;

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _taskService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Task updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _taskService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newTaskId = result.Data;

                // 🔥 IMPORTANT: sync ID back to UC
                ucTask1.SetTaskId(newTaskId);

                _isEditMode = true;

                MessageBox.Show("Task created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentTaskId = 0;

            ucTask1.Clear();
        }
    }



}
