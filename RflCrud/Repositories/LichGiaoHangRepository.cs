using System;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Dapper;
using RflCrud.Data;
using RflCrud.Models;
using RflCrud.Utils;

namespace RflCrud.Repositories
{
    public class LichGiaoHangRepository
    {
        public async Task<PagedResult<LichGiaoHang>> GetPagedAsync(
            IDbConnection conn,
            int pageIndex,
            int pageSize,
            string sortBy,
            string sortDir,
            string keyword,
            IDbTransaction tx = null)
        {
            var result = new PagedResult<LichGiaoHang> { PageIndex = pageIndex, PageSize = pageSize, Items = new List<LichGiaoHang>() };

            var col = SortHelper.Sanitize(sortBy, "ID");
            var dir = SortHelper.Direction(sortDir);

            var sb = new StringBuilder();
            sb.AppendLine(@"SELECT COUNT(1) FROM dbo.Rfl_LichGiaoHang lg WITH(NOLOCK)
                            LEFT JOIN dbo.Rfl_HopDong   hd ON lg.IDHopDong = hd.ID
                            LEFT JOIN dbo.Rfl_DanhMucKhachHang kh ON hd.IDKhachHang = kh.Id
                            LEFT JOIN dbo.Rfl_DanhMucSanPham sp ON hd.IDSanPham = sp.ID
                            WHERE lg.IsDeleted = 0 AND (@kw = '' OR lg.SI LIKE @kwLike OR lg.BookingNumber LIKE @kwLike);");
            sb.AppendLine($@"SELECT 
                             lg.ID,
                            lg.SI,
                            hd.SoHopDong,
                            kh.Tenkh,
                            sp.Masp,
                            sp.Tensanpham,
                            lg.NgayDongHangDuKien,
                            lg.IDHopDong,
                            lg.Ghichu,
                            lg.BookingNumber,
                            lg.NgayGioCatMangSIVGM,
                            lg.NgayGioCatMangTaiCang,
                            lg.NgayTauChay,
                            lg.CangDich,
                            lg.ThiTruong,
                            lg.SoLuongXuat,
                            lg.NgayDongHang,
                            lg.KhoDongHang,
                            lg.GiaTriVND,
                            lg.GiaTriUSD,
                            lg.PhuongThucThanhToan,
                            lg.SoToKhai,
                            lg.InvoiceNumber,
                            lg.Tiencoc,
                            lg.Tienconlai,
                            lg.NganHang,
                            lg.MaVanChuyen,
                            lg.NgayTienVe,
                            lg.NguoiBan,
                            lg.Complaint,
                            lg.NgayTiepNhan,
                            lg.NguoiTiepNhan,
                            lg.NguyenNhan,
                            lg.PhuongAnXuLy,
                            lg.BoPhanXuLy,
                            lg.PhuongAnKhacPhuc,
                            lg.KetQua,
                            lg.CreatedOn,
                            lg.CreatedBy,
                            lg.ModifiedOn,
                            lg.ModifiedBy,
                            lg.DeletedOn,
                            lg.DeletedBy,
                            lg.IsDeleted,
                            lg.RowVersionNo,
                            lg.SoLuong, lg.DonGia, lg.ThanhTien,
                            lg.SoXe, lg.ContSeal
                             FROM dbo.Rfl_LichGiaoHang lg WITH(NOLOCK)
                             LEFT JOIN dbo.Rfl_HopDong   hd ON lg.IDHopDong = hd.ID
                             LEFT JOIN dbo.Rfl_DanhMucKhachHang kh ON hd.IDKhachHang = kh.Id
                             LEFT JOIN dbo.Rfl_DanhMucSanPham sp ON hd.IDSanPham = sp.ID
                             WHERE lg.IsDeleted = 0 AND (@kw = '' OR lg.SI LIKE @kwLike OR lg.BookingNumber LIKE @kwLike)
                             ORDER BY {col} {dir}
                             OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;");

            var kw = keyword ?? string.Empty;
            var multi = await conn.QueryMultipleAsync(sb.ToString(), new
            {
                kw,
                kwLike = "%" + kw + "%",
                offset = pageIndex * pageSize,
                pageSize
            }, tx);

            result.TotalCount = await multi.ReadFirstAsync<int>();
            result.Items = (await multi.ReadAsync<LichGiaoHang>()).AsList();
            return result;
        }

        private class InsertResult { public int ID { get; set; } public byte[] RowVersionNo { get; set; } }

        public async Task<LichGiaoHang> InsertAsync(IDbConnection conn, LichGiaoHang e, IDbTransaction tx = null)
        {
            var sql = @"
            INSERT INTO dbo.Rfl_LichGiaoHang
            (SI, NgayDongHangDuKien, IDHopDong, BookingNumber, NgayGioCatMangSIVGM, NgayGioCatMangTaiCang, NgayTauChay,
             CangDich, ThiTruong, SoLuongXuat, NgayDongHang, KhoDongHang, GiaTriVND, GiaTriUSD, PhuongThucThanhToan, SoToKhai,
             InvoiceNumber, Tiencoc, Tienconlai, NganHang, MaVanChuyen, NgayTienVe, NguoiBan, Complaint, NgayTiepNhan, NguoiTiepNhan,
             NguyenNhan, PhuongAnXuLy, BoPhanXuLy, PhuongAnKhacPhuc, KetQua, CreatedOn, CreatedBy, SoLuong, DonGia, ThanhTien, Ghichu, SoXe, ContSeal)
            OUTPUT inserted.ID, inserted.RowVersionNo
            VALUES
            (@SI, @NgayDongHangDuKien, @IDHopDong, @BookingNumber, @NgayGioCatMangSIVGM, @NgayGioCatMangTaiCang, @NgayTauChay,
             @CangDich, @ThiTruong, @SoLuongXuat, @NgayDongHang, @KhoDongHang, @GiaTriVND, @GiaTriUSD, @PhuongThucThanhToan, @SoToKhai,
             @InvoiceNumber, @Tiencoc, @Tienconlai, @NganHang, @MaVanChuyen, @NgayTienVe, @NguoiBan, @Complaint, @NgayTiepNhan, @NguoiTiepNhan,
             @NguyenNhan, @PhuongAnXuLy, @BoPhanXuLy, @PhuongAnKhacPhuc, @KetQua, GETDATE(), @CreatedBy, @SoLuong, @DonGia, @ThanhTien, @Ghichu, @SoXe, @ContSeal);";

            var r = await conn.QuerySingleAsync<InsertResult>(sql, e, tx);
            e.ID = r.ID;
            e.RowVersionNo = r.RowVersionNo;
            return e;
        }

        public async Task<LichGiaoHang> UpdateAsync(IDbConnection conn, LichGiaoHang e, IDbTransaction tx = null)
        {
            var sql = @"
UPDATE dbo.Rfl_LichGiaoHang SET
 SI = @SI,
 NgayDongHangDuKien = @NgayDongHangDuKien,
 IDHopDong = @IDHopDong,
 BookingNumber = @BookingNumber,
 NgayGioCatMangSIVGM = @NgayGioCatMangSIVGM,
 NgayGioCatMangTaiCang = @NgayGioCatMangTaiCang,
 NgayTauChay = @NgayTauChay,
 CangDich = @CangDich,
 ThiTruong = @ThiTruong,
 SoLuongXuat = @SoLuongXuat,
 NgayDongHang = @NgayDongHang,
 KhoDongHang = @KhoDongHang,
 GiaTriVND = @GiaTriVND,
 GiaTriUSD = @GiaTriUSD,
 PhuongThucThanhToan = @PhuongThucThanhToan,
 SoToKhai = @SoToKhai,
 InvoiceNumber = @InvoiceNumber,
 Tiencoc = @Tiencoc,
 Tienconlai = @Tienconlai,
 NganHang = @NganHang,
 MaVanChuyen = @MaVanChuyen,
 NgayTienVe = @NgayTienVe,
 NguoiBan = @NguoiBan,
 Complaint = @Complaint,
 NgayTiepNhan = @NgayTiepNhan,
 NguoiTiepNhan = @NguoiTiepNhan,
 NguyenNhan = @NguyenNhan,
 PhuongAnXuLy = @PhuongAnXuLy,
 BoPhanXuLy = @BoPhanXuLy,
 PhuongAnKhacPhuc = @PhuongAnKhacPhuc,
 KetQua = @KetQua,
 SoLuong = @SoLuong,
 DonGia = @DonGia,
 Ghichu = @Ghichu,
 SoXe = @SoXe,
 ContSeal = @ContSeal,
 ThanhTien = @ThanhTien,
 ModifiedOn = GETDATE(),
 ModifiedBy = @ModifiedBy
OUTPUT inserted.RowVersionNo
WHERE ID = @ID AND RowVersionNo = @RowVersionNo;";

            var newRv = await conn.QuerySingleAsync<byte[]>(sql, e, tx);
            e.RowVersionNo = newRv;
            return e;
        }

        public async Task<byte[]> SoftDeleteAsync(IDbConnection conn, int id, byte[] rowVersion, string deletedBy, IDbTransaction tx = null)
        {
            var sql = @"
UPDATE dbo.Rfl_LichGiaoHang SET
 IsDeleted = 1,
 DeletedOn = GETDATE(),
 DeletedBy = @deletedBy
OUTPUT inserted.RowVersionNo
WHERE ID = @id AND RowVersionNo = @rowVersion;";

            var newRv = await conn.QuerySingleAsync<byte[]>(sql, new { id, rowVersion, deletedBy }, tx);
            return newRv;
        }

        public async Task<LichGiaoHang> GetByIdAsync(IDbConnection conn, int id, IDbTransaction tx = null)
        {
            var sql = "SELECT * FROM dbo.Rfl_LichGiaoHang WHERE ID = @id;";
            return await conn.QuerySingleOrDefaultAsync<LichGiaoHang>(sql, new { id }, tx);
        }
    }
}
