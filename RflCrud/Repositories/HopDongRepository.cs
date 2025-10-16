using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using RflCrud.Models;

namespace RflCrud.Repositories
{
    class HopDongRepository
    {
        public async Task<List<HopDong>> GetAllAsync(
            IDbConnection conn,
            string keyword = "",
            IDbTransaction tx = null)
        {
            var sql = @"
SELECT ID, SoHopDong, NgayHD, IDKhachHang, IDSanPham, QuiCachDongGoi, SoLuong, DonGia, GiaTri, ThoiGianGiaoHang, ThoiGianGiaoHangDenNgay, PhuongThucGiaoHang
FROM dbo.Rfl_HopDong WITH (NOLOCK)
WHERE (@kw = '' OR SoHopDong LIKE @like)
ORDER BY ISNULL(NgayHD,'1900-01-01') DESC, SoHopDong;";
            var rows = await conn.QueryAsync<HopDong>(sql, new
            {
                kw = keyword ?? string.Empty,
                like = "%" + (keyword ?? string.Empty) + "%"
            }, tx);
            return rows.AsList();
        }

        // INSERT -> trả về ID mới
        public async Task<HopDong> InsertAsync(IDbConnection conn, HopDong e, IDbTransaction tx = null)
        {
            var sql = @"
            INSERT INTO dbo.Rfl_HopDong
            (SoHopDong, NgayHD, IDKhachHang, IDSanPham, QuiCachDongGoi, SoLuong, DonGia, GiaTri, ThoiGianGiaoHang, ThoiGianGiaoHangDenNgay, PhuongThucGiaoHang)
            OUTPUT inserted.ID
            VALUES
            (@SoHopDong, @NgayHD, @IDKhachHang, @IDSanPham, @QuiCachDongGoi, @SoLuong, @DonGia, @GiaTri, @ThoiGianGiaoHang, @ThoiGianGiaoHangDenNgay, @PhuongThucGiaoHang);";
            e.ID = await conn.QuerySingleAsync<int>(sql, e, tx);
            return e;
        }

        // UPDATE -> trả về bản ghi sau cập nhật
        public async Task<HopDong> UpdateAsync(IDbConnection conn, HopDong e, IDbTransaction tx = null)
        {
            var sql = @"
            UPDATE dbo.Rfl_HopDong SET
             SoHopDong = @SoHopDong,
             NgayHD = @NgayHD,
             IDKhachHang = @IDKhachHang,
             IDSanPham = @IDSanPham,
             QuiCachDongGoi = @QuiCachDongGoi,
             SoLuong = @SoLuong,
             DonGia = @DonGia,
             GiaTri = @GiaTri,
             ThoiGianGiaoHang = @ThoiGianGiaoHang,
             ThoiGianGiaoHangDenNgay = @ThoiGianGiaoHangDenNgay,
             PhuongThucGiaoHang = @PhuongThucGiaoHang
            WHERE ID = @ID;

            SELECT ID, SoHopDong, NgayHD, IDKhachHang, IDSanPham, QuiCachDongGoi, SoLuong, DonGia, GiaTri, ThoiGianGiaoHang, ThoiGianGiaoHangDenNgay, PhuongThucGiaoHang
            FROM dbo.Rfl_HopDong
            WHERE ID = @ID;";
            return await conn.QuerySingleAsync<HopDong>(sql, e, tx);
        }

        // DELETE -> trả về số dòng ảnh hưởng
        public async Task<int> DeleteAsync(IDbConnection conn, int id, IDbTransaction tx = null)
        {
            var sql = @"
            DELETE FROM dbo.Rfl_HopDong WHERE ID = @id;
            SELECT @@ROWCOUNT;";
            return await conn.QuerySingleAsync<int>(sql, new { id }, tx);
        }

        public async Task<HopDong> GetByIdAsync(IDbConnection conn, int id, IDbTransaction tx = null)
        {
            var sql = "SELECT * FROM dbo.Rfl_HopDong WHERE ID=@id;";
            return await conn.QuerySingleOrDefaultAsync<HopDong>(sql, new { id }, tx);
        }
    }
}
