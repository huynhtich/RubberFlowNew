using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RflCrud.Security
{
    // Security\Session.cs
    public static class Session
    {
        public static AuthContext Current { get; set; }
    }

}
