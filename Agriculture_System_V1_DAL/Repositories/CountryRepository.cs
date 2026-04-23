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

    public class CountryRepository : BaseRepository
    {
        public CountryRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(CountryDto dto)
        {
            var result = ExecuteScalar("sp_Country_Insert",
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Code", dto.Code),
                SqlParameterFactory.Create("@PhoneCode", dto.PhoneCode),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(CountryDto dto)
        {
            return ExecuteNonQuery("sp_Country_Update",
                SqlParameterFactory.Create("@CountryId", dto.CountryId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Code", dto.Code),
                SqlParameterFactory.Create("@PhoneCode", dto.PhoneCode),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public List<CountryDto> GetAll(int page = 1, int size = 10)
        {
            var list = new List<CountryDto>();

            using (var reader = ExecuteReader("sp_Country_GetAll",
                SqlParameterFactory.Create("@PageNumber", page),
                SqlParameterFactory.Create("@PageSize", size)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<CountryDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY ID
        // =========================
        public CountryDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Country_GetById",
                SqlParameterFactory.Create("@CountryId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<CountryDto>(reader);
            }

            return null;
        }

        // =========================
        // GET BY CODE
        // =========================
        public CountryDto GetByCode(string code)
        {
            using (var reader = ExecuteReader("sp_Country_GetByCode",
                SqlParameterFactory.Create("@Code", code)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<CountryDto>(reader);
            }

            return null;
        }

        // =========================
        // EXISTS
        // =========================
        public bool IsCodeExists(string code, int? excludedCountryId = null)
        {
            var result = ExecuteScalar("sp_Country_IsCodeExists",
                SqlParameterFactory.Create("@Code", code),
                SqlParameterFactory.Create("@ExcludedCountryId", excludedCountryId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // GET ACTIVE
        // =========================
        public List<CountryDto> GetAllActive()
        {
            var list = new List<CountryDto>();

            using (var reader = ExecuteReader("sp_Country_GetAllActive"))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<CountryDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // DELETE
        // =========================
        public void Delete(int id)
        {
            ExecuteNonQuery("sp_Country_Delete",
                SqlParameterFactory.Create("@CountryId", id)
            );
        }
    }
}
