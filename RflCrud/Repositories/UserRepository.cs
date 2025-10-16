using Dapper;
using RflCrud.Data;
using RflCrud.Security;
using System;

namespace RflCrud.Repositories
{
    public sealed class UserRepository
    {
        public void InsertUser(string userName, string displayName, string password, bool isActive)
        {
            var (hash, salt) = PasswordHasher.HashPassword(password);

            using (var conn = SqlConnectionFactory.Create())
            {
                conn.Execute(@"
                INSERT INTO dbo.Users (Id, UserName, DisplayName, PasswordHash, PasswordSalt, IsActive, CreatedAt)
                VALUES (@Id, @UserName, @DisplayName, @PasswordHash, @PasswordSalt, @IsActive, SYSDATETIME())",
                new
                {
                    Id = Guid.NewGuid(),
                    UserName = userName,
                    DisplayName = displayName,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    IsActive = isActive
                });
            }
        }
    }
}
