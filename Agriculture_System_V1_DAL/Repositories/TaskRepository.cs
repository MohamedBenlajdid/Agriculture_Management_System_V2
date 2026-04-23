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

    public class TaskRepository : BaseRepository
    {
        public TaskRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(TaskDto dto)
        {
            var result = ExecuteScalar("sp_Task_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@ParcelId", dto.ParcelId),
                SqlParameterFactory.Create("@PlantingId", dto.PlantingId),
                SqlParameterFactory.Create("@TaskTypeId", dto.TaskTypeId),
                SqlParameterFactory.Create("@ScheduledDate", dto.ScheduledDate),
                SqlParameterFactory.Create("@StatusId", dto.StatusId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE (returns rows affected)
        // =========================
        public int Update(TaskDto dto)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_Task_Update",
                    SqlParameterFactory.Create("@TaskId", dto.TaskId),
                    SqlParameterFactory.Create("@TenantId", dto.TenantId),
                    SqlParameterFactory.Create("@ParcelId", dto.ParcelId),
                    SqlParameterFactory.Create("@PlantingId", dto.PlantingId),
                    SqlParameterFactory.Create("@TaskTypeId", dto.TaskTypeId),
                    SqlParameterFactory.Create("@ScheduledDate", dto.ScheduledDate),
                    SqlParameterFactory.Create("@StatusId", dto.StatusId),
                    SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
                )
            );
        }

        // =========================
        // GET BY ID
        // =========================
        public TaskDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Task_GetById",
                SqlParameterFactory.Create("@TaskId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<TaskDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL (Tenant scoped)
        // =========================
        public List<TaskDto> GetAll(int tenantId)
        {
            var list = new List<TaskDto>();

            using (var reader = ExecuteReader("sp_Task_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<TaskDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY PARCEL
        // =========================
        public List<TaskDto> GetByParcel(int parcelId)
        {
            var list = new List<TaskDto>();

            using (var reader = ExecuteReader("sp_Task_GetByParcel",
                SqlParameterFactory.Create("@ParcelId", parcelId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<TaskDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY PLANTING
        // =========================
        public List<TaskDto> GetByPlanting(int plantingId)
        {
            var list = new List<TaskDto>();

            using (var reader = ExecuteReader("sp_Task_GetByPlanting",
                SqlParameterFactory.Create("@PlantingId", plantingId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<TaskDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // DELETE (hard delete)
        // =========================
        public int Delete(int taskId)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_Task_Delete",
                    SqlParameterFactory.Create("@TaskId", taskId)
                )
            );
        }
    }
}
