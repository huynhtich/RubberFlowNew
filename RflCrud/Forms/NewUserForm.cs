using RflCrud.Repositories;
using System;
using System.Windows.Forms;

namespace RflCrud.Forms
{
    public partial class NewUserForm : Form
    {
        private readonly UserRepository _repo = new UserRepository();

        public NewUserForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var userName = txtUserName.Text.Trim();
            var displayName = txtDisplayName.Text.Trim();
            var password = txtPassword.Text;
            var isActive = chkActive.Checked;

            if (string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("Tên đăng nhập không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Mật khẩu không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repo.InsertUser(userName, displayName, password, isActive);
                MessageBox.Show("Đã tạo user mới thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo user: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
