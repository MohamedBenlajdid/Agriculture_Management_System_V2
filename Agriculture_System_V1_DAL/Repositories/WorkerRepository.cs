using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.Repositories
{
    using Agriculture_System_V1_DAL.DTOs;
    using Agriculture_System_V1_DAL.Executor;
    using Agriculture_System_V1_DAL.Mapper;
    using Agriculture_System_V1_DAL.SqlParameters;
    using System;
    using System.Collections.Generic;
    using BaseRepository;

    public class WorkerRepository : BaseRepository
    {
        public WorkerRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(WorkerDto dto)
        {
            var result = ExecuteScalar("sp_Worker_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@FullName", dto.FullName)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public WorkerDto Update(WorkerDto dto)
        {
            using (var reader = ExecuteReader("sp_Worker_Update",
                SqlParameterFactory.Create("@WorkerId", dto.WorkerId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@FullName", dto.FullName),
                SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<WorkerDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL
        // =========================
        public List<WorkerDto> GetAll(int tenantId, int farmId)
        {
            var list = new List<WorkerDto>();

            using (var reader = ExecuteReader("sp_Worker_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@FarmId", farmId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<WorkerDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY ID
        // =========================
        public WorkerDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Worker_GetById",
                SqlParameterFactory.Create("@WorkerId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<WorkerDto>(reader);
            }

            return null;
        }


        public WorkerDto GetByFullName(string FullName)
        {
            using (var reader = ExecuteReader("sp_Worker_GetByFullName",
                SqlParameterFactory.Create("@WorkerId", FullName)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<WorkerDto>(reader);
            }

            return null;
        }

        // =========================
        // SEARCH
        // =========================
        public List<WorkerDto> Search(int tenantId, int farmId, string keyword)
        {
            var list = new List<WorkerDto>();

            using (var reader = ExecuteReader("sp_Worker_Search",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@FarmId", farmId),
                SqlParameterFactory.Create("@Keyword", keyword)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<WorkerDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // DELETE (SOFT DELETE)
        // =========================
        public void Delete(int id)
        {
            ExecuteNonQuery("sp_Worker_Delete",
                SqlParameterFactory.Create("@WorkerId", id)
            );
        }

        // =========================
        // GET BY FARM (for dropdowns)
        // =========================
        public List<WorkerDto> GetByFarm(int farmId)
        {
            var list = new List<WorkerDto>();

            using (var reader = ExecuteReader("sp_Worker_GetByFarm",
                SqlParameterFactory.Create("@FarmId", farmId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(new WorkerDto
                    {
                        WorkerId = Convert.ToInt32(reader["WorkerId"]),
                        FullName = reader["FullName"].ToString()
                    });
                }
            }

            return list;
        }

        public bool IsFullNameExists(int tenantId, int farmId, string fullName, int? excludeWorkerId = null)
        {
            var result = ExecuteScalar("sp_Worker_IsFullNameExist",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@FarmId", farmId),
                SqlParameterFactory.Create("@FullName", fullName),
                SqlParameterFactory.Create("@ExcludeWorkerId", excludeWorkerId)
            );

            return Convert.ToInt32(result) > 0;
        }



    }


}
