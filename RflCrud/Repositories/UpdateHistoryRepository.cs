using Dapper;
using RflCrud.Models;
using RflCrud.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace RflCrud.Repositories
{
    public class UpdateHistoryRepository
    {
        // Bật tắt ghi mọi event (ngoài First/Last)
        private readonly bool _writeEvents;

        public UpdateHistoryRepository(bool writeEvents = false)
        {
            _writeEvents = writeEvents;
        }

        public async Task LogRoleUpdateAsync<T>(
            IDbConnection conn,
            string tableName,
            int recordId,
            string roleGroup,
            Guid userId,
            T oldEntity,
            T newEntity,
            IEnumerable<string> groupFields,
            IDbTransaction tx = null)
        {
            // 1) Tính diff theo nhóm
            var changes = DiffHelper.ComputeChanges(oldEntity, newEntity, groupFields);
            var changesJson = DiffHelper.ToJson(changes);

            if (string.IsNullOrEmpty(changesJson))
                return; // Không đổi gì trong nhóm -> không log

            var now = DateTime.UtcNow;

            // 2) Tìm (và khóa) dòng lịch sử tổng hợp
            var sqlSelect = @"
SELECT TOP 1 *
FROM dbo.UpdateHistory WITH (UPDLOCK, ROWLOCK)
WHERE TableName = @tableName AND RecordId = @recordId AND RoleGroup = @roleGroup;";

            var existing = await conn.QueryFirstOrDefaultAsync<UpdateHistory>(sqlSelect,
                new { tableName, recordId, roleGroup }, tx);

            if (existing == null)
            {
                // 3) Insert lần đầu
                var sqlInsert = @"
INSERT INTO dbo.UpdateHistory
    (Id, TableName, RecordId, RoleGroup,
     FirstUserId, LastUserId, FirstUpdateUtc, LastUpdateUtc,
     FirstChangedFields, LastChangedFields)
VALUES
    (NEWID(), @tableName, @recordId, @roleGroup,
     @userId, @userId, @now, @now,
     @changesJson, @changesJson);
SELECT CAST(SCOPE_IDENTITY() AS int); -- dummy to keep ExecuteAsync/Query ok
";
                await conn.ExecuteAsync(sqlInsert, new
                {
                    tableName,
                    recordId,
                    roleGroup,
                    userId,
                    now,
                    changesJson
                }, tx);

                if (_writeEvents)
                {
                    // lấy lại bản ghi (đã có Id) để ghi event
                    var hist = await conn.QueryFirstAsync<UpdateHistory>(sqlSelect,
                        new { tableName, recordId, roleGroup }, tx);

                    await InsertEventAsync(conn, hist.Id, userId, changesJson, tx);
                }
            }
            else
            {
                // 4) Update lần sau cùng
                var sqlUpdate = @"
UPDATE dbo.UpdateHistory
SET LastUserId = @userId,
    LastUpdateUtc = @now,
    LastChangedFields = @changesJson
WHERE Id = @id;";

                await conn.ExecuteAsync(sqlUpdate, new
                {
                    id = existing.Id,
                    userId,
                    now,
                    changesJson
                }, tx);

                if (_writeEvents)
                    await InsertEventAsync(conn, existing.Id, userId, changesJson, tx);
            }
        }

        private Task InsertEventAsync(IDbConnection conn, Guid histId, Guid userId, string json, IDbTransaction tx)
        {
            var sql = @"
INSERT INTO dbo.UpdateHistoryEvent (HistId, EventUtc, UserId, ChangedFields)
VALUES (@histId, SYSUTCDATETIME(), @userId, @json);";

            return conn.ExecuteAsync(sql, new { histId, userId, json }, tx);
        }
    }

}
