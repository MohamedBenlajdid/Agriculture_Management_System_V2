using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.Repositories
{
    using Agriculture_System_V1_DAL.DTOs;
    using Agriculture_System_V1_DAL.Executor;
    using Agriculture_System_V1_DAL.Mapper;
    using Agriculture_System_V1_DAL.SqlParameters;
    using System.Collections.Generic;
    using BaseRepository;
    using Microsoft.Data.SqlClient;

    public class UserRepository : BaseRepository
    {
        public UserRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(UserDto dto)
        {
            var result = ExecuteScalar("sp_User_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),   // ✅ ADDED
                SqlParameterFactory.Create("@PersonId", dto.PersonId),
                SqlParameterFactory.Create("@Username", dto.Username),
                SqlParameterFactory.Create("@PasswordHash", dto.PasswordHash),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(UserDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_User_Update",
                SqlParameterFactory.Create("@UserId", dto.UserId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),   // ✅ ADDED
                SqlParameterFactory.Create("@Username", dto.Username),
                SqlParameterFactory.Create("@PasswordHash", dto.PasswordHash),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            ));
        }

        // =========================
        // GET ALL
        // =========================
        public List<UserDto> GetAll(int page = 1, int size = 10)
        {
            var list = new List<UserDto>();

            using (var reader = ExecuteReader("sp_User_GetAll",
                SqlParameterFactory.Create("@PageNumber", page),
                SqlParameterFactory.Create("@PageSize", size)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<UserDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY ID
        // =========================
        public UserDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_User_GetById",
                SqlParameterFactory.Create("@UserId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<UserDto>(reader);
            }

            return null;
        }

        // =========================
        // GET BY USERNAME
        // =========================
        public UserDto GetByUsername(string username)
        {
            using (var reader = ExecuteReader("sp_User_GetByUsername",
                SqlParameterFactory.Create("@Username", username)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<UserDto>(reader);
            }

            return null;
        }

        // =========================
        // EXISTS (USERNAME)
        // =========================
        public bool IsUsernameExists(DbExecutor db, string username, int? excludedUserId = null)
        {
            var result = db.ExecuteScalar(
                "sp_User_IsUsernameExists",
                SqlParameterFactory.Create("@Username", username),
                SqlParameterFactory.Create("@ExcludedUserId", excludedUserId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // LOGIN
        // =========================
        public UserDto Login(string username, string passwordHash)
        {
            using (var reader = ExecuteReader("sp_User_Login",
                SqlParameterFactory.Create("@Username", username),
                SqlParameterFactory.Create("@PasswordHash", passwordHash)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<UserDto>(reader);
            }

            return null;
        }

        // =========================
        // GET EFFECTIVE PERMISSIONS 🔥
        // =========================
        public List<PermissionDto> GetEffectivePermissions(int userId)
        {
            var list = new List<PermissionDto>();

            using (var reader = ExecuteReader("sp_User_GetEffectivePermissions",
                SqlParameterFactory.Create("@UserId", userId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PermissionDto>(reader));
                }
            }

            return list;
        }
    }

}
