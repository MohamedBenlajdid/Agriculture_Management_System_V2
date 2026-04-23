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

    public class SalesOrderRepository : BaseRepository
    {
        public SalesOrderRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(SalesOrderDto dto)
        {
            var result = ExecuteScalar("sp_SalesOrder_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@CustomerId", dto.CustomerId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@OrderDate", dto.OrderDate),
                SqlParameterFactory.Create("@StatusId", dto.StatusId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(SalesOrderDto dto)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_SalesOrder_Update",
                    SqlParameterFactory.Create("@SalesOrderId", dto.SalesOrderId),
                    SqlParameterFactory.Create("@TenantId", dto.TenantId),
                    SqlParameterFactory.Create("@CustomerId", dto.CustomerId),
                    SqlParameterFactory.Create("@FarmId", dto.FarmId),
                    SqlParameterFactory.Create("@OrderDate", dto.OrderDate),
                    SqlParameterFactory.Create("@StatusId", dto.StatusId),
                    SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
                )
            );
        }

        // =========================
        // DELETE
        // =========================
        public int Delete(int salesOrderId)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_SalesOrder_Delete",
                    SqlParameterFactory.Create("@SalesOrderId", salesOrderId)
                )
            );
        }

        // =========================
        // GET BY ID
        // =========================
        public SalesOrderDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_SalesOrder_GetById",
                SqlParameterFactory.Create("@SalesOrderId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<SalesOrderDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL (Tenant scoped)
        // =========================
        public List<SalesOrderDto> GetAll(int tenantId)
        {
            var list = new List<SalesOrderDto>();

            using (var reader = ExecuteReader("sp_SalesOrder_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<SalesOrderDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY CUSTOMER
        // =========================
        public List<SalesOrderDto> GetByCustomer(int customerId)
        {
            var list = new List<SalesOrderDto>();

            using (var reader = ExecuteReader("sp_SalesOrder_GetByCustomer",
                SqlParameterFactory.Create("@CustomerId", customerId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<SalesOrderDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY STATUS
        // =========================
        public List<SalesOrderDto> GetByStatus(int tenantId, int statusId)
        {
            var list = new List<SalesOrderDto>();

            using (var reader = ExecuteReader("sp_SalesOrder_GetByStatus",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@StatusId", statusId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<SalesOrderDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // COUNT ORDERS
        // =========================
        public int CountByTenant(int tenantId)
        {
            var result = ExecuteScalar("sp_SalesOrder_CountByTenant",
                SqlParameterFactory.Create("@TenantId", tenantId)
            );

            return Convert.ToInt32(result);
        }
    }
}
