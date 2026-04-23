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

    public class CustomerRepository : BaseRepository
    {
        public CustomerRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(CustomerDto dto)
        {
            var result = ExecuteScalar("sp_Customer_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(CustomerDto dto)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_Customer_Update",
                    SqlParameterFactory.Create("@CustomerId", dto.CustomerId),
                    SqlParameterFactory.Create("@TenantId", dto.TenantId),
                    SqlParameterFactory.Create("@Name", dto.Name),
                    SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
                )
            );
        }

        // =========================
        // DELETE
        // =========================
        public int Delete(int customerId)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_Customer_Delete",
                    SqlParameterFactory.Create("@CustomerId", customerId)
                )
            );
        }

        // =========================
        // GET BY ID
        // =========================
        public CustomerDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Customer_GetById",
                SqlParameterFactory.Create("@CustomerId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<CustomerDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL (Tenant scoped)
        // =========================
        public List<CustomerDto> GetAll(int tenantId)
        {
            var list = new List<CustomerDto>();

            using (var reader = ExecuteReader("sp_Customer_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<CustomerDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY NAME
        // =========================
        public CustomerDto GetByName(int tenantId, string name)
        {
            using (var reader = ExecuteReader("sp_Customer_GetByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<CustomerDto>(reader);
            }

            return null;
        }

        // =========================
        // EXISTS CHECK (validation)
        // =========================
        public bool IsNameExists(DbExecutor db, int tenantId, string name, int? excludedCustomerId = null)
        {
            var result = db.ExecuteScalar("sp_Customer_IsNameExist",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name),
                SqlParameterFactory.Create("@ExcludeCustomerId", excludedCustomerId)
            );

            return Convert.ToInt32(result) == 1;
        }
    }
}
