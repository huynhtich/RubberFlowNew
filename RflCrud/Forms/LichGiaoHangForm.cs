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
using System.Collections.Generic;
using System.Linq;
using RflCrud.Utils;
using RflCrud.Security;
using RflCrud.Service;

namespace RflCrud.Forms
{
    public partial class LichGiaoHangForm : Form
    {

        private readonly string _currentRole;
        private FormMode _formmode;

        private int _pageIndex = 0;
        private int _totalCount = 0;
        private readonly LichGiaoHangRepository _repo = new LichGiaoHangRepository();
        private readonly LookupRepository _lookupRepo = new LookupRepository();
        private readonly AdminRepository _adminRepo = new AdminRepository();

        private readonly LichGiaoHangService _lichGiaoHangService;

        private List<DanhMucKhachHang> _khach;
        private List<DanhMucSanPham> _sanpham;
        private List<HopDong> _hopdong;

        private Dictionary<Control, string> errs = new Dictionary<Control, string>();

        //private enum EditMode { None, Insert, Edit }
        //private EditMode _mode = EditMode.None;
        private LichGiaoHang _current;

        private NumericUpDown nudPageSize = new NumericUpDown();

        User user;
        public LichGiaoHangForm()
        {
            InitializeComponent();

            var histRepo = new UpdateHistoryRepository(true);

            _lichGiaoHangService = new LichGiaoHangService(_repo, histRepo);

            user = Session.Current.User;
            var userRoles = _adminRepo.GetUserRoleNames(user.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var roleName in userRoles)
            {
                _currentRole = roleName;
            }
            _currentRole = _currentRole??"Admin"; //"Staff";//

            _formmode = FormMode.None;

            #region FORMATGRID
            // Không tự sinh cột – tránh bind byte[] RowVersionNo thành ảnh
            gridLichHang.AutoGenerateColumns = false;
            gridLichHang.Columns.Clear();
            gridLichHang.EnableHeadersVisualStyles = false;
            gridLichHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkBlue;
            gridLichHang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 0, Visible = false });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayDongHangDuKien", HeaderText = "Ngày dự kiến đóng hàng", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SI", HeaderText = "SI" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoHopDong", HeaderText = "Số hợp đồng" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tenkh", HeaderText = "Tên KH", Width = 120 });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tensanpham", HeaderText = "Tên SP", Width = 80 });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BookingNumber", HeaderText = "Booking" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuong", HeaderText = "Số lượng" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ghichu", HeaderText = "Ghi chú" });

            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayGioCatMangSIVGM", HeaderText = "Cắt máng SI/ VGM", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayGioCatMangTaiCang", HeaderText = "Cắt máng tại cảng", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayTauChay", HeaderText = "Ngày tàu chạy/Giao hàng", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CangDich", HeaderText = "Cảng đích", Width = 100 });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThiTruong", HeaderText = "Thị trường", Width = 100 });

            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuongXuat", HeaderText = "SL Xuất" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayDongHang", HeaderText = "Ngày đóng hàng", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KhoDongHang", HeaderText = "Kho đóng hàng", Width = 100 });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoXe", HeaderText = "Số xe", Width = 80 });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ContSeal", HeaderText = "Cont/Seal", Width = 100 });

            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GiaTriVND", HeaderText = "Giá trị VND" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GiaTriUSD", HeaderText = "Giá trị USD" });

            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PhuongThucThanhToan", HeaderText = "Ph.thức t.toán", Width = 100 });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoToKhai", HeaderText = "Số tờ khai", Width = 100 });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "InvoiceNumber", HeaderText = "Số Invoice", Width = 100 });

            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tiencoc", HeaderText = "Tiền cọc" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tienconlai", HeaderText = "Tiền còn lại" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NganHang", HeaderText = "Ngân hàng" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaVanChuyen", HeaderText = "Số DHL/FED/UPS" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayTienVe", HeaderText = "Ngày tiền về", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NguoiBan", HeaderText = "Người bán" });

            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Complaint", HeaderText = "Complaint" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayTiepNhan", HeaderText = "Ngày tiếp nhận", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NguyenNhan", HeaderText = "Nguyên nhân" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PhuongAnXuLy", HeaderText = "P/án xử lý" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BoPhanXuLy", HeaderText = "Bộ phận xử lý" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PhuongAnKhacPhuc", HeaderText = "Khắc phục" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KetQua", HeaderText = "Kết quả" });
            gridLichHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CreatedOn", HeaderText = "Tạo lúc" });


            // Tránh hiện hộp thoại DataError mặc định
            gridLichHang.DataError += (s, e) => { e.ThrowException = false; };

            #endregion

            //cboSort.SelectedIndex = 0;
            //cboDir.SelectedIndex = 0;
            nudPageSize.Value = int.TryParse(ConfigurationManager.AppSettings["DefaultPageSize"], out var sz) ? sz : 20;

            btnNap.Click += async (s, e) => await ReloadAsync();
            //btnPrev.Click += async (s, e) => { if (_pageIndex > 0) { _pageIndex--; await ReloadAsync(); } };
            //btnNext.Click += async (s, e) => { if ((_pageIndex + 1) * (int)nudPageSize.Value < _totalCount) { _pageIndex++; await ReloadAsync(); } };
            this.Load += async (s, e) => await ReloadAsync();

            gridLichHang.SelectionChanged += (s, e) => { if (_formmode == FormMode.None) LoadDetailFromSelected(); };

            //this.cboKhachhang.SelectedIndexChanged += (s, e) => ReloadHopDongCombo();
            //this.cboSanpham.SelectedIndexChanged += (s, e) => ReloadHopDongCombo();
            this.cboHopDong.SelectedIndexChanged += (s, e) => ReloadHopDongCombo();

            btnThem.Click += (s, e) => EnterInsertMode();
            btnSua.Click += (s, e) => EnterEditMode();
            btnLuu.Click += async (s, e) => await SaveAsync();
            btnHuy.Click += (s, e) => CancelEdit();
            btnNhapSoHopDong.Click += (s, e) => AddHopDong();
            btnXoa.Click += async (s, e) => await DeleteAsync();

            ApplyAcl();
        }

        private void ApplyAcl()
        {
            AclService.ApplyAcl(this, _currentRole, _formmode);
        }

        private async Task ReloadAsync()
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                _khach = await _lookupRepo.GetKhachHangAsync(conn);
                _sanpham = await _lookupRepo.GetSanPhamAsync(conn);
                _hopdong = await _lookupRepo.GetHopDongAsync(conn);
            }

            cboKhachhang.DataSource = _khach;
            cboKhachhang.DisplayMember = "Tenkh";
            cboKhachhang.ValueMember = "ID";

            cboSanpham.DataSource = _sanpham;
            cboSanpham.DisplayMember = "TenSanPham";
            cboSanpham.ValueMember = "ID";

            cboHopDong.DataSource = _hopdong;
            cboHopDong.DisplayMember = "SoHopDong";
            cboHopDong.ValueMember = "ID";

            //ReloadHopDongCombo();

            using (var conn = SqlConnectionFactory.Create())
            {
                var pageSize = (int)nudPageSize.Value;
                //var pr = await _repo.GetPagedAsync(conn, _pageIndex, pageSize, cboSort.Text, cboDir.Text, txtKeyword.Text ?? string.Empty);
                var pr = await _repo.GetPagedAsync(conn, _pageIndex, pageSize, "ID", "ASC", string.Empty);
                _totalCount = pr.TotalCount;
                bindingSource.DataSource = new BindingList<LichGiaoHang>(pr.Items);
                gridLichHang.DataSource = bindingSource;
                UpdatePageLabel(pageSize);
            }

            //Tô màu grid
            foreach (DataGridViewRow row in gridLichHang.Rows)
            {
                for(int i = 1; i<=5; i++)
                {
                    var cell = row.Cells[i]; // hoặc chỉ số cột
                    cell.Style.BackColor = Color.LightYellow;
                    cell.Style.SelectionBackColor = Color.DarkRed;
                }
                for (int i = 6; i <= 12; i++)
                {
                    var cell = row.Cells[i]; // hoặc chỉ số cột
                    cell.Style.BackColor = Color.LightSkyBlue;
                    cell.Style.SelectionBackColor = Color.DarkBlue;
                }
            }

        }

        private void UpdatePageLabel(int pageSize)
        {
            var totalPages = (int)Math.Ceiling((_totalCount * 1.0) / pageSize);
            //lblPage.Text = $"{_pageIndex + 1}/{(totalPages == 0 ? 1 : totalPages)}";
        }

        private LichGiaoHang GetSelectedOrNull()
        {
            if (gridLichHang.CurrentRow?.DataBoundItem is LichGiaoHang e) return e;
            return null;
        }

        // Simple input dialog for demo; in real app, create a detail form
        private bool PromptForEdit(LichGiaoHang e, bool isInsert)
        {
            using (var dlg = new LichGiaoHangDetailForm(e, isInsert))
            {
                return dlg.ShowDialog(this) == DialogResult.OK;
            }
           
        }
        private async Task SaveAsync()
        {
            if (_formmode == FormMode.None) return;
            ///if (!ValidateDetail()) return;
            ///

            //if (!FormValidator.ValidateAclInputs(this, _currentRole, errorProvider1, out errs))
            //{
            //    // Có lỗi -> dừng lưu
            //    return;
            //}

            if(!ValidateTabControl())
            {
                return;
            }

            ReadDetailToCurrent();

            if (_formmode == FormMode.Insert)
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    await _repo.InsertAsync(conn, _current, tx); // QuerySingleAsync<int>
                });
            }
            else if (_formmode == FormMode.Edit)
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    //await _repo.UpdateAsync(conn, _current, tx); // QuerySingleAsync<HopDong>

                    await _lichGiaoHangService.SaveAsync(conn, _current, _currentRole, user.Id, tx);

                });
            }

            _formmode = FormMode.None;
            await ReloadAsync();

            ApplyAcl();
            UpdateUiState();
        }

        private bool ValidateTabControl()
        {
            // 1) Validate tại thời điểm bấm lưu
            Dictionary<Control, string> currentErrors;
            FormValidator.ValidateAclInputs(this, _currentRole, errorProvider1, out currentErrors);

            // 2) Đảm bảo errs đã khởi tạo
            if (errs == null)
                errs = new Dictionary<Control, string>();

            // 3) Add/Update lỗi mới vào errs
            foreach (var kv in currentErrors)
            {
                errs[kv.Key] = kv.Value; // có thì cập nhật, chưa có thì thêm
            }

            // 4) Loại bỏ các lỗi đã được sửa (không còn trong currentErrors và ErrorProvider rỗng)
            //    Lưu ý: dùng ToList() để tránh "collection modified" khi Remove trong foreach
            foreach (var ctrl in errs.Keys.ToList())
            {
                if (!currentErrors.ContainsKey(ctrl))
                {
                    var msg = errorProvider1?.GetError(ctrl);
                    if (string.IsNullOrEmpty(msg))
                    {
                        errs.Remove(ctrl);
                    }
                }
            }

            // 5) Nếu vẫn còn lỗi -> dừng lưu
            if (errs.Count > 0)
            {
                // focus vào control đầu tiên đang hiển thị (nếu có)
                var first = errs.Keys.FirstOrDefault(c => c != null && c.Visible && c.CanFocus);
                if (first != null) first.Focus();

                // Có lỗi -> dừng lưu
                return false;
            }
            return true;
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

            //Thông tin cơ bản
            txtSoSI.Text = _current.SI;
            
            int idsp = _hopdong.FirstOrDefault(x => x.ID == _current.IDHopDong)?.IDSanPham ?? 0;
            SafeSelect(cboSanpham, idsp);
            int idkh = _hopdong.FirstOrDefault(x => x.ID == _current.IDHopDong)?.IDKhachHang ?? 0;
            SafeSelect(cboKhachhang, idkh);
            SafeSelect(cboHopDong, _current.IDHopDong);
            txtSoLuongSI.Text = _current.SoLuong.ToString();
            txtGhichu.Text = _current.GhiChu;

            //Lịch tàu chạy
            txtSoBooking.Text = _current.BookingNumber;
            SetNullable(dpNgayGioCatMangSIVGM, _current.NgayGioCatMangSIVGM);
            SetNullable(dpNgayGioCatMangTaiCang, _current.NgayGioCatMangTaiCang);
            SetNullable(dpNgayTauChay, _current.NgayTauChay);
            //cboCangDich.SelectedValue = _current.CangDich;
            txtCangDich.Text = _current.CangDich;
            txtThiTruong.Text = _current.ThiTruong;

            //Xuất hàng
            txtSoLuongXuat.Text = _current.SoLuongXuat.ToString();
            SetNullable(dpNgayDongHangDuKien, _current.NgayDongHangDuKien);
            SetNullable(dpNgayDongHang, _current.NgayDongHang);
            cboKhoDongHang.Text = _current.KhoDongHang;

            txtSoXe.Text = _current.SoXe;
            txtContSeal.Text = _current.ContSeal;
            txtGiaTriVND.Text = _current.GiaTriVND.ToString();
            txtGiaTriUSD.Text = _current.GiaTriUSD.ToString();

            //Thanh toán
            cboPhuongthucthanhtoan.Text = _current.PhuongThucThanhToan;
            txtSoToKhai.Text = _current.SoToKhai;
            txtInvoiceNumber.Text = _current.InvoiceNumber;
            txtTiencoc.Text = _current.Tiencoc.ToString();
            txtTienconlai.Text = _current.Tienconlai.ToString();
            cboNganhang.Text = _current.NganHang;
            txtMavanchuyen.Text = _current.MaVanChuyen;
            SetNullable(dpNgaytienve, _current.NgayTienVe);
            cboNguoiban.Text = _current.NguoiBan;
            txtSoLuong.Text = _current.SoLuong.ToString();
            txtDonGia.Text = _current.DonGia.ToString();
            txtThanhTien.Text = _current.ThanhTien.ToString();

            //Complant
            txtComplant.Text = _current.Complaint;
            SetNullable(dpNgayTiepNhan, _current.NgayTiepNhan);
            txtNguoiTiepNhan.Text = _current.NguoiTiepNhan;
            txtNguyenNhan.Text = _current.NguyenNhan;
            txtPhuongAnXuLy.Text = _current.PhuongAnXuLy;
            txtBoPhanXuLy.Text = _current.BoPhanXuLy;
            txtPhuongAnKhacPhuc.Text = _current.PhuongAnKhacPhuc;
            txtKetQua.Text = _current.KetQua;

            UpdateUiState();
        }

        
        private void ReadDetailToCurrent()
        {
            if (_current == null) _current = new LichGiaoHang();
            var allowed = AclService.GetAllowedTags(_currentRole);

            // Thông tin cơ bản
            if (IsAllowed(txtSoSI, allowed)) _current.SI = txtSoSI.Text?.Trim();
            if (IsAllowed(cboHopDong, allowed)) _current.IDHopDong = GetIntNullableFromCombo(cboHopDong);
            if (IsAllowed(txtSoLuongSI, allowed))
            {
                double v;
                if (double.TryParse(txtSoLuongSI.Text?.Trim(), out v)) _current.SoLuong = v;
            }
            if (IsAllowed(txtGhichu, allowed)) _current.GhiChu = txtGhichu.Text?.Trim();

            // Lịch tàu chạy
            if (IsAllowed(txtSoBooking, allowed)) _current.BookingNumber = txtSoBooking.Text?.Trim();
            if (IsAllowed(dpNgayGioCatMangSIVGM, allowed)) _current.NgayGioCatMangSIVGM = GetNullable(dpNgayGioCatMangSIVGM);
            if (IsAllowed(dpNgayGioCatMangTaiCang, allowed)) _current.NgayGioCatMangTaiCang = GetNullable(dpNgayGioCatMangTaiCang);
            if (IsAllowed(dpNgayTauChay, allowed)) _current.NgayTauChay = GetNullable(dpNgayTauChay);
            if (IsAllowed(txtThiTruong, allowed)) _current.ThiTruong = txtThiTruong.Text?.Trim();
            if (IsAllowed(txtCangDich, allowed)) _current.CangDich = txtCangDich.Text?.Trim();

            // Xuất hàng
            if (IsAllowed(txtSoLuongXuat, allowed))
            {
                double v; if (double.TryParse(txtSoLuongXuat.Text?.Trim(), out v)) _current.SoLuongXuat = v;
            }
            if (IsAllowed(dpNgayDongHangDuKien, allowed)) _current.NgayDongHangDuKien = GetNullable(dpNgayDongHangDuKien);
            if (IsAllowed(dpNgayDongHang, allowed)) _current.NgayDongHang = GetNullable(dpNgayDongHang);
            if (IsAllowed(cboKhoDongHang, allowed)) _current.KhoDongHang = cboKhoDongHang.Text?.Trim();
            if (IsAllowed(txtGiaTriVND, allowed))
            {
                double v; if (double.TryParse(txtGiaTriVND.Text?.Trim(), out v)) _current.GiaTriVND = v;
            }
            if (IsAllowed(txtGiaTriUSD, allowed))
            {
                double v; if (double.TryParse(txtGiaTriUSD.Text?.Trim(), out v)) _current.GiaTriUSD = v;
            }
            if (IsAllowed(txtSoXe, allowed)) _current.SoXe = txtSoXe.Text;
            if (IsAllowed(txtContSeal, allowed)) _current.ContSeal = txtContSeal.Text;


            // Thanh toán
            if (IsAllowed(cboPhuongthucthanhtoan, allowed)) _current.PhuongThucThanhToan = cboPhuongthucthanhtoan.Text;
            if (IsAllowed(txtSoToKhai, allowed)) _current.SoToKhai = txtSoToKhai.Text;
            if (IsAllowed(txtInvoiceNumber, allowed)) _current.InvoiceNumber = txtInvoiceNumber.Text;
            if (IsAllowed(txtTiencoc, allowed))
            {
                double v; if (double.TryParse(txtTiencoc.Text?.Trim(), out v)) _current.Tiencoc = v;
            }
            if (IsAllowed(txtTienconlai, allowed))
            {
                double v; if (double.TryParse(txtTienconlai.Text?.Trim(), out v)) _current.Tienconlai = v;
            }
            if (IsAllowed(cboNganhang, allowed)) _current.NganHang = cboNganhang.Text;
            if (IsAllowed(txtMavanchuyen, allowed)) _current.MaVanChuyen = txtMavanchuyen.Text;
            if (IsAllowed(dpNgaytienve, allowed)) _current.NgayTienVe = GetNullable(dpNgaytienve);
            if (IsAllowed(cboNguoiban, allowed)) _current.NguoiBan = cboNguoiban.Text;

            //if (IsAllowed(txtSoLuong, allowed))
            //{
            //    double v; if (double.TryParse(txtSoLuong.Text?.Trim(), out v)) _current.SoLuong = v;
            //}
            if (IsAllowed(txtDonGia, allowed))
            {
                double v; if (double.TryParse(txtDonGia.Text?.Trim(), out v)) _current.DonGia = v;
            }
            if (IsAllowed(txtThanhTien, allowed))
            {
                double v; if (double.TryParse(txtThanhTien.Text?.Trim(), out v)) _current.ThanhTien = v;
            }

            //Complant
            if (IsAllowed(txtComplant, allowed)) _current.Complaint = txtComplant.Text;
            if (IsAllowed(dpNgayTiepNhan, allowed)) _current.NgayTiepNhan = GetNullable(dpNgayTiepNhan);
            if (IsAllowed(txtNguoiTiepNhan, allowed)) _current.NguoiTiepNhan = txtNguoiTiepNhan.Text;
            if (IsAllowed(txtNguyenNhan, allowed)) _current.NguyenNhan = txtNguyenNhan.Text;
            if (IsAllowed(txtPhuongAnXuLy, allowed)) _current.PhuongAnXuLy = txtPhuongAnXuLy.Text;
            if (IsAllowed(txtBoPhanXuLy, allowed)) _current.BoPhanXuLy = txtBoPhanXuLy.Text;
            if (IsAllowed(txtPhuongAnKhacPhuc, allowed)) _current.PhuongAnKhacPhuc = txtPhuongAnKhacPhuc.Text;
            if (IsAllowed(txtKetQua, allowed)) _current.KetQua   = txtKetQua.Text;

        }

        // Helpers trong Form
        private bool IsAllowed(Control ctl, HashSet<string> allowedTags)
        {
            //var tagStr = ctl.Tag as string;
            //return !string.IsNullOrWhiteSpace(tagStr) && allowedTags.Contains(tagStr);

            var tags = FormValidator.ParseTags(ctl.Tag as string);
            bool allowed = FormValidator.HasAnyAllowedTag(tags, allowedTags);
            return allowed;
        }

        private int? GetIntNullableFromCombo(ComboBox cb)
        {
            if (cb == null || cb.SelectedValue == null) return null;
            var sv = cb.SelectedValue;
            if (sv is int) return (int)sv;
            int n;
            return int.TryParse(sv.ToString(), out n) ? (int?)n : null;
        }

        private bool ValidateDetail()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtSoSI.Text))
            {
                errorProvider1.SetError(txtSoSI, "Bắt buộc nhập Số SI.");
                ok = false;
            }
            if (cboKhachhang.SelectedValue == null)
            {
                errorProvider1.SetError(cboKhachhang, "Chọn khách hàng.");
                ok = false;
            }
            if (cboSanpham.SelectedValue == null)
            {
                errorProvider1.SetError(cboSanpham, "Chọn Sản phẩm.");
                ok = false;
            }
            if (cboHopDong.SelectedValue == null)
            {
                errorProvider1.SetError(cboHopDong, "Chọn hợp đồng.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtSoLuongSI.Text))
            {
                errorProvider1.SetError(txtSoLuongSI, "Bắt buộc nhập Số SI.");
                ok = false;
            }
            
            return ok;
        }

        

        private void ReloadHopDongCombo()
        {
            //int? kh = cboKhachhang.SelectedValue as int?;
            //int? sp = cboSanpham.SelectedValue as int?;

            //var query = _hopdong.AsEnumerable();
            //if (kh.HasValue && kh.Value > 0) query = query.Where(h => (h.IDKhachHang ?? 0) == kh.Value);
            //if (sp.HasValue && sp.Value > 0) query = query.Where(h => (h.IDSanPham ?? 0) == sp.Value);

            //var list = query.Select(h => new
            //{
            //    h.ID,
            //    Display = $"{h.SoHopDong} (KH:{h.IDKhachHang?.ToString() ?? "-"}; SP:{h.IDSanPham?.ToString() ?? "-"})"
            //}).ToList();

            //cboHopDong.DataSource = list;
            //cboHopDong.DisplayMember = "Display";
            //cboHopDong.ValueMember = "ID";

            //if (Entity.IDHopDong.HasValue)
            //    cboHopDong.SelectedValue = Entity.IDHopDong.Value;

            if(cboHopDong.SelectedIndex != -1)
            {
                int? idhd = cboHopDong.SelectedValue as int?;
                int idsp = _hopdong.FirstOrDefault(x => x.ID == idhd)?.IDSanPham ?? 0;
                SafeSelect(cboSanpham, idsp);

                int idkh = _hopdong.FirstOrDefault(x => x.ID == idhd)?.IDKhachHang ?? 0;
                SafeSelect(cboKhachhang, idkh);

            }
        }

        private LichGiaoHang Clone(LichGiaoHang l) => new LichGiaoHang
        {
            ID = l.ID,
            SI = l.SI,
            SoHopDong = l.SoHopDong,
            Tenkh = l.Tenkh,
            Masp = l.Masp,
            Tensanpham = l.Tensanpham,
            NgayDongHangDuKien = l.NgayDongHangDuKien,
            IDHopDong = l.IDHopDong,
            //Tem = l.Tem,
            BookingNumber = l.BookingNumber,
            NgayGioCatMangSIVGM = l.NgayGioCatMangSIVGM,
            NgayGioCatMangTaiCang = l.NgayGioCatMangTaiCang,
            NgayTauChay = l.NgayTauChay,
            CangDich = l.CangDich,
            ThiTruong = l.ThiTruong,
            SoLuongXuat = l.SoLuongXuat,
            NgayDongHang = l.NgayDongHang,
            KhoDongHang = l.KhoDongHang,
            GiaTriVND = l.GiaTriVND,
            GiaTriUSD = l.GiaTriUSD,
            PhuongThucThanhToan = l.PhuongThucThanhToan,
            SoToKhai = l.SoToKhai,
            InvoiceNumber = l.InvoiceNumber,
            Tiencoc = l.Tiencoc,
            Tienconlai = l.Tienconlai,
            NganHang = l.NganHang,
            MaVanChuyen = l.MaVanChuyen,
            NgayTienVe = l.NgayTienVe,
            NguoiBan = l.NguoiBan,
            Complaint = l.Complaint,
            NgayTiepNhan = l.NgayTiepNhan,
            NguoiTiepNhan = l.NguoiTiepNhan,
            NguyenNhan = l.NguyenNhan,
            PhuongAnXuLy = l.PhuongAnXuLy,
            BoPhanXuLy = l.BoPhanXuLy,
            PhuongAnKhacPhuc = l.PhuongAnKhacPhuc,
            KetQua = l.KetQua,
            CreatedOn = l.CreatedOn,
            CreatedBy = l.CreatedBy,
            ModifiedOn = l.ModifiedOn,
            ModifiedBy = l.ModifiedBy,
            DeletedOn = l.DeletedOn,
            DeletedBy = l.DeletedBy,
            IsDeleted = l.IsDeleted,
            RowVersionNo = l.RowVersionNo,
            SoLuong = l.SoLuong,
            DonGia = l.DonGia,
            ThanhTien = l.ThanhTien,
            GhiChu = l.GhiChu,
            SoXe = l.SoXe,
            ContSeal = l.ContSeal

        };


        private void EnterInsertMode()
        {
            _formmode = FormMode.Insert;
            _current = new LichGiaoHang();
            ClearDetail();
            
            //_formmode = FormMode.Insert;
            ApplyAcl();
            UpdateUiState();
            cboKhachhang.Select();
            tabControlInputData.SelectedTab = tabControlInputData.TabPages["tabPageThongTinCoBan"];
            ValidateTabControl();
        }

        private void EnterEditMode()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;

            _formmode = FormMode.Edit;
            _current = Clone(sel);
            LoadDetailFromSelected(); // nạp lại vào controls
            //txtSoSI.Focus();
            //_formmode = FormMode.Edit;
            ApplyAcl();
            UpdateUiState();
            cboKhachhang.Select();
        }
        private void CancelEdit()
        {
            _formmode = FormMode.None;
            errorProvider1.Clear();
            errs.Clear();
            LoadDetailFromSelected();
            ApplyAcl();

            UpdateUiState();
        }
        private void ClearDetail()
        {
            //Thông tin SI
            SafeSelect(cboKhachhang, null);
            SafeSelect(cboSanpham, null);
            SafeSelect(cboHopDong, null);
            txtSoSI.Text = "";
            SetNullable(dpNgayDongHangDuKien, null);
            txtSoLuongSI.Text = "";
            txtGhichu.Text = "";
            
            //Lịch tàu chạy
            txtSoBooking.Text = "";
            SetNullable(dpNgayGioCatMangSIVGM, null);
            SetNullable(dpNgayGioCatMangTaiCang, null);
            SetNullable(dpNgayTauChay, null);
            txtCangDich.Text = "";
            txtThiTruong.Text = "";
            //Xuất hàng
            txtSoLuongXuat.Text = "";
            SetNullable(dpNgayDongHang, null);
            SafeSelect(cboKhoDongHang, null);
            txtSoXe.Text = "";
            txtContSeal.Text = "";
            txtGiaTriVND.Text = "";
            txtGiaTriUSD.Text = "";
            //Thanh toán
            SafeSelect(cboPhuongthucthanhtoan, null);
            txtSoToKhai.Text = "";
            txtInvoiceNumber.Text = "";
            txtTiencoc.Text = "";
            txtTienconlai.Text = "";
            SafeSelect(cboNganhang, null);
            txtMavanchuyen.Text = "";
            SetNullable(dpNgaytienve, null);
            SafeSelect(cboNguoiban, null);
            txtSoLuong.Text = "";
            txtDonGia.Text = "";
            txtThanhTien.Text = "";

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

        private void UpdateUiState()
        {
            //bool editing = _mode != EditMode.None;
            bool editing = _formmode != FormMode.None;

            gridLichHang.Enabled = !editing;
            //txtKw.Enabled = !editing;
            btnNap.Enabled = !editing;

            
            if(_currentRole == "Admin" || _currentRole == "TaoDonHang")
            {
                btnThem.Enabled = !editing;
                btnXoa.Enabled = !editing && GetSelectedOrNull() != null;
                //btnXoa.Enabled = true;
            }
            else
            {
                btnThem.Enabled = false;
                btnXoa.Enabled = false;
            }

            btnSua.Enabled = !editing && GetSelectedOrNull() != null;
            //btnXoa.Enabled = !editing && GetSelectedOrNull() != null;

            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;

            this.AcceptButton = editing ? btnLuu : null;
            this.CancelButton = editing ? btnHuy : null;

            //DisableControlsByTag(this, "SI", editing);
        }

        private void DisableControlsByTag(Control parent, string tagValue, bool editing)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl.Tag != null && ctrl.Tag.ToString() == tagValue)
                {
                    ctrl.Enabled = editing;
                }

                // Nếu control có chứa control con (Panel, GroupBox, TabPage, FlowLayoutPanel, v.v.)
                if (ctrl.HasChildren)
                {
                    DisableControlsByTag(ctrl, tagValue, editing);
                }
            }
        }

        private void AddHopDong()
        {
            HopDongForm frm = new HopDongForm();
            frm.ShowDialog();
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

        private void btnAddKhachHang_Click(object sender, EventArgs e)
        {
            DanhMucKhachHangForm frm = new DanhMucKhachHangForm();
            frm.ShowDialog();
        }

        private void btnAddSanPham_Click(object sender, EventArgs e)
        {
            DanhMucSanPhamForm frm = new DanhMucSanPhamForm();
            frm.ShowDialog();
        }

        private void tabControlInputData_Selecting(object sender, TabControlCancelEventArgs e)
        {
            // Kiểm tra nếu có lỗi
            if (errs != null && errs.Count > 0)
            {
                // Lấy danh sách lỗi còn tồn tại
                var activeErrors = errs
                    .Where(x => !string.IsNullOrEmpty(x.Value))
                    .Select(x => $"{x.Key.Name}: {x.Value}")
                    .ToList();

                if (activeErrors.Any())
                {
                    // Hiển thị thông báo
                    MessageBox.Show(
                        "Không thể chuyển tab vì còn lỗi nhập liệu:\n" + string.Join("\n", activeErrors),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    // Hủy việc chuyển tab
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void LockOtherTabs(TabControl tab)
        {
            foreach (TabPage tp in tab.TabPages)
            {
                if (tp != tab.SelectedTab)
                    tp.Enabled = false;
            }
        }

        private void UnlockAllTabs(TabControl tab)
        {
            foreach (TabPage tp in tab.TabPages)
                tp.Enabled = true;
        }


    }
}
