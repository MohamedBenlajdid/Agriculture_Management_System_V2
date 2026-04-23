using Agriculture_System_V1.PlantingCreation;
using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.HarvestCreation
{
    public partial class frmHarvest : Form
    {
        private HarvestService _harvestService;
        private CurrentUser _currentUser;
        private PlantingService _plantingService;

        private int _currentHarvestId = 0;
        private bool _isEditMode = false;

        public frmHarvest()
        {
            InitializeComponent();
        }

        // =====================================
        // INIT (Dependency Injection)
        // =====================================
        public void Init(HarvestService harvestService,
            PlantingService plantingService
            ,CurrentUser currentUser)
        {
            _harvestService = harvestService;
            _currentUser = currentUser;
            _plantingService = plantingService;

            ucHarvest1.OnHarvestIdChanged += OnHarvestIdChanged;
            ucHarvest1.OnSelectPlantingRequested += OnSelectPlantingRequested;
        }

        // =====================================
        // 🔹 DELEGATION FROM ucHarvest
        // =====================================
        private void OnHarvestIdChanged(int harvestId)
        {
            _currentHarvestId = harvestId;
        }

        // =====================================
        // 🔹 HANDLE PLANTING SELECTION
        // =====================================
        private void OnSelectPlantingRequested()
        {
            var frm = new frmPlantingFinder(); // 🔥 you already have similar pattern

            frm.Init(_plantingService, _currentUser);

            int selectedPlantingId = 0;
            string cropName = null;

            frm.OnPlantingSelected += (id) =>
            {
                selectedPlantingId = id;
            };

            frm.ShowDialog();

            if (selectedPlantingId > 0)
            {
                ucHarvest1.SetPlantingId(selectedPlantingId, cropName);
            }
        }

        // =====================================
        // LOAD FOR EDIT
        // =====================================
        public void LoadHarvest(int harvestId)
        {
            var result = _harvestService.GetById(harvestId
                ,_currentUser.TenantId);

            if (!result.IsSuccess)
            {
                MessageBox.Show("Harvest not found");
                return;
            }

            _isEditMode = true;

            ucHarvest1.LoadEntity(result.Data, true);
        }

        // =====================================
        // SAVE (INSERT / UPDATE)
        // =====================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ucHarvest1.ValidateData())
                return;

            var model = ucHarvest1.GetEntity();

            // 🔥 IMPORTANT: enforce Tenant
            model.TenantId = _currentUser.TenantId;

            if (_isEditMode)
            {
                // =========================
                // UPDATE
                // =========================
                var result = _harvestService.Update(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                MessageBox.Show("Harvest updated successfully");
            }
            else
            {
                // =========================
                // INSERT
                // =========================
                var result = _harvestService.Insert(model);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(string.Join("\n", result.Errors));
                    return;
                }

                int newHarvestId = result.Data;

                // 🔥 IMPORTANT: send ID back to UserControl
                ucHarvest1.SetHarvestId(newHarvestId);

                _isEditMode = true;

                MessageBox.Show("Harvest created successfully");
            }
        }

        // =====================================
        // NEW / CLEAR
        // =====================================
        private void btnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentHarvestId = 0;

            ucHarvest1.Clear();
        }
    }


}
