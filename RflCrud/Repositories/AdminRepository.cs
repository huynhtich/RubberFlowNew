using Dapper;
using RflCrud.Data;
using RflCrud.Models;
using System;
using System.Collections.Generic;

namespace RflCrud.Repositories
{
    public sealed class AdminRepository
    {
        public IEnumerable<User> GetUsers()
        {
            using (var conn = SqlConnectionFactory.Create())
                return conn.Query<User>("SELECT Id, UserName, DisplayName, IsActive FROM dbo.Users ORDER BY UserName");
        }

        public IEnumerable<Role> GetRoles()
        {
            using (var conn = SqlConnectionFactory.Create())
                return conn.Query<Role>("SELECT Id, RoleName FROM dbo.Roles ORDER BY RoleName");
        }

        public IEnumerable<string> GetUserRoleNames(Guid userId)
        {
            using (var conn = SqlConnectionFactory.Create())
                return conn.Query<string>(@"
                SELECT r.RoleName
                FROM dbo.UserRoles ur
                JOIN dbo.Roles r ON r.Id=ur.RoleId
                WHERE ur.UserId=@userId", new { userId });
        }

        public void SaveUserRoles(Guid userId, IEnumerable<string> roleNames)
        {
            using (var conn = SqlConnectionFactory.Create())
            using (var tx = conn.BeginTransaction())
            {
                conn.Execute("DELETE FROM dbo.UserRoles WHERE UserId=@userId", new { userId }, tx);

                var roles = conn.Query<Role>("SELECT Id, RoleName FROM dbo.Roles WHERE RoleName IN @roleNames",
                                             new { roleNames }, tx);

                foreach (var r in roles)
                    conn.Execute("INSERT INTO dbo.UserRoles(UserId, RoleId) VALUES(@userId, @roleId)",
                        new { userId, roleId = r.Id }, tx);

                tx.Commit();
            }
        }
    }
}
