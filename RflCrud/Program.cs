using Dapper;
using RflCrud.Data;
using RflCrud.Forms;
using RflCrud.Models;
using RflCrud.Repositories;
using RflCrud.Security;
using System;
using System.Windows.Forms;

namespace RflCrud
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ///Tạo user admin
            /*
            var repo = new AuthRepository();
            using (var conn = SqlConnectionFactory.Create())
            {
                var admin = conn.QuerySingle<User>("SELECT TOP(1) * FROM dbo.Users WHERE UserName='tichhv'");
                Console.Write("New password for admin: ");
                var pwd = "123";
                var (hash, salt) = PasswordHasher.HashPassword(pwd);
                repo.UpdatePassword(admin.Id, hash, salt);
                Console.WriteLine("Done.");
            }
            */
            // 1) Mở LoginForm để xác thực
            using (var login = new Forms.LoginForm())
            {
                var dr = login.ShowDialog();
                if (dr != DialogResult.OK || Security.Session.Current == null)
                {
                    // Hủy/Thoát nếu không đăng nhập thành công
                    return;
                }
            }

            // 2) Vào form nghiệp vụ sau khi đã có Session.Current
            Application.Run(new Forms.LichGiaoHangForm());
        }
    }
}
