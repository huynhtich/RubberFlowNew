using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RflCrud.Utils
{

    public static class FormValidator
    {
        private static readonly char[] TagSeparators = new[] { ',', ';', '|', ' ', '\t' };

        public static HashSet<string> ParseTags(string tagStr)
        {
            if (string.IsNullOrWhiteSpace(tagStr))
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var parts = tagStr
                .Split(TagSeparators, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim());

            return new HashSet<string>(parts, StringComparer.OrdinalIgnoreCase);
        }

        public static bool HasAnyAllowedTag(HashSet<string> tags, HashSet<string> allowedTags)
            => tags != null && allowedTags != null && tags.Overlaps(allowedTags);

        private static bool HasReq(HashSet<string> tags)
            => tags != null && tags.Contains("REQ");

        public static bool ValidateAclInputs(Control root, string role, ErrorProvider err, out Dictionary<Control, string> errors)
        {
            errors = new Dictionary<Control, string>();
            if (root == null) return true;
            err?.Clear(); // chỉ clear ở cấp form, KHÔNG clear từng control ẩn

            var allowedTags = AclService.GetAllowedTags(role);
            Control firstVisibleError = null;

            foreach (Control ctl in EnumerateAllControls(root))
            {
                var tags = ParseTags(ctl.Tag as string);
                bool allowed = HasAnyAllowedTag(tags, allowedTags);
                bool required = allowed && HasReq(tags);

                // 1) Nếu control ẨN hoặc DISABLED: không đụng vào lỗi cũ, nhưng phải ghi nhận lại nếu đang có lỗi
                if (!ctl.Visible || !ctl.Enabled)
                {
                    if (err != null)
                    {
                        var prev = err.GetError(ctl);
                        if (!string.IsNullOrEmpty(prev))
                        {
                            // giữ lỗi cũ để ValidateAclInputs vẫn trả về false
                            errors[ctl] = prev;
                        }
                    }
                    continue;
                }

                // 2) Control đang hiển thị
                if (!required)
                {
                    // Không bắt buộc thì xóa lỗi hiển thị (nếu còn)
                    err?.SetError(ctl, "");
                    continue;
                }

                // Validate theo loại control
                string fieldName = !string.IsNullOrWhiteSpace(ctl.AccessibleName) ? ctl.AccessibleName : ctl.Name;
                string message = null;

                // TEXTBOX
                if (ctl is TextBox tb)
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                        message = "Vui lòng nhập " + fieldName + ".";
                    SetError(ctl, message, err, ref firstVisibleError, errors, preferVisible: true);
                    continue;
                }

                // NUMERICUPDOWN
                if (ctl is NumericUpDown nud)
                {
                    if (nud.Value <= 0)
                        message = fieldName + " phải lớn hơn 0.";
                    SetError(ctl, message, err, ref firstVisibleError, errors, preferVisible: true);
                    continue;
                }

                // COMBOBOX
                if (ctl is ComboBox cb)
                {
                    bool ok;
                    if (cb.DataSource != null && !string.IsNullOrEmpty(cb.ValueMember))
                    {
                        var val = cb.SelectedValue;
                        ok = val != null && (!(val is string) || !string.IsNullOrWhiteSpace((string)val));
                    }
                    else
                    {
                        ok = (cb.DropDownStyle == ComboBoxStyle.DropDownList)
                             ? cb.SelectedIndex >= 0
                             : !string.IsNullOrWhiteSpace(cb.Text);
                    }
                    if (!ok) message = "Vui lòng chọn " + fieldName + ".";
                    SetError(ctl, message, err, ref firstVisibleError, errors, preferVisible: true);
                    continue;
                }

                // DATETIMEPICKER
                if (ctl is DateTimePicker dtp)
                {
                    bool hasValue = !dtp.ShowCheckBox || (dtp.ShowCheckBox && dtp.Checked);
                    if (!hasValue)
                        message = fieldName + " chưa có giá trị.";
                    else if (dtp.Value < dtp.MinDate || dtp.Value > dtp.MaxDate)
                        message = fieldName + " không hợp lệ.";
                    SetError(ctl, message, err, ref firstVisibleError, errors, preferVisible: true);
                    continue;
                }

                // ...mở rộng thêm nếu cần
            }

            // Chỉ focus vào control có lỗi nếu nó đang hiển thị & có thể focus
            if (firstVisibleError != null && firstVisibleError.Visible && firstVisibleError.CanFocus)
                firstVisibleError.Focus();

            return errors.Count == 0;
        }

        private static void SetError(
            Control ctl,
            string message,
            ErrorProvider err,
            ref Control firstVisibleError,
            Dictionary<Control, string> errors,
            bool preferVisible)
        {
            if (!string.IsNullOrEmpty(message))
            {
                err?.SetError(ctl, message);
                errors[ctl] = message;

                if (preferVisible && firstVisibleError == null && ctl.Visible && ctl.CanFocus)
                    firstVisibleError = ctl;
            }
            else
            {
                err?.SetError(ctl, "");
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

    //public static class FormValidator
    //{
    //    public static bool ValidateAclInputs(Control root, string role, ErrorProvider err, out Dictionary<Control, string> errors)
    //    {
    //        errors = new Dictionary<Control, string>();
    //        if (root == null) return true;
    //        if (err != null) err.Clear();

    //        var allowedTags = AclService.GetAllowedTags(role);
    //        Control firstError = null;

    //        foreach (Control ctl in EnumerateAllControls(root))
    //        {
    //            // Chỉ kiểm các control có Tag hợp lệ + đang hiển thị + được bật
    //            var tagStr = ctl.Tag as string;
    //            bool tagAllowed = !string.IsNullOrWhiteSpace(tagStr) && allowedTags.Contains(tagStr);
    //            if (!tagAllowed || !ctl.Visible || !ctl.Enabled) continue;

    //            string fieldName = !string.IsNullOrWhiteSpace(ctl.AccessibleName) ? ctl.AccessibleName : ctl.Name;
    //            string message = null;

    //            // TEXTBOX
    //            var tb = ctl as TextBox;
    //            if (tb != null)
    //            {
    //                if (string.IsNullOrWhiteSpace(tb.Text))
    //                    message = "Vui lòng nhập " + fieldName + ".";
    //                SetError(ctl, message, err, ref firstError, errors);
    //                continue;
    //            }

    //            // NUMERICUPDOWN
    //            var nud = ctl as NumericUpDown;
    //            if (nud != null)
    //            {
    //                if (nud.Value <= 0) message = fieldName + " phải lớn hơn 0.";
    //                SetError(ctl, message, err, ref firstError, errors);
    //                continue;
    //            }

    //            // COMBOBOX
    //            var cb = ctl as ComboBox;
    //            if (cb != null)
    //            {
    //                bool ok;
    //                if (cb.DataSource != null && !string.IsNullOrEmpty(cb.ValueMember))
    //                {
    //                    var val = cb.SelectedValue;
    //                    ok = val != null && (!(val is string) || !string.IsNullOrWhiteSpace((string)val));
    //                }
    //                else
    //                {
    //                    if (cb.DropDownStyle == ComboBoxStyle.DropDownList)
    //                        ok = cb.SelectedIndex >= 0;
    //                    else
    //                        ok = !string.IsNullOrWhiteSpace(cb.Text);
    //                }
    //                if (!ok) message = "Vui lòng chọn " + fieldName + ".";
    //                SetError(ctl, message, err, ref firstError, errors);
    //                continue;
    //            }

    //            // DATETIMEPICKER
    //            var dtp = ctl as DateTimePicker;
    //            if (dtp != null)
    //            {
    //                bool hasValue = !dtp.ShowCheckBox || (dtp.ShowCheckBox && dtp.Checked);
    //                if (!hasValue) message = fieldName + " chưa có giá trị.";
    //                else
    //                {
    //                    // tránh user để sát MinDate/MaxDate không hợp lệ nghiệp vụ
    //                    if (dtp.Value < dtp.MinDate || dtp.Value > dtp.MaxDate)
    //                        message = fieldName + " không hợp lệ.";
    //                }
    //                SetError(ctl, message, err, ref firstError, errors);
    //                continue;
    //            }

    //            // Các control nhập khác nếu cần mở rộng…
    //        }

    //        if (firstError != null) firstError.Focus();
    //        return errors.Count == 0;
    //    }

    //    private static void SetError(Control ctl, string message, ErrorProvider err, ref Control firstError, Dictionary<Control, string> errors)
    //    {
    //        if (!string.IsNullOrEmpty(message))
    //        {
    //            if (err != null) err.SetError(ctl, message);
    //            errors[ctl] = message;
    //            if (firstError == null) firstError = ctl;
    //        }
    //        else
    //        {
    //            if (err != null) err.SetError(ctl, "");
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
