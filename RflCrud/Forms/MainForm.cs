using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using RflCrud.Data;
using RflCrud.Models;
using RflCrud.Repositories;
using System.Configuration;
using System.Data;
using System.Drawing;

namespace RflCrud.Forms
{
    public partial class MainForm : Form
    {
        private int _pageIndex = 0;
        private int _totalCount = 0;
        private readonly LichGiaoHangRepository _repo = new LichGiaoHangRepository();

        public MainForm()
        {
            InitializeComponent();

            // Không tự sinh cột – tránh bind byte[] RowVersionNo thành ảnh
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkBlue;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 0, Visible = false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayDongHangDuKien", HeaderText = "Ngày dự kiến đóng hàng", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SI", HeaderText = "SI" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoHopDong", HeaderText = "Số hợp đồng" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tenkh", HeaderText = "Tên KH", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tensanpham", HeaderText = "Tên SP" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BookingNumber", HeaderText = "Booking" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuongXuat", HeaderText = "SL Xuất" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GiaTriVND", HeaderText = "Giá trị VND" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GiaTriUSD", HeaderText = "Giá trị USD" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CreatedOn", HeaderText = "Tạo lúc" });

            // Tránh hiện hộp thoại DataError mặc định
            grid.DataError += (s, e) => { e.ThrowException = false; };


            cboSort.SelectedIndex = 0;
            cboDir.SelectedIndex = 0;
            nudPageSize.Value = int.TryParse(ConfigurationManager.AppSettings["DefaultPageSize"], out var sz) ? sz : 20;

            btnReload.Click += async (s, e) => await ReloadAsync();
            btnPrev.Click += async (s, e) => { if (_pageIndex > 0) { _pageIndex--; await ReloadAsync(); } };
            btnNext.Click += async (s, e) => { if ((_pageIndex + 1) * (int)nudPageSize.Value < _totalCount) { _pageIndex++; await ReloadAsync(); } };
            this.Load += async (s, e) => await ReloadAsync();

            btnAdd.Click += async (s, e) => await AddAsync();
            btnEdit.Click += async (s, e) => await EditAsync();
            btnDelete.Click += async (s, e) => await DeleteAsync();
        }

        private async Task ReloadAsync()
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                var pageSize = (int)nudPageSize.Value;
                var pr = await _repo.GetPagedAsync(conn, _pageIndex, pageSize, cboSort.Text, cboDir.Text, txtKeyword.Text ?? string.Empty);
                _totalCount = pr.TotalCount;
                bindingSource.DataSource = new BindingList<LichGiaoHang>(pr.Items);
                grid.DataSource = bindingSource;
                UpdatePageLabel(pageSize);
            }
        }

        private void UpdatePageLabel(int pageSize)
        {
            var totalPages = (int)Math.Ceiling((_totalCount * 1.0) / pageSize);
            lblPage.Text = $"{_pageIndex + 1}/{(totalPages == 0 ? 1 : totalPages)}";
        }

        private LichGiaoHang GetSelectedOrNull()
        {
            if (grid.CurrentRow?.DataBoundItem is LichGiaoHang e) return e;
            return null;
        }

        // Simple input dialog for demo; in real app, create a detail form
        private bool PromptForEdit(LichGiaoHang e, bool isInsert)
        {
            using (var dlg = new LichGiaoHangDetailForm(e, isInsert))
            {
                return dlg.ShowDialog(this) == DialogResult.OK;
            }

            //using (var dlg = new Form())
            //{
            //    dlg.Text = isInsert ? "Thêm lịch giao hàng" : "Sửa lịch giao hàng";
            //    dlg.Width = 500; dlg.Height = 350;
            //    var lbl1 = new Label { Left = 10, Top = 15, Text = "SI" };
            //    var txt1 = new TextBox { Left = 120, Top = 10, Width = 320, Text = e.SI };
            //    var lbl2 = new Label { Left = 10, Top = 45, Text = "BookingNumber" };
            //    var txt2 = new TextBox { Left = 120, Top = 40, Width = 320, Text = e.BookingNumber };
            //    var lbl3 = new Label { Left = 10, Top = 75, Text = "SoLuongXuat" };
            //    var num3 = new NumericUpDown { Left = 120, Top = 70, Width = 120, DecimalPlaces = 2, Maximum = 1000000 };
            //    if (e.SoLuongXuat.HasValue) num3.Value = (decimal)e.SoLuongXuat.Value;
            //    var lbl4 = new Label { Left = 10, Top = 105, Text = "GiaTriUSD" };
            //    var num4 = new NumericUpDown { Left = 120, Top = 100, Width = 120, DecimalPlaces = 2, Maximum = 1000000000 };
            //    if (e.GiaTriUSD.HasValue) num4.Value = (decimal)e.GiaTriUSD.Value;
            //    var btnOk = new Button { Left = 280, Top = 250, Width = 75, Text = "OK", DialogResult = DialogResult.OK };
            //    var btnCancel = new Button { Left = 365, Top = 250, Width = 75, Text = "Hủy", DialogResult = DialogResult.Cancel };
            //    dlg.Controls.AddRange(new Control[] { lbl1, txt1, lbl2, txt2, lbl3, num3, lbl4, num4, btnOk, btnCancel });
            //    dlg.AcceptButton = btnOk; dlg.CancelButton = btnCancel;
            //    if (dlg.ShowDialog(this) == DialogResult.OK)
            //    {
            //        e.SI = txt1.Text;
            //        e.BookingNumber = txt2.Text;
            //        e.SoLuongXuat = (double)num3.Value;
            //        e.GiaTriUSD = (double)num4.Value;
            //        return true;
            //    }
            //    return false;
            //}
        }

        private async Task AddAsync()
        {
            var e = new LichGiaoHang { CreatedBy = Environment.UserName };
            if (!PromptForEdit(e, true)) return;

            await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
            {
                await _repo.InsertAsync(conn, e, tx);
            });
            await ReloadAsync();
        }

        private async Task EditAsync()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;
            var clone = new LichGiaoHang
            {
                ID = sel.ID,
                SI = sel.SI,
                BookingNumber = sel.BookingNumber,
                SoLuongXuat = sel.SoLuongXuat,
                GiaTriUSD = sel.GiaTriUSD,
                GiaTriVND = sel.GiaTriVND,
                IDHopDong = sel.IDHopDong,
                NgayDongHangDuKien = sel.NgayDongHangDuKien,
                NgayDongHang = sel.NgayDongHang,
                NgayTauChay = sel.NgayTauChay,
                NgayGioCatMangSIVGM = sel.NgayGioCatMangSIVGM,
                NgayGioCatMangTaiCang = sel.NgayGioCatMangTaiCang,
                RowVersionNo = sel.RowVersionNo,
                ModifiedBy = Environment.UserName
            };
            if (!PromptForEdit(clone, false)) return;

            try
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    await _repo.UpdateAsync(conn, clone, tx);
                });
            }
            catch (System.InvalidOperationException)
            {
                MessageBox.Show(this, "Bản ghi đã bị thay đổi bởi người khác (concurrency). Vui lòng tải lại.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            await ReloadAsync();
        }

        private async Task DeleteAsync()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;
            if (MessageBox.Show(this, "Xác nhận xóa mềm bản ghi này?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    await _repo.SoftDeleteAsync(conn, sel.ID, sel.RowVersionNo, Environment.UserName, tx);
                });
            }
            catch (System.InvalidOperationException)
            {
                MessageBox.Show(this, "Bản ghi đã bị thay đổi hoặc xóa (concurrency).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            await ReloadAsync();
        }
        
    }
}
