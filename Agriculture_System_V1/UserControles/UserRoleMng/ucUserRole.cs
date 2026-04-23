using Agriculture_System_V1_BLL.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Agriculture_System_V1.UserControles.UserRoleMng
{
    public partial class ucUserRole : UserControl
    {
        private UserRoleModel _entity;

        public ucUserRole()
        {
            InitializeComponent();
            this.cbRoles1.LoadRolesAsync(); 
        }

        // =====================================================
        // USER LINK
        // =====================================================
        public int UserId { get; private set; }

        public void SetUserId(int userId)
        {
            UserId = userId;
            lblUserId.Text = userId > 0 ? userId.ToString() : "N/A";
        }

        // =====================================================
        // LOAD ENTITY (EDIT)
        // =====================================================
        public async Task LoadEntityAsync(UserRoleModel entity)
        {
            if (entity == null)
                return;

            _entity = entity;

            SetUserId(entity.UserId);

            // 🔹 Load roles before selecting
            await cbRoles1.LoadRolesAsync();

            cbRoles1.SelectById(entity.RoleId);
        }

        // =====================================================
        // BUILD ENTITY
        // =====================================================
        public UserRoleModel GetEntity()
        {
            if (_entity == null)
                _entity = new UserRoleModel();

            _entity.UserId = UserId;
            _entity.RoleId = cbRoles1.SelectedRoleId;

            return _entity;
        }

        // =====================================================
        // VALIDATION
        // =====================================================
        public bool ValidateData()
        {
            

            if (cbRoles1.SelectedRoleId <= 0)
            {
                MessageBox.Show("Role must be selected");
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

            SetUserId(0);

            cbRoles1.ResetSelection();
        }
    }
}
