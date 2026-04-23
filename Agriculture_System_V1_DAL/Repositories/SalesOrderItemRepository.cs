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

    public class SalesOrderItemRepository : BaseRepository
    {
        public SalesOrderItemRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT ITEM
        // =========================
        public int Insert(SalesOrderItemDto dto)
        {
            var result = ExecuteScalar("sp_SalesOrderItem_Insert",
                SqlParameterFactory.Create("@SalesOrderId", dto.SalesOrderId),
                SqlParameterFactory.Create("@ProductId", dto.ProductId),
                SqlParameterFactory.Create("@Quantity", dto.Quantity),
                SqlParameterFactory.Create("@UnitPrice", dto.UnitPrice)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE ITEM
        // =========================
        public int Update(SalesOrderItemDto dto)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_SalesOrderItem_Update",
                    SqlParameterFactory.Create("@SalesOrderItemId", dto.SalesOrderItemId),
                    SqlParameterFactory.Create("@SalesOrderId", dto.SalesOrderId),
                    SqlParameterFactory.Create("@ProductId", dto.ProductId),
                    SqlParameterFactory.Create("@Quantity", dto.Quantity),
                    SqlParameterFactory.Create("@UnitPrice", dto.UnitPrice),
                    SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
                )
            );
        }

        // =========================
        // DELETE ITEM
        // =========================
        public int Delete(int salesOrderItemId)
        {
            return Convert.ToInt32(
                ExecuteScalar("sp_SalesOrderItem_Delete",
                    SqlParameterFactory.Create("@SalesOrderItemId", salesOrderItemId)
                )
            );
        }

        // =========================
        // GET ITEMS BY ORDER (UI GRID)
        // =========================
        public List<SalesOrderItemDto> GetByOrder(int salesOrderId)
        {
            var list = new List<SalesOrderItemDto>();

            using (var reader = ExecuteReader("sp_SalesOrderItem_GetByOrder",
                SqlParameterFactory.Create("@SalesOrderId", salesOrderId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<SalesOrderItemDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET ITEM BY ID
        // =========================
        public SalesOrderItemDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_SalesOrderItem_GetById",
                SqlParameterFactory.Create("@SalesOrderItemId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<SalesOrderItemDto>(reader);
            }

            return null;
        }

        // =========================
        // DELETE ALL BY ORDER
        // =========================
        public int DeleteByOrder(int salesOrderId)
        {
            var result = ExecuteScalar("sp_SalesOrderItem_DeleteByOrder",
                SqlParameterFactory.Create("@SalesOrderId", salesOrderId)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // GET ORDER TOTAL (IMPORTANT FOR BILLING)
        // =========================
        public decimal GetOrderTotal(int salesOrderId)
        {
            var result = ExecuteScalar("sp_SalesOrderItem_GetTotalByOrder",
                SqlParameterFactory.Create("@SalesOrderId", salesOrderId)
            );

            return result == null ? 0 : Convert.ToDecimal(result);
        }
    }
}
