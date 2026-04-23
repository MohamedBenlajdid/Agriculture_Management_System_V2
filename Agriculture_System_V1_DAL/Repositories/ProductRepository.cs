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


    public class ProductRepository : BaseRepository
    {
        public ProductRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(ProductDto dto)
        {
            var result = ExecuteScalar("sp_Product_Insert",
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Unit", dto.Unit)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(ProductDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Product_Update",
                SqlParameterFactory.Create("@ProductId", dto.ProductId),
                SqlParameterFactory.Create("@TenantId", dto.TenantId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Unit", dto.Unit),
                SqlParameterFactory.Create("@RowVersion", dto.RowVersion)
            ));
        }

        // =========================
        // GET BY ID
        // =========================
        public ProductDto GetById(int id, int tenantId)
        {
            using (var reader = ExecuteReader("sp_Product_GetById",
                SqlParameterFactory.Create("@ProductId", id),
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<ProductDto>(reader);
            }

            return null;
        }

        // =========================
        // GET ALL
        // =========================
        public List<ProductDto> GetAll(int tenantId)
        {
            var list = new List<ProductDto>();

            using (var reader = ExecuteReader("sp_Product_GetAll",
                SqlParameterFactory.Create("@TenantId", tenantId)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<ProductDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY NAME
        // =========================
        public ProductDto GetByName(int tenantId, string name)
        {
            using (var reader = ExecuteReader("sp_Product_GetByName",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<ProductDto>(reader);
            }

            return null;
        }

        // =========================
        // EXISTS
        // =========================
        public bool IsNameExists(string name, int tenantId, int? excludedId = null)
        {
            var result = ExecuteScalar("sp_Product_IsNameExists",
                SqlParameterFactory.Create("@TenantId", tenantId),
                SqlParameterFactory.Create("@Name", name),
                SqlParameterFactory.Create("@ExcludedProductId", excludedId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // DELETE
        // =========================
        public void Delete(int id, int tenantId)
        {
            ExecuteNonQuery("sp_Product_Delete",
                SqlParameterFactory.Create("@ProductId", id),
                SqlParameterFactory.Create("@TenantId", tenantId)
            );
        }
    }
}
