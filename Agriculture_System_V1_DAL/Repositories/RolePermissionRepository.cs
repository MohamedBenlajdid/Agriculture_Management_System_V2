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



    public class RolePermissionRepository : BaseRepository
    {
        public RolePermissionRepository(DbExecutor db) : base(db) { }

        // =========================
        // ASSIGN (SINGLE)
        // =========================
        public void Assign(int roleId, int permissionId)
        {
            ExecuteNonQuery("sp_RolePermission_Assign",
                SqlParameterFactory.Create("@RoleId", roleId),
                SqlParameterFactory.Create("@PermissionId", permissionId)
            );
        }

        // =========================
        // BULK ASSIGN (REPLACE ALL 🔥)
        // =========================
        public void BulkAssign(int roleId, List<int> permissionIds)
        {
            // Step 1: remove all existing
            ExecuteNonQuery("sp_RolePermission_RemoveAllByRole",
                SqlParameterFactory.Create("@RoleId", roleId)
            );

            // Step 2: insert new
            foreach (var permissionId in permissionIds)
            {
                Assign(roleId, permissionId);
            }
        }

        // =========================
        // GET PERMISSIONS BY ROLE
        // =========================
        public List<PermissionDto> GetByRole(int roleId)
        {
            var list = new List<PermissionDto>();

            using (var reader = ExecuteReader("sp_RolePermission_GetByRole",
                SqlParameterFactory.Create("@RoleId", roleId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PermissionDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET MATRIX (ALL PERMISSIONS + FLAG 🔥)
        // =========================
        public List<RolePermissionMatrixDto> GetMatrix(int roleId)
        {
            var list = new List<RolePermissionMatrixDto>();

            using (var reader = ExecuteReader("sp_RolePermission_GetMatrix",
                SqlParameterFactory.Create("@RoleId", roleId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<RolePermissionMatrixDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // CHECK IF ASSIGNED
        // =========================
        public bool IsAssigned(int roleId, int permissionId)
        {
            var result = ExecuteScalar("sp_RolePermission_IsAssigned",
                SqlParameterFactory.Create("@RoleId", roleId),
                SqlParameterFactory.Create("@PermissionId", permissionId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // REMOVE
        // =========================
        public void Remove(int roleId, int permissionId)
        {
            ExecuteNonQuery("sp_RolePermission_Remove",
                SqlParameterFactory.Create("@RoleId", roleId),
                SqlParameterFactory.Create("@PermissionId", permissionId)
            );
        }
    }

}
