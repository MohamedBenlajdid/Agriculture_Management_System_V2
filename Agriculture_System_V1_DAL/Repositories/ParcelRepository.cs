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


    public class ParcelRepository : BaseRepository
    {
        public ParcelRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(ParcelDto dto)
        {
            var result = ExecuteScalar("sp_Parcel_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Area", dto.Area)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE (ROWVERSION SAFE)
        // =========================
        public int Update(ParcelDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Parcel_Update",
                SqlParameterFactory.Create("@ParcelId", dto.ParcelId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Area", dto.Area),
                SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
            ));
        }

        // =========================
        // GET BY ID (JOIN FARM + TENANT)
        // =========================
        public ParcelDto GetById(int parcelId, int tenantId)
        {
            using (var reader = ExecuteReader("sp_Parcel_GetById",
                SqlParameterFactory.Create("@ParcelId", parcelId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<ParcelDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL (TENANT SCOPED)
        // =========================
        public List<ParcelDto> GetAll(int tenantId)
        {
            var list = new List<ParcelDto>();

            using (var reader = ExecuteReader("sp_Parcel_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<ParcelDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY NAME
        // =========================
        public ParcelDto GetByName(int tenantId, string name)
        {
            using (var reader = ExecuteReader("sp_Parcel_GetByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<ParcelDto>(reader);
            }

            return null;
        }

        // =========================
        // SEARCH BY NAME
        // =========================
        public List<ParcelDto> SearchByName(int tenantId, string name)
        {
            var list = new List<ParcelDto>();

            using (var reader = ExecuteReader("sp_Parcel_SearchByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<ParcelDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // CHECK NAME EXISTS
        // =========================
        public bool IsNameExists(int tenantId, int farmId, string name, int? excludeParcelId = null)
        {
            var result = ExecuteScalar("sp_Parcel_IsNameExist",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@FarmId", farmId),
                SqlParameterFactory.Create("@Name", name),
                SqlParameterFactory.Create("@ExcludeParcelId", excludeParcelId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // DELETE (SOFT DELETE)
        // =========================
        public void Delete(int parcelId, int tenantId)
        {
            ExecuteNonQuery("sp_Parcel_Delete",
                SqlParameterFactory.Create("@ParcelId", parcelId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            );
        }
    }
}
