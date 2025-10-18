using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RflCrud.Utils
{
    public static class RoleFieldMap
    {
        public static readonly Dictionary<string, string[]> Map =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                ["LichTau"] = new[] { "BookingNumber", "NgayGioCatMangSIVGM", "NgayGioCatMangTaiCang", "NgayTauChay", "CangDich", "ThiTruong" },
                ["GroupB"] = new[] { "Spec", "Unit", "Weight", "Price" },
                ["GroupC"] = new[] { "Approved", "ApprovedBy", "ApprovedAt" },
            };

        public static IEnumerable<string> FieldsFor(string roleGroup) =>
            Map.TryGetValue(roleGroup ?? "", out var arr) ? arr : Array.Empty<string>();
    }

}
