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

    public class TaskAssignmentRepository : BaseRepository
    {
        public TaskAssignmentRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(int taskId, int workerId)
        {
            var result = ExecuteScalar("sp_TaskAssignment_Insert",
                SqlParameterFactory.Create("@TaskId", taskId),
                SqlParameterFactory.Create("@WorkerId", workerId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // DELETE
        // =========================
        public int Delete(int taskId, int workerId)
        {
            var result = ExecuteScalar("sp_TaskAssignment_Delete",
                SqlParameterFactory.Create("@TaskId", taskId),
                SqlParameterFactory.Create("@WorkerId", workerId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // GET WORKERS BY TASK
        // =========================
        public List<TaskAssignmentDto> GetWorkersByTask(int taskId)
        {
            var list = new List<TaskAssignmentDto>();

            using (var reader = ExecuteReader("sp_TaskAssignment_GetWorkersByTask",
                SqlParameterFactory.Create("@TaskId", taskId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<TaskAssignmentDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET TASKS BY WORKER
        // =========================
        public List<TaskAssignmentDto> GetTasksByWorker(int workerId)
        {
            var list = new List<TaskAssignmentDto>();

            using (var reader = ExecuteReader("sp_TaskAssignment_GetTasksByWorker",
                SqlParameterFactory.Create("@WorkerId", workerId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<TaskAssignmentDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET ALL (FULL DASHBOARD VIEW)
        // =========================
        public List<TaskAssignmentDto> GetAll()
        {
            var list = new List<TaskAssignmentDto>();

            using (var reader = ExecuteReader("sp_TaskAssignment_GetAll"))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<TaskAssignmentDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // COUNT WORKERS PER TASK
        // =========================
        public int CountByTask(int taskId)
        {
            var result = ExecuteScalar("sp_TaskAssignment_CountByTask",
                SqlParameterFactory.Create("@TaskId", taskId)
            );

            return Convert.ToInt32(result);
        }
    }
}
