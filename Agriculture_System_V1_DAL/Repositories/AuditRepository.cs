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
    using Microsoft.Data.SqlClient;

    public class AuditRepository : BaseRepository
    {
        public AuditRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(AuditDto dto)
        {
            var result = ExecuteScalar("sp_Audit_Insert",
                SqlParameterFactory.Create("@TableName", dto.TableName),
                SqlParameterFactory.Create("@RecordId", dto.RecordId),
                SqlParameterFactory.Create("@ActionType", dto.ActionType),
                SqlParameterFactory.Create("@ChangedByUserId", dto.ChangedByUserId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // GET ALL
        // =========================
        public List<AuditDto> GetAll(int page = 1, int size = 10)
        {
            var list = new List<AuditDto>();

            using (var reader = ExecuteReader("sp_Audit_GetAll",
                SqlParameterFactory.Create("@PageNumber", page),
                SqlParameterFactory.Create("@PageSize", size)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<AuditDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY RECORD
        // =========================
        public List<AuditDto> GetByRecord(string tableName, int recordId)
        {
            var list = new List<AuditDto>();

            using (var reader = ExecuteReader("sp_Audit_GetByRecord",
                SqlParameterFactory.Create("@TableName", tableName),
                SqlParameterFactory.Create("@RecordId", recordId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<AuditDto>(reader));
                }
            }

            return list;
        }
    }
}
