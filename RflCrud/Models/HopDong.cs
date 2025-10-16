using System;

namespace RflCrud.Models
{
    public class HopDong
    {
        public int ID { get; set; }
        public string SoHopDong { get; set; }
        public DateTime? NgayHD { get; set; }
        public int? IDKhachHang { get; set; }
        public int? IDSanPham { get; set; }
        public string QuiCachDongGoi { get; set; }
        public double? SoLuong { get; set; }
        public double? DonGia { get; set; }
        public double? GiaTri { get; set; }
        public DateTime? ThoiGianGiaoHang { get; set; }
        public DateTime? ThoiGianGiaoHangDenNgay { get; set; }
        public string PhuongThucGiaoHang { get; set; }
    }
}
