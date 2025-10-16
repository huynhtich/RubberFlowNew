using Dapper;
using RflCrud.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace RflCrud.Repositories
{
    public class DanhMucKhachHangRepository
    {
        public async Task<List<DanhMucKhachHang>> GetAllAsync(
            IDbConnection conn,
            string keyword = "",
            IDbTransaction tx = null)
        {
            var sql = @"
SELECT ID, Makh, Tenkh
FROM dbo.Rfl_DanhMucKhachHang WITH (NOLOCK)
WHERE (@kw = '' OR Makh LIKE @like OR Tenkh LIKE @like)
ORDER BY Tenkh;";
            var rows = await conn.QueryAsync<DanhMucKhachHang>(sql, new
            {
                kw = keyword ?? string.Empty,
                like = "%" + (keyword ?? string.Empty) + "%"
            }, tx);
            return rows.AsList();
        }

        // INSERT -> trả về ID mới
        public async Task<DanhMucKhachHang> InsertAsync(IDbConnection conn, DanhMucKhachHang e, IDbTransaction tx = null)
        {
            var sql = @"
INSERT INTO dbo.Rfl_DanhMucKhachHang (Makh, Tenkh)
OUTPUT inserted.ID
VALUES (@Makh, @Tenkh);";
            e.ID = await conn.QuerySingleAsync<int>(sql, e, tx);
            return e;
        }

        // UPDATE -> trả về bản ghi sau cập nhật
        public async Task<DanhMucKhachHang> UpdateAsync(IDbConnection conn, DanhMucKhachHang e, IDbTransaction tx = null)
        {
            var sql = @"
UPDATE dbo.Rfl_DanhMucKhachHang
SET Makh = @Makh, Tenkh = @Tenkh
WHERE ID = @ID;
SELECT ID, Makh, Tenkh
FROM dbo.Rfl_DanhMucKhachHang
WHERE ID = @ID;";
            return await conn.QuerySingleAsync<DanhMucKhachHang>(sql, e, tx);
        }

        // DELETE -> trả về số dòng ảnh hưởng
        public async Task<int> DeleteAsync(IDbConnection conn, int id, IDbTransaction tx = null)
        {
            var sql = @"
DELETE FROM dbo.Rfl_DanhMucKhachHang WHERE ID = @id;
SELECT @@ROWCOUNT;";
            return await conn.QuerySingleAsync<int>(sql, new { id }, tx);
        }

        public async Task<DanhMucKhachHang> GetByIdAsync(IDbConnection conn, int id, IDbTransaction tx = null)
        {
            var sql = "SELECT ID, Makh, Tenkh FROM dbo.Rfl_DanhMucKhachHang WHERE ID=@id;";
            return await conn.QuerySingleOrDefaultAsync<DanhMucKhachHang>(sql, new { id }, tx);
        }
    }
}
