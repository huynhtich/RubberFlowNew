using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using RflCrud.Data;
using RflCrud.Models;
using RflCrud.Repositories;

namespace RflCrud.Forms
{
    public partial class DanhMucKhachHangForm : Form
    {
        private readonly DanhMucKhachHangRepository _repo = new DanhMucKhachHangRepository();

        private enum EditMode { None, Insert, Edit }
        private EditMode _mode = EditMode.None;
        private DanhMucKhachHang _current;

        public DanhMucKhachHangForm()
        {
            InitializeComponent();

            // Lưới
            grid.Columns.Clear();
            grid.AutoGenerateColumns = false;
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Makh", HeaderText = "Mã KH", Width = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tenkh", HeaderText = "Tên khách hàng" });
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

            // chuẩn hóa Makh về UPPER
            txtMakh.Leave += (s, e) => { if (!string.IsNullOrWhiteSpace(txtMakh.Text)) txtMakh.Text = txtMakh.Text.Trim().ToUpperInvariant(); };

            UpdateUiState();
        }

        private async Task ReloadAsync()
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                var list = await _repo.GetAllAsync(conn, txtKw.Text ?? string.Empty);
                bindingSource.DataSource = new BindingList<DanhMucKhachHang>(list);
                grid.DataSource = bindingSource;
            }
            if (_mode == EditMode.None) LoadDetailFromSelected();
        }

        private DanhMucKhachHang GetSelectedOrNull()
        {
            return grid.CurrentRow?.DataBoundItem as DanhMucKhachHang;
        }

        private void LoadDetailFromSelected()
        {
            var sel = GetSelectedOrNull();
            if (sel == null)
            {
                txtMakh.Text = "";
                txtTenkh.Text = "";
                _current = null;
                return;
            }
            _current = new DanhMucKhachHang { ID = sel.ID, Makh = sel.Makh, Tenkh = sel.Tenkh };
            txtMakh.Text = _current.Makh;
            txtTenkh.Text = _current.Tenkh;
        }

        private void EnterInsertMode()
        {
            _mode = EditMode.Insert;
            _current = new DanhMucKhachHang();
            txtMakh.Text = "";
            txtTenkh.Text = "";
            txtMakh.Focus();
            UpdateUiState();
        }

        private void EnterEditMode()
        {
            var sel = GetSelectedOrNull();
            if (sel == null) return;

            _mode = EditMode.Edit;
            _current = new DanhMucKhachHang { ID = sel.ID, Makh = sel.Makh, Tenkh = sel.Tenkh };
            txtMakh.Text = _current.Makh;
            txtTenkh.Text = _current.Tenkh;
            txtMakh.Focus();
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

            if (string.IsNullOrWhiteSpace(txtMakh.Text))
            {
                errorProvider1.SetError(txtMakh, "Bắt buộc nhập mã KH.");
                ok = false;
            }
            else if (txtMakh.Text.Trim().Length > 5)
            {
                errorProvider1.SetError(txtMakh, "Mã KH tối đa 5 ký tự.");
                ok = false;
            }

            if (string.IsNullOrWhiteSpace(txtTenkh.Text))
            {
                errorProvider1.SetError(txtTenkh, "Bắt buộc nhập tên KH.");
                ok = false;
            }

            return ok;
        }

        private void ReadDetailToCurrent()
        {
            if (_current == null) _current = new DanhMucKhachHang();
            _current.Makh = (txtMakh.Text ?? "").Trim().ToUpperInvariant();
            _current.Tenkh = (txtTenkh.Text ?? "").Trim();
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
                    await _repo.UpdateAsync(conn, _current, tx); // QuerySingleAsync<DanhMucKhachHang>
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

            if (MessageBox.Show(this, "Xóa khách hàng đã chọn?", "Xác nhận",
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
            txtMakh.ReadOnly = !editing;
            txtTenkh.ReadOnly = !editing;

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
