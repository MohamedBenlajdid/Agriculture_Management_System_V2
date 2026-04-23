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
    public class FarmRepository : BaseRepository
    {
        public FarmRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(FarmDto dto)
        {
            var result = ExecuteScalar("sp_Farm_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE (ROWVERSION SAFE)
        // =========================
        public int Update(FarmDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Farm_Update",
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
            ));
        }

        // =========================
        // GET BY ID (WITH TENANT NAME)
        // =========================
        public FarmDto GetById(int farmId, int tenantId)
        {
            using (var reader = ExecuteReader("sp_Farm_GetById",
                SqlParameterFactory.Create("@FarmId", farmId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<FarmDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL (WITH TENANT NAME)
        // =========================
        public List<FarmDto> GetAll(int tenantId)
        {
            var list = new List<FarmDto>();

            using (var reader = ExecuteReader("sp_Farm_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<FarmDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY NAME
        // =========================
        public FarmDto GetByName(int tenantId, string name)
        {
            using (var reader = ExecuteReader("sp_Farm_GetByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<FarmDto>(reader);
            }

            return null;
        }

        // =========================
        // SEARCH BY NAME (LIKE)
        // =========================
        public List<FarmDto> SearchByName(int tenantId, string name)
        {
            var list = new List<FarmDto>();

            using (var reader = ExecuteReader("sp_Farm_SearchByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<FarmDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // IS NAME EXISTS
        // =========================
        public bool IsNameExists(int tenantId, string name, int? excludedFarmId = null)
        {
            var result = ExecuteScalar("sp_Farm_IsNameExist",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name),
                SqlParameterFactory.Create("@ExcludeFarmId", excludedFarmId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // DELETE (SOFT DELETE)
        // =========================
        public void Delete(int farmId, int tenantId)
        {
            ExecuteNonQuery("sp_Farm_Delete",
                SqlParameterFactory.Create("@FarmId", farmId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            );
        }
    }
}
