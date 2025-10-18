using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RflCrud.Forms
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void tsmiDangKyTaiKhoan_Click(object sender, EventArgs e)
        {
            NewUserForm frm = new NewUserForm();
            frm.ShowDialog();
        }

        private void tsmiPhanQuyen_Click(object sender, EventArgs e)
        {
            UserRoleForm frm = new UserRoleForm();
            frm.ShowDialog();
        }

        private void tsmiLichGiaoHang_Click(object sender, EventArgs e)
        {
            LichGiaoHangForm frm = new LichGiaoHangForm();
            frm.Show();
        }
    }
}
