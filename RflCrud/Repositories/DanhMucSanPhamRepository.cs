using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using RflCrud.Models;

namespace RflCrud.Repositories
{
    public class DanhMucSanPhamRepository
    {
        public async Task<List<DanhMucSanPham>> GetAllAsync(
            IDbConnection conn,
            string keyword = "",
            IDbTransaction tx = null)
        {
            var sql = @"
SELECT ID, Masp, TenSanPham
FROM dbo.Rfl_DanhMucSanPham WITH (NOLOCK)
WHERE (@kw = '' OR Masp LIKE @like OR TenSanPham LIKE @like)
ORDER BY TenSanPham;";
            var rows = await conn.QueryAsync<DanhMucSanPham>(sql, new
            {
                kw = keyword ?? string.Empty,
                like = "%" + (keyword ?? string.Empty) + "%"
            }, tx);
            return rows.AsList();
        }

        // INSERT: trả về ID mới bằng QuerySingleAsync<int>
        public async Task<DanhMucSanPham> InsertAsync(IDbConnection conn, DanhMucSanPham e, IDbTransaction tx = null)
        {
            var sql = @"
INSERT INTO dbo.Rfl_DanhMucSanPham (Masp, TenSanPham)
OUTPUT inserted.ID
VALUES (@Masp, @TenSanPham);";
            e.ID = await conn.QuerySingleAsync<int>(sql, e, tx);
            return e;
        }

        // UPDATE: trả về row đã cập nhật bằng QuerySingleAsync<DanhMucSanPham>
        public async Task<DanhMucSanPham> UpdateAsync(IDbConnection conn, DanhMucSanPham e, IDbTransaction tx = null)
        {
            var sql = @"
UPDATE dbo.Rfl_DanhMucSanPham
SET Masp = @Masp, TenSanPham = @TenSanPham
WHERE ID = @ID;
SELECT ID, Masp, TenSanPham
FROM dbo.Rfl_DanhMucSanPham
WHERE ID = @ID;";
            return await conn.QuerySingleAsync<DanhMucSanPham>(sql, e, tx);
        }

        // DELETE: trả về số row ảnh hưởng (1 hoặc 0) bằng QuerySingleAsync<int>
        public async Task<int> DeleteAsync(IDbConnection conn, int id, IDbTransaction tx = null)
        {
            var sql = @"
DELETE FROM dbo.Rfl_DanhMucSanPham WHERE ID = @id;
SELECT @@ROWCOUNT;";
            return await conn.QuerySingleAsync<int>(sql, new { id }, tx);
        }

        public async Task<DanhMucSanPham> GetByIdAsync(IDbConnection conn, int id, IDbTransaction tx = null)
        {
            var sql = "SELECT ID, Masp, TenSanPham FROM dbo.Rfl_DanhMucSanPham WHERE ID=@id;";
            return await conn.QuerySingleOrDefaultAsync<DanhMucSanPham>(sql, new { id }, tx);
        }
    }
}
