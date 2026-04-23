using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.SqlParameters
{
    using System.Data;
    using Microsoft.Data.SqlClient;

    public static class SqlParameterFactory
    {
        public static SqlParameter Create(string name, object value)
        {

            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter Create(string name, object value, SqlDbType type)
        {
            return new SqlParameter(name, type)
            {
                Value = value ?? DBNull.Value
            };
        }
    }
}
