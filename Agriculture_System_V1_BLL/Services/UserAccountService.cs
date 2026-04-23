using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Services
{
    using Agriculture_System_V1_BLL.DTOs;
    using Agriculture_System_V1_BLL.ServicesFactory;
    using Agriculture_System_V1_BLL.Utils;
    using Agriculture_System_V1_DAL.ConnectionString;
    using Agriculture_System_V1_DAL.Executor;
    using System.Transactions;

    public class UserAccountService
    {
        private readonly PersonService _personService;
        private readonly UserService _userService;
        private readonly UserRoleService _userRoleService;

        public UserAccountService()
        {
            _personService = ServiceFactory.CreatePersonService();
            _userService = ServiceFactory.CreateUserService();
            _userRoleService = ServiceFactory.CreateUserRoleService();
        }

        DbExecutor db = new DbExecutor(AppConfig.ConnectionString);

        public Result<bool> SaveUserAccount(
     PersonModel person,
     UserModel user,
     UserRoleModel userRole)
        {
            // =====================================
            // 1. PERSON (Insert / Update)
            // =====================================
            Result<int> personResult;

            if (person.PersonId > 0)
                personResult = _personService.Update(db, person);
            else
                personResult = _personService.Insert(db, person);

            if (!personResult.IsSuccess)
                return Result<bool>.Failure(personResult.Errors);

            int personId = personResult.Data;

            // =====================================
            // 2. USER (Insert / Update)
            // =====================================
            user.PersonId = personId;

            Result<int> userResult;

            if (user.UserId > 0)
                userResult = _userService.Update(db, user);
            else
                userResult = _userService.Insert(db, user);

            if (!userResult.IsSuccess)
                return Result<bool>.Failure(userResult.Errors);

            int userId = userResult.Data;

            // =====================================
            // 3. USER ROLE
            // =====================================
            userRole.UserId = userId;

            var roleResult = _userRoleService.Assign(db, userRole.UserId, userRole.RoleId);

            if (!roleResult.IsSuccess)
                return Result<bool>.Failure(roleResult.Errors);

            // =====================================
            // SUCCESS
            // =====================================
            return Result<bool>.Success(true);
        }
    }
}
