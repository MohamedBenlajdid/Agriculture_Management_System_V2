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

    public class PersonRepository : BaseRepository
    {
        public PersonRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(PersonDto dto)
        {
            var result = ExecuteScalar("sp_Person_Insert",
                SqlParameterFactory.Create("@FirstName", dto.FirstName),
                SqlParameterFactory.Create("@LastName", dto.LastName),
                SqlParameterFactory.Create("@Phone", dto.Phone),
                SqlParameterFactory.Create("@Email", dto.Email),
                SqlParameterFactory.Create("@CountryId", dto.CountryId),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            );

            return System.Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(PersonDto dto)
        {
            return Convert.ToInt32(ExecuteScalar("sp_Person_Update",
                SqlParameterFactory.Create("@PersonId", dto.PersonId),
                SqlParameterFactory.Create("@FirstName", dto.FirstName),
                SqlParameterFactory.Create("@LastName", dto.LastName),
                SqlParameterFactory.Create("@Phone", dto.Phone),
                SqlParameterFactory.Create("@Email", dto.Email),
                SqlParameterFactory.Create("@CountryId", dto.CountryId),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            )) ;
        }

        // =========================
        // GET ALL
        // =========================
        public List<PersonDto> GetAll(int page = 1, int size = 10)
        {
            var list = new List<PersonDto>();

            using (var reader = ExecuteReader("sp_Person_GetAll",
                SqlParameterFactory.Create("@PageNumber", page),
                SqlParameterFactory.Create("@PageSize", size)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<PersonDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY ID
        // =========================
        public PersonDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Person_GetById",
                SqlParameterFactory.Create("@PersonId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<PersonDto>(reader);
            }

            return null;
        }

        public PersonDto GetByEmail(string Email)
        {
            using (var reader = ExecuteReader("sp_Person_GetByEmail",
                SqlParameterFactory.Create("@Email", Email)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<PersonDto>(reader);
            }

            return null;
        }

        public PersonDto GetByPhone(string Phone)
        {
            using (var reader = ExecuteReader("sp_Person_GetByPhone",
                SqlParameterFactory.Create("@Phone", Phone)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<PersonDto>(reader);
            }

            return null;
        }

        public bool IsEmailExists(DbExecutor db, string email, int? excludedPersonId = null)
        {
            var result = db.ExecuteScalar(
                "sp_Person_IsEmailExists",
                SqlParameterFactory.Create("@Email", email),
                SqlParameterFactory.Create("@ExcludedPersonId", excludedPersonId)
            );

            return result != null && Convert.ToInt32(result) == 1;
        }


        public bool IsPhoneExists(DbExecutor db, string phone, int? excludedPersonId = null)
        {
            var result = db.ExecuteScalar(
                "sp_Person_IsPhoneExists",
                SqlParameterFactory.Create("@Phone", phone),
                SqlParameterFactory.Create("@ExcludedPersonId", excludedPersonId)
            );

            return result != null && Convert.ToInt32(result) == 1;
        }
        // =========================
        // DELETE
        // =========================
        public void Delete(int id)
        {
            ExecuteNonQuery("sp_Person_Delete",
                SqlParameterFactory.Create("@PersonId", id)
            );
        }
    }

}
