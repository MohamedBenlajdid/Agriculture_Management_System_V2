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

    public class UserOverridePermissionRepository : BaseRepository
    {
        public UserOverridePermissionRepository(DbExecutor db) : base(db) { }

        // =========================
        // SET (INSERT OR UPDATE 🔥)
        // =========================
        public void Set(int userId, int permissionId, bool isAllowed)
        {
            ExecuteNonQuery("sp_UserOverride_Set",
                SqlParameterFactory.Create("@UserId", userId),
                SqlParameterFactory.Create("@PermissionId", permissionId),
                SqlParameterFactory.Create("@IsAllowed", isAllowed)
            );
        }

        // =========================
        // REMOVE (DELETE OVERRIDE)
        // =========================
        public void Remove(int userId, int permissionId)
        {
            ExecuteNonQuery("sp_UserOverride_Remove",
                SqlParameterFactory.Create("@UserId", userId),
                SqlParameterFactory.Create("@PermissionId", permissionId)
            );
        }

        // =========================
        // GET BY USER
        // =========================
        public List<UserOverridePermissionDto> GetByUser(int userId)
        {
            var list = new List<UserOverridePermissionDto>();

            using (var reader = ExecuteReader("sp_UserOverride_GetByUser",
                SqlParameterFactory.Create("@UserId", userId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<UserOverridePermissionDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET MATRIX (ALL PERMISSIONS + OVERRIDE STATE 🔥)
        // =========================
        public List<UserOverrideMatrixDto> GetMatrix(int userId)
        {
            var list = new List<UserOverrideMatrixDto>();

            using (var reader = ExecuteReader("sp_UserOverride_GetMatrix",
                SqlParameterFactory.Create("@UserId", userId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<UserOverrideMatrixDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // CHECK OVERRIDE
        // =========================
        public bool UserOverride_Check(int userId, int permissionId)
        {
            var result = ExecuteScalar("sp_UserOverride_Check",
                SqlParameterFactory.Create("@UserId", userId),
                SqlParameterFactory.Create("@PermissionId", permissionId)
            );

            return Convert.ToInt32(result) == 1;
        }
    }
}
