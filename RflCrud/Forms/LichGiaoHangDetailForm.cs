using RflCrud.Data;
using RflCrud.Models;
using RflCrud.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RflCrud.Forms
{
    public partial class LichGiaoHangDetailForm : Form
    {
        private readonly LookupRepository _lookupRepo = new LookupRepository();
        private List<DanhMucKhachHang> _khach;
        private List<DanhMucSanPham> _sanpham;
        private List<HopDong> _hopdong;

        public LichGiaoHang Entity { get; private set; }
        public bool IsInsert { get; }

        public LichGiaoHangDetailForm(LichGiaoHang entity, bool isInsert)
        {
            InitializeComponent();
            this.IsInsert = isInsert;
            this.Entity = entity ?? new LichGiaoHang();
            this.Load += async (s, e) => await InitAsync();
            this.btnSave.Click += async (s, e) => await SaveAsync();
            this.cboKhachHang.SelectedIndexChanged += (s, e) => ReloadHopDongCombo();
            this.cboSanPham.SelectedIndexChanged += (s, e) => ReloadHopDongCombo();
        }

        private async Task InitAsync()
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                _khach = await _lookupRepo.GetKhachHangAsync(conn);
                _sanpham = await _lookupRepo.GetSanPhamAsync(conn);
                _hopdong = await _lookupRepo.GetHopDongAsync(conn);
            }

            cboKhachHang.DataSource = _khach;
            cboKhachHang.DisplayMember = "Tenkh";
            cboKhachHang.ValueMember = "ID";

            cboSanPham.DataSource = _sanpham;
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "ID";

            if (Entity.IDHopDong.HasValue)
            {
                var hd = _hopdong.FirstOrDefault(x => x.ID == Entity.IDHopDong.Value);
                if (hd != null)
                {
                    cboKhachHang.SelectedValue = hd.IDKhachHang ?? 0;
                    cboSanPham.SelectedValue = hd.IDSanPham ?? 0;
                }
            }

            ReloadHopDongCombo();

            txtSI.Text = Entity.SI;
            txtBooking.Text = Entity.BookingNumber;
            if (Entity.SoLuongXuat.HasValue) numSL.Value = (decimal)Entity.SoLuongXuat.Value;
            if (Entity.GiaTriUSD.HasValue) numUSD.Value = (decimal)Entity.GiaTriUSD.Value;
            if (Entity.GiaTriVND.HasValue) numVND.Value = (decimal)Entity.GiaTriVND.Value;

            SetNullableDate(dpNgayDongHangDuKien, Entity.NgayDongHangDuKien);
            SetNullableDate(dpNgayDongHang, Entity.NgayDongHang);
            SetNullableDate(dpNgayTauChay, Entity.NgayTauChay);
            SetNullableDate(dpSIVGM, Entity.NgayGioCatMangSIVGM);
            SetNullableDate(dpTaiCang, Entity.NgayGioCatMangTaiCang);
        }

        private void ReloadHopDongCombo()
        {
            int? kh = cboKhachHang.SelectedValue as int?;
            int? sp = cboSanPham.SelectedValue as int?;

            var query = _hopdong.AsEnumerable();
            if (kh.HasValue && kh.Value > 0) query = query.Where(h => (h.IDKhachHang ?? 0) == kh.Value);
            if (sp.HasValue && sp.Value > 0) query = query.Where(h => (h.IDSanPham ?? 0) == sp.Value);

            var list = query.Select(h => new
            {
                h.ID,
                Display = $"{h.SoHopDong} (KH:{h.IDKhachHang?.ToString() ?? "-"}; SP:{h.IDSanPham?.ToString() ?? "-"})"
            }).ToList();

            cboHopDong.DataSource = list;
            cboHopDong.DisplayMember = "Display";
            cboHopDong.ValueMember = "ID";

            if (Entity.IDHopDong.HasValue)
                cboHopDong.SelectedValue = Entity.IDHopDong.Value;
        }

        private void SetNullableDate(DateTimePicker picker, DateTime? value)
        {
            if (value.HasValue)
            {
                picker.Value = value.Value;
                picker.Checked = true;
            }
            else
            {
                picker.Value = DateTime.Now;
                picker.Checked = false;
            }
        }

        private DateTime? GetNullableDate(DateTimePicker picker)
        {
            return picker.Checked ? (DateTime?)picker.Value : null;
        }

        private bool ValidateForm()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtSI.Text))
            {
                errorProvider1.SetError(txtSI, "Bắt buộc nhập SI.");
                ok = false;
            }

            if (cboHopDong.SelectedValue == null)
            {
                errorProvider1.SetError(cboHopDong, "Chọn hợp đồng.");
                ok = false;
            }

            if (numSL.Value < 0)
            {
                errorProvider1.SetError(numSL, "Số lượng không âm.");
                ok = false;
            }

            return ok;
        }

        private async Task SaveAsync()
        {
            if (!ValidateForm()) return;

            Entity.SI = txtSI.Text?.Trim();
            Entity.BookingNumber = txtBooking.Text?.Trim();
            Entity.SoLuongXuat = (double)numSL.Value;
            Entity.GiaTriUSD = (double)numUSD.Value;
            Entity.GiaTriVND = (double)numVND.Value;
            Entity.IDHopDong = (int?)cboHopDong.SelectedValue;
            Entity.NgayDongHangDuKien = GetNullableDate(dpNgayDongHangDuKien);
            Entity.NgayDongHang = GetNullableDate(dpNgayDongHang);
            Entity.NgayTauChay = GetNullableDate(dpNgayTauChay);
            Entity.NgayGioCatMangSIVGM = GetNullableDate(dpSIVGM);
            Entity.NgayGioCatMangTaiCang = GetNullableDate(dpTaiCang);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        public string SoHopDongSelect
        {
            get { return cboHopDong.SelectedValue.ToString(); }
            set { cboHopDong.SelectedValue = value;}
        }

        public void ApplyContract(HopDong info)
        {
            if (info == null) return;
            // Chọn đúng SoHopDong nếu có trong nguồn dữ liệu của combo
            cboHopDong.SelectedValue = info.ID;
        }

        private void btnChooseHopDong_Click(object sender, EventArgs e)
        {
            HopDongForm frm = new HopDongForm();
            frm.ShowDialog();
        }
    }
}
