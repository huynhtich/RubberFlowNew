using RflCrud.Repositories;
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
    public partial class UserRoleForm : Form
    {
        private readonly AdminRepository _repo = new AdminRepository();

        public UserRoleForm()
        {
            InitializeComponent();
        }

        private void UserRoleForm_Load(object sender, EventArgs e)
        {
            var users = _repo.GetUsers().ToList();
            cboUsers.DataSource = users;
            cboUsers.DisplayMember = "DisplayName";
            cboUsers.ValueMember = "Id";

            var roles = _repo.GetRoles().Select(r => r.RoleName).ToList();
            clbRoles.Items.Clear();
            foreach (var r in roles) clbRoles.Items.Add(r);
        }

        private void cboUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboUsers.SelectedValue is Guid uid)
            {
                var userRoles = _repo.GetUserRoleNames(uid).ToHashSet(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < clbRoles.Items.Count; i++)
                {
                    var roleName = clbRoles.Items[i].ToString();
                    clbRoles.SetItemChecked(i, userRoles.Contains(roleName));
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboUsers.SelectedValue is Guid uid)
            {
                var selected = clbRoles.CheckedItems.Cast<object>().Select(x => x.ToString()).ToList();
                _repo.SaveUserRoles(uid, selected);
                MessageBox.Show("Đã lưu vai trò cho người dùng.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
