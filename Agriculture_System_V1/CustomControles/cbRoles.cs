using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Services;
using Agriculture_System_V1_BLL.ServicesFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Agriculture_System_V1.CustomControles
{
    internal class cbRoles : ComboBox
    {
        private readonly RoleService _roleService;

        // 🔹 Store loaded data
        private List<RoleModel> _roles = new();

        public cbRoles()
        {
            // 🔥 Get service from factory
            _roleService = ServiceFactory.CreateRoleService();

            // UI behavior
            this.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // =====================================================
        // LOAD DATA
        // =====================================================
        public async Task LoadRolesAsync(bool includePlaceholder = true)
        {
            var result = _roleService.GetAllActive();

            if (result == null)
                return;

            _roles = result.Data.ToList();

            if (includePlaceholder)
            {
                _roles.Insert(0, new RoleModel
                {
                    RoleId = -1,
                    Name = "-- Select Role --"
                });
            }

            BindData();
        }

        // =====================================================
        // BINDING
        // =====================================================
        private void BindData()
        {
            this.DataSource = null;
            this.DataSource = _roles;

            this.DisplayMember = nameof(RoleModel.Name);
            this.ValueMember = nameof(RoleModel.RoleId);
        }

        // =====================================================
        // SELECTED VALUE (RoleId)
        // =====================================================
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedRoleId
        {
            get
            {
                if (SelectedValue == null)
                    return -1;

                return (int)SelectedValue;
            }
            set
            {
                SelectedValue = value;
            }
        }

        // =====================================================
        // SELECTED ITEM (FULL OBJECT)
        // =====================================================
        public RoleModel? SelectedRole
        {
            get => SelectedItem as RoleModel;
        }

        // =====================================================
        // SELECT BY ID
        // =====================================================
        public void SelectById(int roleId)
        {
            SelectedValue = roleId;
        }

        // =====================================================
        // RESET
        // =====================================================
        public void ResetSelection()
        {
            if (_roles.Any())
                SelectedIndex = 0;
        }
    }
}
