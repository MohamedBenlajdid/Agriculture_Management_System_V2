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
    public class StockRepository : BaseRepository
    {
        public StockRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(StockDto dto)
        {
            var result = ExecuteScalar("sp_Stock_Insert",
                SqlParameterFactory.Create("@ProductId", dto.ProductId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@QuantityOnHand", dto.QuantityOnHand)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE (ROWVERSION SAFE)
        // =========================
        public int Update(StockDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Stock_Update",
                SqlParameterFactory.Create("@ProductId", dto.ProductId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@QuantityOnHand", dto.QuantityOnHand),
                SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
            ));
        }

        // =========================
        // GET BY PRODUCT + FARM
        // =========================
        public StockDto Get(int tenantId, int productId, int farmId)
        {
            using (var reader = ExecuteReader("sp_Stock_GetByProduct",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ProductId", productId),
                SqlParameterFactory.Create("@FarmId", farmId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<StockDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL
        // =========================
        public List<StockDto> GetAll(int tenantId)
        {
            var list = new List<StockDto>();

            using (var reader = ExecuteReader("sp_Stock_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<StockDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // EXISTS
        // =========================
        public bool Exists(int tenantId, int productId, int farmId)
        {
            var result = ExecuteScalar("sp_Stock_Exists",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ProductId", productId),
                SqlParameterFactory.Create("@FarmId", farmId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // ADD QUANTITY
        // =========================
        public int AddQuantity(int tenantId, int productId, int farmId, decimal quantity)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Stock_AddQuantity",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ProductId", productId),
                SqlParameterFactory.Create("@FarmId", farmId),
                SqlParameterFactory.Create("@Quantity", quantity)
            ));
        }

        // =========================
        // REMOVE QUANTITY
        // =========================
        public int RemoveQuantity(int tenantId, int productId, int farmId, decimal quantity)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Stock_RemoveQuantity",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ProductId", productId),
                SqlParameterFactory.Create("@FarmId", farmId),
                SqlParameterFactory.Create("@Quantity", quantity)
            ));
        }

        // =========================
        // DELETE
        // =========================
        public void Delete(int tenantId, int productId, int farmId)
        {
            ExecuteNonQuery("sp_Stock_Delete",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ProductId", productId),
                SqlParameterFactory.Create("@FarmId", farmId)
            );
        }
    }
}
