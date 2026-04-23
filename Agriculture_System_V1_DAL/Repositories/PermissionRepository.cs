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

    public class PermissionRepository : BaseRepository
    {
        public PermissionRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(PermissionDto dto)
        {
            var result = ExecuteScalar("sp_Permission_Insert",
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Code", dto.Code),
                SqlParameterFactory.Create("@Category", dto.Category)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(PermissionDto dto)
        {
            return ExecuteNonQuery("sp_Permission_Update",
                SqlParameterFactory.Create("@PermissionId", dto.PermissionId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Code", dto.Code),
                SqlParameterFactory.Create("@Category", dto.Category)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public List<PermissionDto> GetAll(int page = 1, int size = 10)
        {
            var list = new List<PermissionDto>();

            using (var reader = ExecuteReader("sp_Permission_GetAll",
                SqlParameterFactory.Create("@PageNumber", page),
                SqlParameterFactory.Create("@PageSize", size)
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
        // GET BY ID
        // =========================
        public PermissionDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Permission_GetById",
                SqlParameterFactory.Create("@PermissionId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<PermissionDto>(reader);
            }

            return null;
        }

        // =========================
        // GET BY CODE
        // =========================
        public PermissionDto GetByCode(string code)
        {
            using (var reader = ExecuteReader("sp_Permission_GetByCode",
                SqlParameterFactory.Create("@Code", code)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<PermissionDto>(reader);
            }

            return null;
        }

        public bool IsCodeExists(string code, int? excludedPermissionId = null)
        {
            var result = ExecuteScalar("sp_Permission_IsCodeExists",
                SqlParameterFactory.Create("@Code", code),
                SqlParameterFactory.Create("@ExcludedPermissionId", excludedPermissionId)
            );

            return Convert.ToInt32(result) == 1;
        }
        // =========================
        // GET BY CATEGORY
        // =========================
        public List<PermissionDto> GetByCategory(string category)
        {
            var list = new List<PermissionDto>();

            using (var reader = ExecuteReader("sp_Permission_GetByCategory",
                SqlParameterFactory.Create("@Category", category)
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
        // DELETE
        // =========================
        public void Delete(int id)
        {
            ExecuteNonQuery("sp_Permission_Delete",
                SqlParameterFactory.Create("@PermissionId", id)
            );
        }
    }
}
