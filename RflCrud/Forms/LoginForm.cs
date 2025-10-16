using RflCrud.Security;
using System;
using System.Windows.Forms;

namespace RflCrud.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            CancelButton = btnCancel;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = txtUserName.Text.Trim();
            var pass = txtPassword.Text;

            var ctx = _auth.Login(user, pass);
            if (ctx == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Session.Current = ctx;

            // Trả về OK để Program.cs biết là đã login thành công
            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUserName.Focus();
        #if DEBUG
            txtUserName.Text = "tichhv";
            txtPassword.Text = "123";
        #endif
        }
    }
}
