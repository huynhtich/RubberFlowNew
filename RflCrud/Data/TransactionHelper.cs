using System;
using System.Data;
using System.Threading.Tasks;

namespace RflCrud.Data
{
    public static class TransactionHelper
    {
        public static async Task ExecuteInTransaction(Func<IDbConnection, IDbTransaction, Task> action)
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await action(conn, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public static async Task<T> ExecuteInTransaction<T>(Func<IDbConnection, IDbTransaction, Task<T>> func)
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var result = await func(conn, tx);
                        tx.Commit();
                        return result;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }
    }
}
