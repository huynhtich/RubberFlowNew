using RflCrud.Models;
using RflCrud.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RflCrud.Security
{
    public sealed class AuthContext
    {
        public User User { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
        public string[] Permissions { get; set; } = Array.Empty<string>();
    }

    public sealed class AuthService
    {
        private readonly AuthRepository _repo = new AuthRepository();

        public AuthContext Login(string userName, string password)
        {
            var u = _repo.FindUserByUserName(userName);
            if (u == null) return null;

            if (!PasswordHasher.Verify(password, u.PasswordSalt, u.PasswordHash))
                return null;

            var roles = _repo.GetUserRoles(u.Id);
            var perms = _repo.GetRolePermissions(roles);

            return new AuthContext { User = u, Roles = roles, Permissions = perms };
        }
    }
}
