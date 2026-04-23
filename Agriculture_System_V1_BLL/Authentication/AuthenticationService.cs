using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Authentication
{
    using Agriculture_System_V1_BLL.Utils;
    using Agriculture_System_V1_DAL.Repositories;
    using Agriculture_System_V1_BLL.CurrentUserSystem;
    using System.Linq;

    public class AuthenticationService
    {
        private readonly UserRepository _userRepo;
        private readonly UserRoleRepository _userRoleRepo;
        private readonly CurrentUser _currentUser;

        public AuthenticationService(
            UserRepository userRepo,
            UserRoleRepository userRoleRepo,
            CurrentUser currentUser)
        {
            _userRepo = userRepo;
            _userRoleRepo = userRoleRepo;
            _currentUser = currentUser;
        }

        // =========================
        // LOGIN
        // =========================
        public Result<bool> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                return Result<bool>.Failure("Username is required");

            if (string.IsNullOrWhiteSpace(password))
                return Result<bool>.Failure("Password is required");

            // 🔐 HASH PASSWORD
            var passwordHash = PasswordHasher.Hash(password);

            // 🔍 GET USER
            var user = _userRepo.Login(username, passwordHash);

            if (user == null)
                return Result<bool>.Failure("Invalid username or password");

            if (!user.IsActive)
                return Result<bool>.Failure("User is inactive");

            // 🔹 GET ROLES
            var roles = _userRoleRepo
                .GetRolesByUser(user.UserId)
                .Select(r => r.Name);

            // 🔥 GET EFFECTIVE PERMISSIONS
            var permissions = _userRepo
                .GetEffectivePermissions(user.UserId)
                .Select(p => p.Code);

            // 🔥 INITIALIZE CURRENT USER
            _currentUser.Initialize(
                user.UserId,
                user.Username,
                roles,
                permissions
            );

            return Result<bool>.Success(true);
        }

        // =========================
        // LOGOUT
        // =========================
        public void Logout()
        {
            _currentUser.Clear();
        }
    }
}
