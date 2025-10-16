using System;
using System.Collections.Generic;

namespace RflCrud.Utils
{
    public static class SortHelper
    {
        private static readonly HashSet<string> Allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ID","SI","NgayDongHangDuKien","BookingNumber","NgayDongHang","GiaTriUSD","GiaTriVND","CreatedOn"
        };

        public static string Sanitize(string input, string defaultColumn = "ID")
        {
            if (string.IsNullOrWhiteSpace(input)) return defaultColumn;
            return Allowed.Contains(input) ? input : defaultColumn;
        }

        public static string Direction(string dir)
        {
            return string.Equals(dir, "DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
        }
    }
}
