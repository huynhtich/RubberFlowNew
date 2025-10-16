using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RflCrud.Data;
using RflCrud.Models;
using RflCrud.Repositories;


namespace RflCrud.Forms
{
    public partial class HopDongForm : Form
    {
        private readonly HopDongRepository _repo = new HopDongRepository();
        private readonly LookupRepository _lookup = new LookupRepository();

        private enum EditMode { None, Insert, Edit }
        private EditMode _mode = EditMode.None;
        private HopDong _current;

        private BindingList<HopDong> _list = new BindingList<HopDong>();
        private BindingList<DanhMucKhachHang> _khach = new BindingList<DanhMucKhachHang>();
        private BindingList<DanhMucSanPham> _sanpham = new BindingList<DanhMucSanPham>();

        public HopDongForm()
        {
            InitializeComponent();

            // Lưới
            grid.Columns.Clear();
            grid.AutoGenerateColumns = false;
            grid.DataError += (s, e) => { e.ThrowException = false; };

            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoHopDong", HeaderText = "Số HĐ", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayHD", HeaderText = "Ngày HĐ" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IDKhachHang", HeaderText = "Khách hàng" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IDSanPham", HeaderText = "Sản phẩm" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuong", HeaderText = "SL" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn giá" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GiaTri", HeaderText = "Giá trị" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGianGiaoHang", HeaderText = "TG giao từ" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGianGiaoHangDenNgay", HeaderText = "TG giao đến" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PhuongThucGiaoHang", HeaderText = "PTGH" });

            // Hiển thị tên KH/SP trong CellFormatting
            grid.CellFormatting += (s, e) =>
            {
                if (grid.Columns[e.ColumnIndex].DataPropertyName == "IDKhachHang" && e.Value is int idkh)
                {
                    e.Value = _khach.FirstOrDefault(x => x.ID == idkh)?.Tenkh ?? "";
                    e.FormattingApplied = true;
                }
                if (grid.Columns[e.ColumnIndex].DataPropertyName == "IDSanPham" && e.Value is int idsp)
                {
                    e.Value = _sanpham.FirstOrDefault(x => x.ID == idsp)?.TenSanPham ?? "";
                    e.FormattingApplied = true;
                }
            };

            // Sự kiện
            Load += async (s, e) => await InitAsync();
            btnReload.Click += async (s, e) => await ReloadAsync();

            grid.SelectionChanged += (s, e) => { if (_mode == EditMode.None) LoadDetailFromSelected(); };

            btnNew.Click += (s, e) => EnterInsertMode();
            btnEdit.Click += (s, e) => EnterEditMode();
            btnSave.Click += async (s, e) => await SaveAsync();
            btnCancel.Click += (s, e) => CancelEdit();
            btnDelete.Click += async (s, e) => await DeleteAsync();

            // Tự động tính giá trị = SL * Đơn giá khi đang sửa/nhập
            numSoLuong.ValueChanged += (s, e) => RecalcGiaTri();
            numDonGia.ValueChanged += (s, e) => RecalcGiaTri();

