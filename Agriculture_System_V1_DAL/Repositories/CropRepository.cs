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


    public class CropRepository : BaseRepository
    {
        public CropRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(CropDto dto)
        {
            var result = ExecuteScalar("sp_Crop_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@DefaultUnit", dto.DefaultUnit)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(CropDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Crop_Update",
                SqlParameterFactory.Create("@CropId", dto.CropId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@DefaultUnit", dto.DefaultUnit)
            ));
        }

        // =========================
        // GET BY ID
        // =========================
        public CropDto GetById(int cropId, int tenantId)
        {
            using (var reader = ExecuteReader("sp_Crop_GetById",
                SqlParameterFactory.Create("@CropId", cropId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<CropDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL
        // =========================
        public List<CropDto> GetAll(int tenantId)
        {
            var list = new List<CropDto>();

            using (var reader = ExecuteReader("sp_Crop_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<CropDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY NAME
        // =========================
        public CropDto GetByName(int tenantId, string name)
        {
            using (var reader = ExecuteReader("sp_Crop_GetByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<CropDto>(reader);
            }

            return null;
        }

        // =========================
        // SEARCH
        // =========================
        public List<CropDto> SearchByName(int tenantId, string name)
        {
            var list = new List<CropDto>();

            using (var reader = ExecuteReader("sp_Crop_SearchByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<CropDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // EXISTS
        // =========================
        public bool IsNameExists(int tenantId, string name, int? excludeId = null)
        {
            var result = ExecuteScalar("sp_Crop_IsNameExist",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name),
                SqlParameterFactory.Create("@ExcludeCropId", excludeId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // DELETE
        // =========================
        public void Delete(int cropId, int tenantId)
        {
            ExecuteNonQuery("sp_Crop_Delete",
                SqlParameterFactory.Create("@CropId", cropId),
                SqlParameterFactory.Create("@TenantId", tenantId)
            );
        }
    }
}
