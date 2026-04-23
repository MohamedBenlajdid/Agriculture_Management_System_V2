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

    public class InvoiceRepository : BaseRepository
    {
        public InvoiceRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(InvoiceDto dto)
        {
            var result = ExecuteScalar("sp_Invoice_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@SalesOrderId", dto.SalesOrderId),
                SqlParameterFactory.Create("@TotalAmount", dto.TotalAmount),
                SqlParameterFactory.Create("@StatusId", dto.StatusId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(InvoiceDto dto)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_Invoice_Update",
                    SqlParameterFactory.Create("@InvoiceId", dto.InvoiceId),
                    SqlParameterFactory.Create("@TenantId", dto.TenantId),
                    SqlParameterFactory.Create("@SalesOrderId", dto.SalesOrderId),
                    SqlParameterFactory.Create("@TotalAmount", dto.TotalAmount),
                    SqlParameterFactory.Create("@StatusId", dto.StatusId),
                    SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
                )
            );
        }

        // =========================
        // DELETE
        // =========================
        public int Delete(int invoiceId)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_Invoice_Delete",
                    SqlParameterFactory.Create("@InvoiceId", invoiceId)
                )
            );
        }

        // =========================
        // GET BY ID
        // =========================
        public InvoiceDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Invoice_GetById",
                SqlParameterFactory.Create("@InvoiceId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<InvoiceDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL (Tenant scoped)
        // =========================
        public List<InvoiceDto> GetAll(int tenantId)
        {
            var list = new List<InvoiceDto>();

            using (var reader = ExecuteReader("sp_Invoice_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<InvoiceDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY SALES ORDER
        // =========================
        public List<InvoiceDto> GetBySalesOrder(int salesOrderId)
        {
            var list = new List<InvoiceDto>();

            using (var reader = ExecuteReader("sp_Invoice_GetBySalesOrder",
                SqlParameterFactory.Create("@SalesOrderId", salesOrderId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<InvoiceDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY STATUS
        // =========================
        public List<InvoiceDto> GetByStatus(int tenantId, int statusId)
        {
            var list = new List<InvoiceDto>();

            using (var reader = ExecuteReader("sp_Invoice_GetByStatus",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@StatusId", statusId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<InvoiceDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // COUNT (Dashboard KPI)
        // =========================
        public int CountByTenant(int tenantId)
        {
            var result = ExecuteScalar("sp_Invoice_CountByTenant",
                SqlParameterFactory.Create("@TenantId", tenantId)
            );

            return Convert.ToInt32(result);
        }
    }
}