            UpdateUiState();
        }

        private async Task InitAsync()
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                _khach = new BindingList<DanhMucKhachHang>((await _lookup.GetKhachHangAsync(conn)));
                _sanpham = new BindingList<DanhMucSanPham>((await _lookup.GetSanPhamAsync(conn)));
            }

            cboKhachHang.DataSource = _khach;
            cboKhachHang.DisplayMember = "Tenkh";
            cboKhachHang.ValueMember = "ID";

            cboSanPham.DataSource = _sanpham;
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "ID";

            await ReloadAsync();
        }

        private async Task ReloadAsync()
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                _list = new BindingList<HopDong>(await _repo.GetAllAsync(conn, txtKw.Text ?? string.Empty));
                bindingSource.DataSource = _list;
                grid.DataSource = bindingSource;
            }
            if (_mode == EditMode.None) LoadDetailFromSelected();
        }

        private HopDong GetSelectedOrNull()
        {
            return grid.CurrentRow?.DataBoundItem as HopDong;
        }

        private void LoadDetailFromSelected()
        {
            var sel = GetSelectedOrNull();
            if (sel == null)
            {
                ClearDetail();
                _current = null;
                return;
            }

            _current = Clone(sel);
            txtSoHD.Text = _current.SoHopDong;
            SetNullable(dpNgayHD, _current.NgayHD);
            SafeSelect(cboKhachHang, _current.IDKhachHang);
            SafeSelect(cboSanPham, _current.IDSanPham);
            txtQuiCach.Text = _current.QuiCachDongGoi;
            numSoLuong.Value = (decimal)(_current.SoLuong ?? 0);
            numDonGia.Value = (decimal)(_current.DonGia ?? 0);
            numGiaTri.Value = (decimal)(_current.GiaTri ?? 0);
            SetNullable(dpThoiGianGiao, _current.ThoiGianGiaoHang);
            SetNullable(dpThoiGianGiaoDenNgay, _current.ThoiGianGiaoHangDenNgay);
            txtPTGH.Text = _current.PhuongThucGiaoHang;

            UpdateUiState();
        }

        private void ClearDetail()
        {
            txtSoHD.Text = "";
            SetNullable(dpNgayHD, null);
            SafeSelect(cboKhachHang, null);
            SafeSelect(cboSanPham, null);
            txtQuiCach.Text = "";
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            numGiaTri.Value = 0;
            SetNullable(dpThoiGianGiao, null);
            SetNullable(dpThoiGianGiaoDenNgay, null);
            txtPTGH.Text = "";
        }

        private HopDong Clone(HopDong h) => new HopDong
        {
            ID = h.ID,
            SoHopDong = h.SoHopDong,
            NgayHD = h.NgayHD,
            IDKhachHang = h.IDKhachHang,
            IDSanPham = h.IDSanPham,
            QuiCachDongGoi = h.QuiCachDongGoi,
            SoLuong = h.SoLuong,
            DonGia = h.DonGia,
            GiaTri = h.GiaTri,
            ThoiGianGiaoHang = h.ThoiGianGiaoHang,
            ThoiGianGiaoHangDenNgay = h.ThoiGianGiaoHangDenNgay,
            PhuongThucGiaoHang = h.PhuongThucGiaoHang
        };

        private void EnterInsertMode()
        {
            _mode = EditMode.Insert;
            _current = new HopDong();
            ClearDetail();
            txtSoHD.Focus();
            UpdateUiState();
        }

        private void EnterEditMode()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;

            _mode = EditMode.Edit;
            _current = Clone(sel);
            LoadDetailFromSelected(); // nạp lại vào controls
            txtSoHD.Focus();
            UpdateUiState();
        }

        private void CancelEdit()
        {
            _mode = EditMode.None;
            errorProvider1.Clear();
            LoadDetailFromSelected();
            UpdateUiState();
        }

        private void UpdateUiState()
        {
            bool editing = _mode != EditMode.None;

            grid.Enabled = !editing;
            txtKw.Enabled = !editing;
            btnReload.Enabled = !editing;

            txtSoHD.ReadOnly = !editing;
            dpNgayHD.Enabled = editing;
            cboKhachHang.Enabled = editing;
            cboSanPham.Enabled = editing;
            txtQuiCach.ReadOnly = !editing;
            numSoLuong.Enabled = editing;
            numDonGia.Enabled = editing;
            numGiaTri.Enabled = editing; // cho phép override thủ công nếu cần
            dpThoiGianGiao.Enabled = editing;
            dpThoiGianGiaoDenNgay.Enabled = editing;
            txtPTGH.ReadOnly = !editing;

            btnNew.Enabled = !editing;
            btnEdit.Enabled = !editing && GetSelectedOrNull() != null;
            btnDelete.Enabled = !editing && GetSelectedOrNull() != null;

            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;

            this.AcceptButton = editing ? btnSave : null;
            this.CancelButton = editing ? btnCancel : null;
        }

        private bool ValidateDetail()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtSoHD.Text))
            {
                errorProvider1.SetError(txtSoHD, "Bắt buộc nhập Số HĐ.");
                ok = false;
            }
            if (cboKhachHang.SelectedValue == null)
            {
                errorProvider1.SetError(cboKhachHang, "Chọn Khách hàng.");
                ok = false;
            }
            if (cboSanPham.SelectedValue == null)
            {
                errorProvider1.SetError(cboSanPham, "Chọn Sản phẩm.");
                ok = false;
            }
            if (numSoLuong.Value < 0)
            {
                errorProvider1.SetError(numSoLuong, "Số lượng không âm.");
                ok = false;
            }
            if (numDonGia.Value < 0)
            {
                errorProvider1.SetError(numDonGia, "Đơn giá không âm.");
                ok = false;
            }
            if (numGiaTri.Value < 0)
            {
                errorProvider1.SetError(numGiaTri, "Giá trị không âm.");
                ok = false;
            }
            return ok;
        }

        private void ReadDetailToCurrent()
        {
            if (_current == null) _current = new HopDong();
            _current.SoHopDong = txtSoHD.Text?.Trim();
            _current.NgayHD = GetNullable(dpNgayHD);
            _current.IDKhachHang = (int?)cboKhachHang.SelectedValue;
            _current.IDSanPham = (int?)cboSanPham.SelectedValue;
            _current.QuiCachDongGoi = txtQuiCach.Text?.Trim();
            _current.SoLuong = (double)numSoLuong.Value;
            _current.DonGia = (double)numDonGia.Value;
            _current.GiaTri = (double)numGiaTri.Value;
            _current.ThoiGianGiaoHang = GetNullable(dpThoiGianGiao);
            _current.ThoiGianGiaoHangDenNgay = GetNullable(dpThoiGianGiaoDenNgay);
            _current.PhuongThucGiaoHang = txtPTGH.Text?.Trim();
        }

        private async Task SaveAsync()
        {
            if (_mode == EditMode.None) return;
            if (!ValidateDetail()) return;

            ReadDetailToCurrent();

            if (_mode == EditMode.Insert)
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    await _repo.InsertAsync(conn, _current, tx); // QuerySingleAsync<int>
                });
            }
            else if (_mode == EditMode.Edit)
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    await _repo.UpdateAsync(conn, _current, tx); // QuerySingleAsync<HopDong>
                });
            }

            _mode = EditMode.None;
            await ReloadAsync();
            UpdateUiState();
        }

        private async Task DeleteAsync()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;

            if (MessageBox.Show(this, "Xóa hợp đồng đã chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
            {
                await _repo.DeleteAsync(conn, sel.ID, tx); // QuerySingleAsync<int>
            });

            _mode = EditMode.None;
            await ReloadAsync();
            UpdateUiState();
        }

        // Helpers
        private void RecalcGiaTri()
        {
            if (_mode == EditMode.None) return;
            var gt = numSoLuong.Value * numDonGia.Value;
            try
            {
                numGiaTri.Value = gt > numGiaTri.Maximum ? numGiaTri.Maximum : gt;
            }
            catch { /* tránh overflow hiếm gặp */ }
        }

        private void SetNullable(DateTimePicker dp, DateTime? val)
        {
            if (val.HasValue) { dp.Value = val.Value; dp.Checked = true; }
            else { dp.Value = DateTime.Now; dp.Checked = false; }
        }
        private DateTime? GetNullable(DateTimePicker dp) => dp.Checked ? (DateTime?)dp.Value : null;

        private void SafeSelect(ComboBox cbo, int? id)
        {
            if (id.HasValue)
            {
                try { cbo.SelectedValue = id.Value; }
                catch { cbo.SelectedIndex = -1; }
            }
            else cbo.SelectedIndex = -1;
        }

        private void grid_DoubleClick(object sender, EventArgs e)
        {
            if (grid.CurrentRow != null)
            {

                int idxRow = this.grid.CurrentRow.Index;

                var info = new HopDong
                {
                    ID = int.Parse(grid.CurrentRow.Cells[0].Value.ToString()),
                };

                LichGiaoHangDetailForm frm = Application.OpenForms["LichGiaoHangDetailForm"] as LichGiaoHangDetailForm;
                //frm.SoHopDongSelect = grid.CurrentRow.Cells[0].Value.ToString();
                frm.ApplyContract(info);
                this.Close();

            }
        }


    }
}
