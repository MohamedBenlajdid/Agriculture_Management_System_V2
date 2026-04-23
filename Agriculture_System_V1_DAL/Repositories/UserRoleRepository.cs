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

    public class UserRoleRepository : BaseRepository
    {
        public UserRoleRepository(DbExecutor db) : base(db) { }

        // =========================
        // ASSIGN SINGLE ROLE TO USER
        // =========================
        public void Assign(int userId, int roleId)
        {
            ExecuteNonQuery("sp_UserRole_Assign",
                SqlParameterFactory.Create("@UserId", userId),
                SqlParameterFactory.Create("@RoleId", roleId)
            );
        }

        // =========================
        // BULK ASSIGN (REPLACE ALL 🔥)
        // =========================
        public void BulkAssign(int userId, List<int> roleIds)
        {
            // Step 1: remove all existing roles
            ExecuteNonQuery("sp_UserRole_RemoveAllByUser",
                SqlParameterFactory.Create("@UserId", userId)
            );

            // Step 2: assign new roles
            foreach (var roleId in roleIds)
            {
                Assign(userId, roleId);
            }
        }

        // =========================
        // GET ROLES BY USER
        // =========================
        public List<RoleDto> GetRolesByUser(int userId)
        {
            var list = new List<RoleDto>();

            using (var reader = ExecuteReader("sp_UserRole_GetRolesByUser",
                SqlParameterFactory.Create("@UserId", userId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<RoleDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET USERS BY ROLE
        // =========================
        public List<UserDto> GetUsersByRole(int roleId)
        {
            var list = new List<UserDto>();

            using (var reader = ExecuteReader("sp_UserRole_GetUsersByRole",
                SqlParameterFactory.Create("@RoleId", roleId)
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
        // GET MATRIX (ALL ROLES + FLAG 🔥)
        // =========================
        public List<UserRoleMatrixDto> GetMatrix(int userId)
        {
            var list = new List<UserRoleMatrixDto>();

            using (var reader = ExecuteReader("sp_UserRole_GetMatrix",
                SqlParameterFactory.Create("@UserId", userId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<UserRoleMatrixDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // CHECK IF USER HAS ROLE
        // =========================
        public bool HasRole(DbExecutor db, int userId, int roleId)
        {
            var result = db.ExecuteScalar(
                "sp_UserRole_HasRole",
                SqlParameterFactory.Create("@UserId", userId),
                SqlParameterFactory.Create("@RoleId", roleId)
            );

            return result != null && Convert.ToInt32(result) == 1;
        }

        // =========================
        // REMOVE ROLE FROM USER
        // =========================
        public void Remove(int userId, int roleId)
        {
            ExecuteNonQuery("sp_UserRole_Remove",
                SqlParameterFactory.Create("@UserId", userId),
                SqlParameterFactory.Create("@RoleId", roleId)
            );
        }
    }
}
