using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.BaseRepository
{
    using Agriculture_System_V1_DAL.Executor;
    using System.Collections.Generic;
    using Microsoft.Data.SqlClient;

    public abstract class BaseRepository
    {
        protected readonly DbExecutor _db;

        protected BaseRepository(DbExecutor db)
        {
            _db = db;
        }

        protected int ExecuteNonQuery(string sp, params SqlParameter[] p)
            => _db.ExecuteNonQuery(sp, p);

        protected object ExecuteScalar(string sp, params SqlParameter[] p)
            => _db.ExecuteScalar(sp, p);

        protected SqlDataReader ExecuteReader(string sp, params SqlParameter[] p)
            => _db.ExecuteReader(sp, p);
    }
}
