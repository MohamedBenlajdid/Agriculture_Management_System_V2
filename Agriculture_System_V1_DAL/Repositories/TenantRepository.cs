using Agriculture_System_V1_DAL.DTOs;
using Agriculture_System_V1_DAL.Executor;
using Agriculture_System_V1_DAL.Mapper;
using Agriculture_System_V1_DAL.SqlParameters;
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

    public class TenantRepository : BaseRepository
    {
        public TenantRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(TenantDto dto)
        {
            var result = ExecuteScalar("sp_Tenant_Insert",
                SqlParameterFactory.Create("@Name", dto.Name)            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(TenantDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Tenant_Update",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name)            ));
        }

        // =========================
        // GET ALL
        // =========================
        public List<TenantDto> GetAll()
        {
            var list = new List<TenantDto>();

            using (var reader = ExecuteReader("sp_Tenant_GetAll"))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<TenantDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY ID
        // =========================
        public TenantDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Tenant_GetById",
                SqlParameterFactory.Create("@TenantId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<TenantDto>(reader);
            }

            return null;
        }

        // =========================
        // GET BY NAME
        // =========================
        public TenantDto GetByName(string name)
        {
            using (var reader = ExecuteReader("sp_Tenant_GetByName",
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<TenantDto>(reader);
            }

            return null;
        }

        public bool IsNameExists(DbExecutor db, string name, int? excludedTenantId = null)
        {
            var result = db.ExecuteScalar("sp_Tenant_IsNameExist",
                SqlParameterFactory.Create("@Name", name),
                SqlParameterFactory.Create("@ExcludeTenantId", excludedTenantId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // DELETE (SOFT DELETE RECOMMENDED)
        // =========================
        public void Delete(int id)
        {
            ExecuteNonQuery("sp_Tenant_Delete",
                SqlParameterFactory.Create("@TenantId", id)
            );
        }

        // =========================
        // TOGGLE ACTIVE
        // =========================
        public bool ToggleStatus(int id)
        {
            var result = ExecuteScalar("sp_Tenant_ToggleStatus",
                SqlParameterFactory.Create("@TenantId", id)
            );

            return Convert.ToBoolean(result);
        }
    }
}
