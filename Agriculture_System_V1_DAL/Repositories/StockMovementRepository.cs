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

    public class StockMovementRepository : BaseRepository
    {
        public StockMovementRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT (CORE)
        // =========================
        public int Insert(StockMovementDto dto)
        {
            var result = ExecuteScalar("sp_StockMovement_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@ProductId", dto.ProductId),
                SqlParameterFactory.Create("@FarmId", dto.FarmId),
                SqlParameterFactory.Create("@MovementTypeId", dto.MovementTypeId),
                SqlParameterFactory.Create("@Quantity", dto.Quantity),
                SqlParameterFactory.Create("@ReferenceTypeId", dto.ReferenceTypeId),
                SqlParameterFactory.Create("@ReferenceId", dto.ReferenceId),
                SqlParameterFactory.Create("@MovementDate", dto.MovementDate)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // GET BY ID
        // =========================
        public StockMovementDto GetById(int id, int tenantId)
        {
            using (var reader = ExecuteReader("sp_StockMovement_GetById",
                SqlParameterFactory.Create("@StockMovementId", id),
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<StockMovementDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL
        // =========================
        public List<StockMovementDto> GetAll(int tenantId)
        {
            var list = new List<StockMovementDto>();

            using (var reader = ExecuteReader("sp_StockMovement_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<StockMovementDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY PRODUCT
        // =========================
        public List<StockMovementDto> GetByProduct(int tenantId, int productId)
        {
            var list = new List<StockMovementDto>();

            using (var reader = ExecuteReader("sp_StockMovement_GetByProduct",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@ProductId", productId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<StockMovementDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY FARM
        // =========================
        public List<StockMovementDto> GetByFarm(int tenantId, int farmId)
        {
            var list = new List<StockMovementDto>();

            using (var reader = ExecuteReader("sp_StockMovement_GetByFarm",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@FarmId", farmId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<StockMovementDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY DATE RANGE
        // =========================
        public List<StockMovementDto> GetByDateRange(int tenantId, DateTime start, DateTime end)
        {
            var list = new List<StockMovementDto>();

            using (var reader = ExecuteReader("sp_StockMovement_GetByDateRange",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@StartDate", start),
                SqlParameterFactory.Create("@EndDate", end)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<StockMovementDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // DELETE (RARE)
        // =========================
        public void Delete(int id, int tenantId)
        {
            ExecuteNonQuery("sp_StockMovement_Delete",
                SqlParameterFactory.Create("@StockMovementId", id),
                SqlParameterFactory.Create("@TenantId", tenantId)
            );
        }
    }
}
