using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RflCrud.Utils
{

    public enum FormMode { None, Insert, Edit }

    public static class AclService
    {
        private static readonly Dictionary<string, HashSet<string>> RoleTagMap =
            new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Admin"] = CreateSet("SI", "BK", "XK", "TT", "CPL"),
                ["TaoDonHang"] = CreateSet("SI"),
                ["LichTau"] = CreateSet("BK", "XK"),
                ["XuatHang"] = CreateSet("XK"),
                ["ThanhToan"] = CreateSet("TT"),
                ["Complant"] = CreateSet("CPL"),
                ["OnlyView"] = CreateSet()
            };

        private static HashSet<string> CreateSet(params string[] tags)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (tags != null) set.UnionWith(tags);
            return set;
        }

        public static HashSet<string> GetAllowedTags(string role)
        {
            return RoleTagMap.TryGetValue(role ?? string.Empty, out var allowed)
                   ? allowed
                   : new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        // ====== MỚI: parse Tag & kiểm tra ======
        private static readonly char[] TagSeparators = new[] { ',', ';', '|', ' ', '\t' };

        private static HashSet<string> ParseTags(string tagStr)
        {
            if (string.IsNullOrWhiteSpace(tagStr))
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var parts = tagStr
                .Split(TagSeparators, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim());

            return new HashSet<string>(parts, StringComparer.OrdinalIgnoreCase);
        }

        private static bool HasAnyAllowedTag(HashSet<string> tags, HashSet<string> allowedTags)
            => tags != null && allowedTags != null && tags.Overlaps(allowedTags);

        public static void ApplyAcl(Control root, string role, FormMode mode)
        {
            bool canEditByMode = (mode == FormMode.Insert || mode == FormMode.Edit);
            var allowedTags = GetAllowedTags(role);

            foreach (Control ctl in EnumerateAllControls(root))
            {
                if (ctl is ContainerControl || ctl is GroupBox || ctl is Panel || ctl is TabControl || ctl is TabPage)
                    continue;

                var tags = ParseTags(ctl.Tag as string);
                bool tagAllowed = HasAnyAllowedTag(tags, allowedTags);

                // Quy tắc theo yêu cầu:
                // - Có RoleTagMap -> cho phép nhập (nếu mode cho phép)
                // - Không có RoleTagMap -> khóa nhập
                bool enableThis = canEditByMode && tagAllowed;

                if (ctl is TextBox tb)
                {
                    tb.ReadOnly = !enableThis;
                    tb.TabStop = enableThis;
                    continue;
                }

                if (ctl is RichTextBox rtb)
                {
                    rtb.ReadOnly = !enableThis;
                    rtb.TabStop = enableThis;
                    continue;
                }

                if (ctl is MaskedTextBox mtb)
                {
                    mtb.ReadOnly = !enableThis;
                    mtb.TabStop = enableThis;
                    continue;
                }

                if (ctl is NumericUpDown nud)
                {
                    nud.Enabled = enableThis;
                    nud.TabStop = enableThis;
                    continue;
                }

                if (ctl is ComboBox cb)
                {
                    cb.Enabled = enableThis;
                    cb.TabStop = enableThis;
                    continue;
                }

                if (ctl is DateTimePicker dtp)
                {
                    dtp.Enabled = enableThis;
                    dtp.TabStop = enableThis;
                    continue;
                }

                if (ctl is CheckBox chk)
                {
                    chk.Enabled = enableThis;
                    chk.TabStop = enableThis;
                    continue;
                }

                if (ctl is LinkLabel ll)
                {
                    ll.Enabled = enableThis;
                    continue;
                }

                if (ctl is ListView lv)
                {
                    lv.Enabled = enableThis;
                    lv.TabStop = enableThis;
                    continue;
                }

                if (ctl is ToolStrip ts)
                {
                    foreach (ToolStripItem item in ts.Items)
                    {
                        var itemTags = ParseTags(item.Tag as string);
                        bool itemAllowed = HasAnyAllowedTag(itemTags, allowedTags);
                        item.Enabled = canEditByMode && itemAllowed;
                    }
                    continue;
                }

                // Mặc định: nếu không match kiểu trên, chỉ tắt TabStop khi không enable
                if (!enableThis) ctl.TabStop = false;
            }
        }

        private static IEnumerable<Control> EnumerateAllControls(Control root)
        {
            var stack = new Stack<Control>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var c = stack.Pop();
                foreach (Control child in c.Controls)
                {
                    yield return child;
                    stack.Push(child);
                }
            }
        }
    }

    //public enum FormMode { None, Insert, Edit }
    //public static class AclService
    //{
    //    private static readonly Dictionary<string, HashSet<string>> RoleTagMap =
    //        new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
    //        {
    //            ["Admin"] = CreateSet("SI", "BK", "XK", "TT", "CPL"),
    //            ["TaoDonHang"] = CreateSet("SI"),
    //            ["LichTau"] = CreateSet("BK"),
    //            ["XuatHang"] = CreateSet("XK"),
    //            ["ThanhToan"] = CreateSet("TT"),
    //            ["Complant"] = CreateSet("CPL"),
    //            ["OnlyView"] = CreateSet()
    //        };

    //    // Tạo HashSet case-insensitive và nạp sẵn phần tử
    //    private static HashSet<string> CreateSet(params string[] tags)
    //    {
    //        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    //        if (tags != null) set.UnionWith(tags);
    //        return set;
    //    }

    //    public static HashSet<string> GetAllowedTags(string role)
    //    {
    //        HashSet<string> allowed;
    //        if (!RoleTagMap.TryGetValue(role ?? string.Empty, out allowed))
    //            allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    //        return allowed;
    //    }

    //    public static void ApplyAcl(Control root, string role, FormMode mode)
    //    {
    //        bool canEdit = (mode == FormMode.Insert || mode == FormMode.Edit);

    //        HashSet<string> allowedTags;
    //        if (!RoleTagMap.TryGetValue(role ?? string.Empty, out allowedTags))
    //            allowedTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    //        foreach (Control ctl in EnumerateAllControls(root))
    //        {
    //            // bỏ cú pháp `or` pattern của C# 9
    //            if (ctl is ContainerControl || ctl is GroupBox || ctl is Panel || ctl is TabControl || ctl is TabPage)
    //                continue;

    //            var tagStr = ctl.Tag as string;
    //            bool tagAllowed = !string.IsNullOrWhiteSpace(tagStr) && allowedTags.Contains(tagStr);
    //            bool enableThis = canEdit && tagAllowed;

    //            var tb = ctl as TextBox;
    //            if (tb != null) { tb.ReadOnly = !enableThis; tb.TabStop = enableThis; continue; }

    //            var rtb = ctl as RichTextBox;
    //            if (rtb != null) { rtb.ReadOnly = !enableThis; rtb.TabStop = enableThis; continue; }

    //            var mtb = ctl as MaskedTextBox;
    //            if (mtb != null) { mtb.ReadOnly = !enableThis; mtb.TabStop = enableThis; continue; }

    //            var nud = ctl as NumericUpDown;
    //            if (nud != null) { nud.Enabled = enableThis; nud.TabStop = enableThis; continue; }

    //            var cb = ctl as ComboBox;
    //            if (cb != null) { cb.Enabled = enableThis; cb.TabStop = enableThis; continue; }

    //            var dtp = ctl as DateTimePicker;
    //            if (dtp != null) { dtp.Enabled = enableThis; dtp.TabStop = enableThis; continue; }

    //            var chk = ctl as CheckBox;
    //            if (chk != null) { chk.Enabled = enableThis; chk.TabStop = enableThis; continue; }

    //            //var rb = ctl as RadioButton;
    //            //if (rb != null) { rb.Enabled = enableThis; rb.TabStop = enableThis; continue; }

    //            //var btn = ctl as Button;
    //            //if (btn != null) { btn.Enabled = enableThis; continue; }

    //            //var dgv = ctl as DataGridView;
    //            //if (dgv != null) { dgv.ReadOnly = !enableThis; dgv.Enabled = true; dgv.TabStop = enableThis; continue; }

    //            var ll = ctl as LinkLabel;
    //            if (ll != null) { ll.Enabled = enableThis; continue; }

    //            var lv = ctl as ListView;
    //            if (lv != null) { lv.Enabled = enableThis; lv.TabStop = enableThis; continue; }

    //            var ts = ctl as ToolStrip;
    //            if (ts != null)
    //            {
    //                foreach (ToolStripItem item in ts.Items)
    //                {
    //                    var itemTag = item.Tag as string;
    //                    bool itemAllowed = !string.IsNullOrWhiteSpace(itemTag) && allowedTags.Contains(itemTag);
    //                    item.Enabled = canEdit && itemAllowed;
    //                }
    //                continue;
    //            }

    //            //ctl.Enabled = enableThis;
    //            if (!enableThis) ctl.TabStop = false;
    //        }
    //    }

    //    private static IEnumerable<Control> EnumerateAllControls(Control root)
    //    {
    //        var stack = new Stack<Control>();
    //        stack.Push(root);
    //        while (stack.Count > 0)
    //        {
    //            var c = stack.Pop();
    //            foreach (Control child in c.Controls)
    //            {
    //                yield return child;
    //                stack.Push(child);
    //            }
    //        }
    //    }
    //}
}
