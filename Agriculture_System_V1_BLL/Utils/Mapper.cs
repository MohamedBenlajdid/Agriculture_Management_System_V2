using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    public static class ReflectionMapper
    {
        // 🔥 CACHE (performance boost)
        private static readonly Dictionary<Type, PropertyInfo[]> _propertyCache
            = new Dictionary<Type, PropertyInfo[]>();

        // =========================
        // MAP SINGLE
        // =========================
        public static TDest Map<TSource, TDest>(TSource source)
            where TDest : new()
        {
            if (source == null)
                return default;

            var destination = new TDest();

            var sourceProps = GetProperties(typeof(TSource));
            var destProps = GetProperties(typeof(TDest));

            foreach (var destProp in destProps)
            {
                var sourceProp = sourceProps
                    .FirstOrDefault(p => p.Name == destProp.Name);

                if (sourceProp == null)
                    continue;

                if (!destProp.CanWrite)
                    continue;

                var value = sourceProp.GetValue(source);

                if (value == null)
                    continue;

                // 🔥 Handle compatible types only
                if (destProp.PropertyType.IsAssignableFrom(sourceProp.PropertyType))
                {
                    destProp.SetValue(destination, value);
                }
            }

            return destination;
        }

        // =========================
        // MAP LIST
        // =========================
        public static List<TDest> MapList<TSource, TDest>(IEnumerable<TSource> source)
            where TDest : new()
        {
            var list = new List<TDest>();

            if (source == null)
                return list;

            foreach (var item in source)
            {
                list.Add(Map<TSource, TDest>(item));
            }

            return list;
        }

        // =========================
        // PROPERTY CACHE
        // =========================
        private static PropertyInfo[] GetProperties(Type type)
        {
            if (_propertyCache.ContainsKey(type))
                return _propertyCache[type];

            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            _propertyCache[type] = props;

            return props;
        }
    }
}
