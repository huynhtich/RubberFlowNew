using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using RflCrud.Data;
using RflCrud.Models;
using RflCrud.Repositories;
namespace RflCrud.Forms
{
    public partial class DanhMucSanPhamForm : Form
    {
        private readonly DanhMucSanPhamRepository _repo = new DanhMucSanPhamRepository();

        private enum EditMode { None, Insert, Edit }
        private EditMode _mode = EditMode.None;
        private DanhMucSanPham _current; // đối tượng đang nhập/sửa

        public DanhMucSanPhamForm()
        {
            InitializeComponent();

            // Cột lưới (không AutoGenerate để kiểm soát)
            grid.Columns.Clear();
            grid.AutoGenerateColumns = false;
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Masp", HeaderText = "Mã SP", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenSanPham", HeaderText = "Tên sản phẩm" });
            grid.DataError += (s, e) => { e.ThrowException = false; };

            // Sự kiện
            Load += async (s, e) => await ReloadAsync();
            btnReload.Click += async (s, e) => await ReloadAsync();
            grid.SelectionChanged += (s, e) => { if (_mode == EditMode.None) LoadDetailFromSelected(); };

            btnNew.Click += (s, e) => EnterInsertMode();
            btnEdit.Click += (s, e) => EnterEditMode();
            btnSave.Click += async (s, e) => await SaveAsync();
            btnCancel.Click += (s, e) => CancelEdit();
            btnDelete.Click += async (s, e) => await DeleteAsync();

            UpdateUiState();
        }

        private async Task ReloadAsync()
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                var list = await _repo.GetAllAsync(conn, txtKw.Text ?? string.Empty);
                bindingSource.DataSource = new BindingList<DanhMucSanPham>(list);
                grid.DataSource = bindingSource;
            }
            if (_mode == EditMode.None) LoadDetailFromSelected();
        }

        private DanhMucSanPham GetSelectedOrNull()
        {
            return grid.CurrentRow?.DataBoundItem as DanhMucSanPham;
        }

        private void LoadDetailFromSelected()
        {
            var sel = GetSelectedOrNull();
            if (sel == null)
            {
                txtMasp.Text = "";
                txtTen.Text = "";
                _current = null;
                return;
            }
            _current = new DanhMucSanPham { ID = sel.ID, Masp = sel.Masp, TenSanPham = sel.TenSanPham };
            txtMasp.Text = _current.Masp;
            txtTen.Text = _current.TenSanPham;
        }

        private void EnterInsertMode()
        {
            _mode = EditMode.Insert;
            _current = new DanhMucSanPham();
            txtMasp.Text = "";
            txtTen.Text = "";
            txtMasp.Focus();
            UpdateUiState();
        }

        private void EnterEditMode()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;

            _mode = EditMode.Edit;
            _current = new DanhMucSanPham { ID = sel.ID, Masp = sel.Masp, TenSanPham = sel.TenSanPham };
            txtMasp.Text = _current.Masp;
            txtTen.Text = _current.TenSanPham;
            txtMasp.Focus();
            UpdateUiState();
        }

        private void CancelEdit()
        {
            _mode = EditMode.None;
            errorProvider1.Clear();
            LoadDetailFromSelected();
            UpdateUiState();
        }

        private bool ValidateDetail()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtMasp.Text))
            {
                errorProvider1.SetError(txtMasp, "Bắt buộc nhập mã sản phẩm.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                errorProvider1.SetError(txtTen, "Bắt buộc nhập tên sản phẩm.");
                ok = false;
            }
            return ok;
        }

        private void ReadDetailToCurrent()
        {
            if (_current == null) _current = new DanhMucSanPham();
            _current.Masp = txtMasp.Text.Trim();
            _current.TenSanPham = txtTen.Text.Trim();
        }

        private async Task SaveAsync()
        {
            if (_mode == EditMode.None) return;
            if (!ValidateDetail()) return;

            ReadDetailToCurrent();

            if (_mode == EditMode.Insert)
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    await _repo.InsertAsync(conn, _current, tx); // QuerySingleAsync<int>
                });
            }
            else if (_mode == EditMode.Edit)
            {
                await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
                {
                    await _repo.UpdateAsync(conn, _current, tx); // QuerySingleAsync<DanhMucSanPham>
                });
            }

            _mode = EditMode.None;
            await ReloadAsync();
            UpdateUiState();
        }

        private async Task DeleteAsync()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;

            if (MessageBox.Show(this, "Xóa sản phẩm đã chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            await TransactionHelper.ExecuteInTransaction(async (conn, tx) =>
            {
                await _repo.DeleteAsync(conn, sel.ID, tx); // QuerySingleAsync<int>
            });

            _mode = EditMode.None;
            await ReloadAsync();
            UpdateUiState();
        }

        private void UpdateUiState()
        {
            bool editing = _mode != EditMode.None;

            // Lưới & tìm kiếm
            grid.Enabled = !editing;
            txtKw.Enabled = !editing;
            btnReload.Enabled = !editing;

            // Chi tiết
            txtMasp.ReadOnly = !editing;
            txtTen.ReadOnly = !editing;

            // Nút
            btnNew.Enabled = !editing;
            btnEdit.Enabled = !editing && GetSelectedOrNull() != null;
            btnDelete.Enabled = !editing && GetSelectedOrNull() != null;

            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;

            this.AcceptButton = editing ? btnSave : null;
            this.CancelButton = editing ? btnCancel : null;
        }
    }
}
