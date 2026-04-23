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
    using Microsoft.Data.SqlClient;

    public class RoleRepository : BaseRepository
    {
        public RoleRepository(DbExecutor db) : base(db) { }

        // =========================
        // INSERT
        // =========================
        public int Insert(RoleDto dto)
        {
            var result = ExecuteScalar("sp_Role_Insert",
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Description", dto.Description),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            );

            return Convert.ToInt32(result);
        }

        // =========================
        // UPDATE
        // =========================
        public int Update(RoleDto dto)
        {
            return ExecuteNonQuery("sp_Role_Update",
                SqlParameterFactory.Create("@RoleId", dto.RoleId),
                SqlParameterFactory.Create("@Name", dto.Name),
                SqlParameterFactory.Create("@Description", dto.Description),
                SqlParameterFactory.Create("@IsActive", dto.IsActive)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public List<RoleDto> GetAll(int page = 1, int size = 10)
        {
            var list = new List<RoleDto>();

            using (var reader = ExecuteReader("sp_Role_GetAll",
                SqlParameterFactory.Create("@PageNumber", page),
                SqlParameterFactory.Create("@PageSize", size)
            ))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<RoleDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // GET BY ID
        // =========================
        public RoleDto GetById(int id)
        {
            using (var reader = ExecuteReader("sp_Role_GetById",
                SqlParameterFactory.Create("@RoleId", id)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<RoleDto>(reader);
            }

            return null;
        }

        // =========================
        // GET BY NAME
        // =========================
        public RoleDto GetByName(string name)
        {
            using (var reader = ExecuteReader("sp_Role_GetByName",
                SqlParameterFactory.Create("@Name", name)
            ))
            {
                if (reader.Read())
                    return DbMapper.Map<RoleDto>(reader);
            }

            return null;
        }

        // =========================
        // EXISTS (NAME)
        // =========================
        public bool IsNameExists(string name, int? excludedRoleId = null)
        {
            var result = ExecuteScalar("sp_Role_IsNameExists",
                SqlParameterFactory.Create("@Name", name),
                SqlParameterFactory.Create("@ExcludedRoleId", excludedRoleId)
            );

            return Convert.ToInt32(result) == 1;
        }

        // =========================
        // GET ACTIVE (FOR COMBO)
        // =========================
        public List<RoleDto> GetAllActive()
        {
            var list = new List<RoleDto>();

            using (var reader = ExecuteReader("sp_Role_GetAllActive"))
            {
                while (reader.Read())
                {
                    list.Add(DbMapper.Map<RoleDto>(reader));
                }
            }

            return list;
        }

        // =========================
        // DELETE
        // =========================
        public void Delete(int id)
        {
            ExecuteNonQuery("sp_Role_Delete",
                SqlParameterFactory.Create("@RoleId", id)
            );
        }
    }

}
