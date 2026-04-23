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

    public class AttendanceRepository : BaseRepository
    {
        public AttendanceRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(AttendanceDto dto)
        {
            var result = ExecuteScalar("sp_Attendance_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@WorkerId", dto.WorkerId),
                SqlParameterFactory.Create("@WorkDate", dto.WorkDate),
                SqlParameterFactory.Create("@HoursWorked", dto.HoursWorked)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE (rows affected)
        // =========================
        public int Update(AttendanceDto dto)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_Attendance_Update",
                    SqlParameterFactory.Create("@AttendanceId", dto.AttendanceId),
                    SqlParameterFactory.Create("@TenantId", dto.TenantId),
                    SqlParameterFactory.Create("@WorkerId", dto.WorkerId),
                    SqlParameterFactory.Create("@WorkDate", dto.WorkDate),
                    SqlParameterFactory.Create("@HoursWorked", dto.HoursWorked),
                    SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
                )
            );
        }

        // =========================
        // DELETE (soft delete)
        // =========================
        public int Delete(int attendanceId)
        {
            var result = ExecuteScalar("sp_Attendance_Delete",
                SqlParameterFactory.Create("@AttendanceId", attendanceId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // GET BY ID
        // =========================
        public AttendanceDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Attendance_GetById",
                SqlParameterFactory.Create("@AttendanceId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<AttendanceDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL (Tenant)
        // =========================
        public List<AttendanceDto> GetAll(int tenantId)
        {
            var list = new List<AttendanceDto>();

            using (var reader = ExecuteReader("sp_Attendance_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<AttendanceDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY WORKER
        // =========================
        public List<AttendanceDto> GetByWorker(int workerId)
        {
            var list = new List<AttendanceDto>();

            using (var reader = ExecuteReader("sp_Attendance_GetByWorker",
                SqlParameterFactory.Create("@WorkerId", workerId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<AttendanceDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY DATE RANGE
        // =========================
        public List<AttendanceDto> GetByDateRange(int tenantId, DateTime startDate, DateTime endDate)
        {
            var list = new List<AttendanceDto>();

            using (var reader = ExecuteReader("sp_Attendance_GetByDateRange",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@StartDate", startDate),
                SqlParameterFactory.Create("@EndDate", endDate)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<AttendanceDto>(reader));
                }
            }

            return list;
        }

    }

}
