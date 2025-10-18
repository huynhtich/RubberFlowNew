using RflCrud.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;

namespace RflCrud.Utils
{
    public static class DiffHelper
    {
        // Các kiểu đơn giản chấp nhận so sánh trực tiếp
        private static readonly HashSet<Type> SimpleTypes = new HashSet<Type>
    {
        typeof(string), typeof(bool), typeof(byte), typeof(sbyte),
        typeof(short), typeof(ushort), typeof(int), typeof(uint),
        typeof(long), typeof(ulong), typeof(float), typeof(double),
        typeof(decimal), typeof(DateTime), typeof(DateTimeOffset),
        typeof(Guid), typeof(TimeSpan)
    };

        private static bool IsSimple(Type t)
        {
            var type = Nullable.GetUnderlyingType(t) ?? t;
            return SimpleTypes.Contains(type) || type.IsEnum;
        }

        public static List<FieldChange> ComputeChanges<T>(
            T oldObj, T newObj, IEnumerable<string> groupFields, StringComparer comparer = null)
        {
            if (comparer == null)
                comparer = StringComparer.OrdinalIgnoreCase;

            var fieldSet = new HashSet<string>(groupFields ?? Enumerable.Empty<string>(), comparer);
            var changes = new List<FieldChange>();

            if (oldObj == null || newObj == null || fieldSet.Count == 0)
                return changes;

            var props = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                                 .Where(p => p.CanRead && IsSimple(p.PropertyType));

            foreach (var p in props)
            {
                if (!fieldSet.Contains(p.Name)) continue;

                var ov = p.GetValue(oldObj);
                var nv = p.GetValue(newObj);

                // Normalize về chuỗi để ghi journal
                string toStr(object v)
                {
                    if (v == null) return null;
                    if (v is DateTime dt) return dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    if (v is DateTimeOffset dto) return dto.ToString("yyyy-MM-dd HH:mm:ss.fff zzz");
                    return Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture);
                }

                var os = toStr(ov);
                var ns = toStr(nv);

                if (!Equals(os, ns))
                {
                    changes.Add(new FieldChange { Field = p.Name, Old = os, New = ns });
                }
            }

            return changes;
        }

        public static string ToJson(IEnumerable<FieldChange> changes)
            => (changes == null || !changes.Any())
                ? null
                : JsonSerializer.Serialize(changes, new JsonSerializerOptions { WriteIndented = false });
    }

}
