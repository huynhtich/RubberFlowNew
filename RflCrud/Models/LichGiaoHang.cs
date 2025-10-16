using System;

namespace RflCrud.Models
{
    public class LichGiaoHang
    {
        public int ID { get; set; }
        public string SI { get; set; }
        public string SoHopDong { get; set; }
        public string Tenkh { get; set; }
        public string Masp { get; set; }
        public string Tensanpham { get; set; }
        public DateTime? NgayDongHangDuKien { get; set; }
        public int? IDHopDong { get; set; }
        //public string Tem { get; set; }
        public string BookingNumber { get; set; }
        public DateTime? NgayGioCatMangSIVGM { get; set; }
        public DateTime? NgayGioCatMangTaiCang { get; set; }
        public DateTime? NgayTauChay { get; set; }
        public string CangDich { get; set; }
        public string ThiTruong { get; set; }
        public double? SoLuongXuat { get; set; }
        public DateTime? NgayDongHang { get; set; }
        public string KhoDongHang { get; set; }
        public double? GiaTriVND { get; set; }
        public double? GiaTriUSD { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public string SoToKhai { get; set; }
        public string InvoiceNumber { get; set; }
        public double? Tiencoc { get; set; }
        public double? Tienconlai { get; set; }
        public string NganHang { get; set; }
        public string MaVanChuyen { get; set; }
        public DateTime? NgayTienVe { get; set; }
        public string NguoiBan { get; set; }
        public string Complaint { get; set; }
        public DateTime? NgayTiepNhan { get; set; }
        public string NguoiTiepNhan { get; set; }
        public string NguyenNhan { get; set; }
        public string PhuongAnXuLy { get; set; }
        public string BoPhanXuLy { get; set; }
        public string PhuongAnKhacPhuc { get; set; }
        public string KetQua { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public string DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
        public byte[] RowVersionNo { get; set; }
        public double? SoLuong { get; set; }
        public double? DonGia { get; set; }
        public double? ThanhTien { get; set; }
        public string GhiChu { get; set; }
        public string SoXe { get; set; }
        public string ContSeal { get; set; }
    }
}
