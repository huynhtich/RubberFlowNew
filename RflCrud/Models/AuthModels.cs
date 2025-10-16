using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RflCrud.Models
{
    // Models\AuthModels.cs
    public sealed class User
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class Role
    {
        public Guid Id { get; set; }
        public string RoleName { get; set; }
    }

    public sealed class Permission
    {
        public Guid Id { get; set; }
        public string PermKey { get; set; }
    }

}
