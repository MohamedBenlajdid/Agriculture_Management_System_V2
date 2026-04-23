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

    public class HarvestRepository : BaseRepository
    {
        public HarvestRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(HarvestDto dto)
        {
            var result = ExecuteScalar("sp_Harvest_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@PlantingId", dto.PlantingId),
                SqlParameterFactory.Create("@Quantity", dto.Quantity),
                SqlParameterFactory.Create("@Unit", dto.Unit),
                SqlParameterFactory.Create("@HarvestDate", dto.HarvestDate)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE (ROWVERSION SAFE)
        // =========================
        public int Update(HarvestDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Harvest_Update",
                SqlParameterFactory.Create("@HarvestId", dto.HarvestId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Quantity", dto.Quantity),
                SqlParameterFactory.Create("@Unit", dto.Unit),
                SqlParameterFactory.Create("@HarvestDate", dto.HarvestDate),
                SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
            ));
        }

        // =========================
        // GET BY ID
        // =========================
        public HarvestDto GetById(int harvestId, int tenantId)
        {
            using (var reader = ExecuteReader("sp_Harvest_GetById",
                SqlParameterFactory.Create("@HarvestId", harvestId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<HarvestDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL
        // =========================
        public List<HarvestDto> GetAll(int tenantId)
        {
            var list = new List<HarvestDto>();

            using (var reader = ExecuteReader("sp_Harvest_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<HarvestDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY PLANTING
        // =========================
        public List<HarvestDto> GetByPlanting(int tenantId, int plantingId)
        {
            var list = new List<HarvestDto>();

            using (var reader = ExecuteReader("sp_Harvest_GetByPlanting",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@PlantingId", plantingId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<HarvestDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY DATE RANGE
        // =========================
        public List<HarvestDto> GetByDateRange(int tenantId, DateTime from, DateTime to)
        {
            var list = new List<HarvestDto>();

            using (var reader = ExecuteReader("sp_Harvest_GetByDateRange",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@FromDate", from),
                SqlParameterFactory.Create("@ToDate", to)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<HarvestDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // DELETE (SOFT DELETE)
        // =========================
        public void Delete(int harvestId, int tenantId)
        {
            ExecuteNonQuery("sp_Harvest_Delete",
                SqlParameterFactory.Create("@HarvestId", harvestId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            );
        }
    }
}
