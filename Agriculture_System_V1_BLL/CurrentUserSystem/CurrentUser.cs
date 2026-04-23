using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.CurrentUserSystem
{
    using Agriculture_System_V1_BLL.DTOs;
    using Agriculture_System_V1_BLL.Services;
    using System.Collections.Generic;

    public class CurrentUser
    {
        // =========================
        // BASIC INFO
        // =========================
        public int UserId { get; private set; }

        public string Username { get; private set; }

        public int PersonId { get; private set; }
        public int TenantId { get; private set; }

        public bool IsAuthenticated { get; private set; }

        // =========================
        // ROLES
        // =========================
        private readonly HashSet<string> _roles = new HashSet<string>();

        public IReadOnlyCollection<string> Roles => _roles;

        // =========================
        // PERMISSIONS (🔥 FAST ACCESS)
        // =========================
        private readonly HashSet<string> _permissions = new HashSet<string>();

        public IReadOnlyCollection<string> Permissions => _permissions;

        // =========================
        // INIT (LOGIN)
        // =========================
        public void Initialize(
            int userId,
            string username,
            IEnumerable<string> roles,
            IEnumerable<string> permissions)
        {
            UserId = userId;
            Username = username;
            IsAuthenticated = true;

            UserService userSerivce = 
                ServicesFactory.ServiceFactory.CreateUserService();

            UserModel LoggedUser = userSerivce.GetById(this.UserId).Data;

            this.PersonId = LoggedUser.PersonId;
            this.TenantId = LoggedUser.TenantId;

            _roles.Clear();
            _permissions.Clear();

            if (roles != null)
            {
                foreach (var role in roles)
                    _roles.Add(role);
            }

            if (permissions != null)
            {
                foreach (var permission in permissions)
                    _permissions.Add(permission);
            }
        }

        // =========================
        // CHECK PERMISSION 🔥
        // =========================
        public bool HasPermission(string code)
        {
            return true;
            return _permissions.Contains(code);
        }

        // =========================
        // CHECK ROLE
        // =========================
        public bool HasRole(string role)
        {
            return _roles.Contains(role);
        }

        // =========================
        // CLEAR (LOGOUT)
        // =========================
        public void Clear()
        {
            UserId = 0;
            Username = null;
            IsAuthenticated = false;

            _roles.Clear();
            _permissions.Clear();
        }
    }
}
