using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.Mapper
{
    using System;
    using System.Data;
    using System.Reflection;

    public static class DbMapper
    {
        public static T Map<T>(IDataReader reader) where T : new()
        {
            T obj = new T();
            var properties = typeof(T).GetProperties();

            foreach (var prop in properties)
            {
                if (!reader.HasColumn(prop.Name)) continue;

                var value = reader[prop.Name];

                if (value == DBNull.Value) continue;

                var targetType = Nullable.GetUnderlyingType(prop.PropertyType)
                 ?? prop.PropertyType;

                if (value == DBNull.Value)
                {
                    prop.SetValue(obj, null);
                }
                else
                {
                    var safeValue = Convert.ChangeType(value, targetType);
                    prop.SetValue(obj, safeValue);
                }
            }

            return obj;
        }

        public static bool HasColumn(this IDataRecord reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
