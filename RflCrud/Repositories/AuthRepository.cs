using Dapper;
using RflCrud.Data;
using RflCrud.Models;
using System;
using System.Linq;

namespace RflCrud.Repositories
{
    public sealed class AuthRepository
    {
        public User FindUserByUserName(string userName)
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                return conn.Query<User>(
                    "SELECT TOP(1) * FROM dbo.Users WITH(NOLOCK) WHERE UserName=@userName AND IsActive=1",
                    new { userName }).FirstOrDefault();
            }
        }

        public string[] GetUserRoles(Guid userId)
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                return conn.Query<string>(@"
                SELECT r.RoleName
                FROM dbo.UserRoles ur
                JOIN dbo.Roles r ON r.Id = ur.RoleId
                WHERE ur.UserId=@userId", new { userId }).ToArray();
            }
        }

        public string[] GetRolePermissions(string[] roleNames)
        {
            if (roleNames == null || roleNames.Length == 0) return Array.Empty<string>();
            using (var conn = SqlConnectionFactory.Create())
            {
                return conn.Query<string>(@"
                SELECT DISTINCT p.PermKey
                FROM dbo.RolePermissions rp
                JOIN dbo.Permissions p ON p.Id=rp.PermId
                JOIN dbo.Roles r ON r.Id=rp.RoleId
                WHERE r.RoleName IN @roleNames", new { roleNames }).ToArray();
            }
        }

        // Dành cho tool đặt lại mật khẩu (hash + salt)
        public void UpdatePassword(Guid userId, byte[] hash, byte[] salt)
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                conn.Execute(@"UPDATE dbo.Users SET PasswordHash=@hash, PasswordSalt=@salt WHERE Id=@userId",
                    new { userId, hash, salt });
            }
        }
    }
}
