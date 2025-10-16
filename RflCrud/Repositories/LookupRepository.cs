using Dapper;
using RflCrud.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace RflCrud.Repositories
{
    public class LookupRepository
    {
        public async Task<List<DanhMucKhachHang>> GetKhachHangAsync(IDbConnection conn, IDbTransaction tx = null)
        {
            var sql = "SELECT ID, Makh, Tenkh FROM dbo.Rfl_DanhMucKhachHang ORDER BY Tenkh";
            var rows = await conn.QueryAsync<DanhMucKhachHang>(sql, transaction: tx);
            return rows.AsList();
        }

        public async Task<List<DanhMucSanPham>> GetSanPhamAsync(IDbConnection conn, IDbTransaction tx = null)
        {
            var sql = "SELECT ID, Masp, TenSanPham FROM dbo.Rfl_DanhMucSanPham ORDER BY TenSanPham";
            var rows = await conn.QueryAsync<DanhMucSanPham>(sql, transaction: tx);
            return rows.AsList();
        }

        public async Task<List<HopDong>> GetHopDongAsync(IDbConnection conn, IDbTransaction tx = null)
        {
            var sql = @"
            SELECT hd.ID, hd.SoHopDong, hd.NgayHD, hd.IDKhachHang, hd.IDSanPham, hd.QuiCachDongGoi, hd.SoLuong, hd.DonGia, hd.GiaTri, hd.ThoiGianGiaoHang, hd.PhuongThucGiaoHang
            FROM dbo.Rfl_HopDong hd ORDER BY SoHopDong";
            var rows = await conn.QueryAsync<HopDong>(sql, transaction: tx);
            return rows.AsList();
        }
    }
}
