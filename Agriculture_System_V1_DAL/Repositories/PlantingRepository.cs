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

    public class PlantingRepository : BaseRepository
    {
        public PlantingRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(PlantingDto dto)
        {
            var result = ExecuteScalar("sp_Planting_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@ParcelId", dto.ParcelId),
                SqlParameterFactory.Create("@CropId", dto.CropId),
                SqlParameterFactory.Create("@StartDate", dto.StartDate),
                SqlParameterFactory.Create("@EndDate", dto.EndDate),
                SqlParameterFactory.Create("@StatusId", dto.StatusId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE (ROWVERSION SAFE)
        // =========================
        public int Update(PlantingDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Planting_Update",
                SqlParameterFactory.Create("@PlantingId", dto.PlantingId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@ParcelId", dto.ParcelId),
                SqlParameterFactory.Create("@CropId", dto.CropId),
                SqlParameterFactory.Create("@StartDate", dto.StartDate),
                SqlParameterFactory.Create("@EndDate", dto.EndDate),
                SqlParameterFactory.Create("@StatusId", dto.StatusId),
                SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
            ));
        }

        // =========================
        // GET BY ID (UI READY)
        // =========================
        public PlantingDto GetById(int plantingId, int tenantId)
        {
            using (var reader = ExecuteReader("sp_Planting_GetById",
                SqlParameterFactory.Create("@PlantingId", plantingId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<PlantingDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL
        // =========================
        public List<PlantingDto> GetAll(int tenantId)
        {
            var list = new List<PlantingDto>();

            using (var reader = ExecuteReader("sp_Planting_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PlantingDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY STATUS
        // =========================
        public List<PlantingDto> GetByStatus(int tenantId, int statusId)
        {
            var list = new List<PlantingDto>();

            using (var reader = ExecuteReader("sp_Planting_GetByStatus",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@StatusId", statusId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PlantingDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY PARCEL
        // =========================
        public List<PlantingDto> GetByParcel(int tenantId, int parcelId)
        {
            var list = new List<PlantingDto>();

            using (var reader = ExecuteReader("sp_Planting_GetByParcel",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ParcelId", parcelId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PlantingDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY CROP
        // =========================
        public List<PlantingDto> GetByCrop(int tenantId, int cropId)
        {
            var list = new List<PlantingDto>();

            using (var reader = ExecuteReader("sp_Planting_GetByCrop",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@CropId", cropId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PlantingDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // ACTIVE PLANTINGS
        // =========================
        public List<PlantingDto> GetActive(int tenantId)
        {
            var list = new List<PlantingDto>();

            using (var reader = ExecuteReader("sp_Planting_GetActive",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PlantingDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // OVERLAP CHECK (CRITICAL BUSINESS RULE)
        // =========================
        public bool HasOverlap(int tenantId, int parcelId, DateTime start, DateTime end, int? excludeId = null)
        {
            var result = ExecuteScalar("sp_Planting_CheckOverlap",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ParcelId", parcelId),
                SqlParameterFactory.Create("@StartDate", start),
                SqlParameterFactory.Create("@EndDate", end),
                SqlParameterFactory.Create("@ExcludePlantingId", excludeId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // DELETE (SOFT DELETE)
        // =========================
        public void Delete(int plantingId, int tenantId)
        {
            ExecuteNonQuery("sp_Planting_Delete",
                SqlParameterFactory.Create("@PlantingId", plantingId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            );
        }
    }
}
