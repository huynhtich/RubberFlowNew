using RflCrud.Data;
using RflCrud.Models;
using RflCrud.Repositories;
using RflCrud.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RflCrud.Service
{
    // Services/LichGiaoHangService.cs
    public class LichGiaoHangService
    {
        private readonly LichGiaoHangRepository _repo;
        private readonly UpdateHistoryRepository _histRepo;

        public LichGiaoHangService(LichGiaoHangRepository repo, UpdateHistoryRepository histRepo)
        {
            _repo = repo;
            _histRepo = histRepo;
        }

        public async Task SaveAsync(IDbConnection conn, LichGiaoHang newEntity, string roleGroup, Guid userId, IDbTransaction tx = null)
        {

            var oldEntity = await _repo.GetByIdAsync(conn, newEntity.ID, tx);
            await _repo.UpdateAsync(conn, newEntity, tx);

            var fields = RoleFieldMap.FieldsFor(roleGroup);

            await _histRepo.LogRoleUpdateAsync(
                conn,
                tableName: "Rfl_LichGiaoHang",
                recordId: newEntity.ID,
                roleGroup: roleGroup,
                userId: userId,
                oldEntity: oldEntity,
                newEntity: newEntity,
                groupFields: fields,
                tx: tx);

            //var conn = SqlConnectionFactory.Create();
            //conn.Open();
            //var tx = conn.BeginTransaction();

            //try
            //{
            //    var oldEntity = await _repo.GetByIdAsync(conn, newEntity.ID, tx);
            //    await _repo.UpdateAsync(conn, newEntity, tx);

            //    var fields = RoleFieldMap.FieldsFor(roleGroup);

            //    await _histRepo.LogRoleUpdateAsync(
            //        conn,
            //        tableName: "Rfl_LichGiaoHang",
            //        recordId: newEntity.ID,
            //        roleGroup: roleGroup,
            //        userId: userId,
            //        oldEntity: oldEntity,
            //        newEntity: newEntity,
            //        groupFields: fields,
            //        tx: tx);

            //    tx.Commit();
            //}
            //catch
            //{
            //    tx.Rollback();
            //    throw;
            //}
        }
    }

}
