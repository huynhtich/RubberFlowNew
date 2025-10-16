namespace RflCrud.Forms
{
    partial class HopDongForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.BindingSource bindingSource;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TextBox txtKw;
        private System.Windows.Forms.Label lblKw;
        private System.Windows.Forms.Button btnReload;

        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSoHD;
        private System.Windows.Forms.TextBox txtSoHD;
        private System.Windows.Forms.Label lblNgayHD;
        private System.Windows.Forms.DateTimePicker dpNgayHD;
        private System.Windows.Forms.Label lblKhach;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblQuiCach;
        private System.Windows.Forms.TextBox txtQuiCach;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private System.Windows.Forms.Label lblGiaTri;
        private System.Windows.Forms.NumericUpDown numGiaTri;
        private System.Windows.Forms.Label lblTGiao;
        private System.Windows.Forms.DateTimePicker dpThoiGianGiao;
        private System.Windows.Forms.Label lblPTGH;
        private System.Windows.Forms.TextBox txtPTGH;

        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.grid = new System.Windows.Forms.DataGridView();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnReload = new System.Windows.Forms.Button();
            this.lblKw = new System.Windows.Forms.Label();
            this.txtKw = new System.Windows.Forms.TextBox();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSoHD = new System.Windows.Forms.Label();
            this.txtSoHD = new System.Windows.Forms.TextBox();
            this.lblNgayHD = new System.Windows.Forms.Label();
            this.dpNgayHD = new System.Windows.Forms.DateTimePicker();
            this.lblKhach = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.lblQuiCach = new System.Windows.Forms.Label();
            this.txtQuiCach = new System.Windows.Forms.TextBox();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblGiaTri = new System.Windows.Forms.Label();
            this.numGiaTri = new System.Windows.Forms.NumericUpDown();
            this.lblTGiao = new System.Windows.Forms.Label();
            this.dpThoiGianGiao = new System.Windows.Forms.DateTimePicker();
            this.lblPTGH = new System.Windows.Forms.Label();
            this.txtPTGH = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.bindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.dpThoiGianGiaoDenNgay = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGiaTri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.grid);
            this.splitContainer1.Panel1.Controls.Add(this.panelTop);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panelDetail);
            this.splitContainer1.Size = new System.Drawing.Size(980, 560);
            this.splitContainer1.SplitterDistance = 579;
            this.splitContainer1.TabIndex = 0;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeColumns = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Location = new System.Drawing.Point(12, 56);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(554, 492);
            this.grid.TabIndex = 1;
            this.grid.DoubleClick += new System.EventHandler(this.grid_DoubleClick);
            // 
            // panelTop
            // 
            this.panelTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTop.Controls.Add(this.btnReload);
            this.panelTop.Controls.Add(this.lblKw);
            this.panelTop.Controls.Add(this.txtKw);
            this.panelTop.Location = new System.Drawing.Point(12, 8);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(554, 40);
            this.panelTop.TabIndex = 0;
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(378, 10);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(93, 23);
            this.btnReload.TabIndex = 1;
            this.btnReload.Text = "Nạp";
            this.btnReload.UseVisualStyleBackColor = true;
            // 
            // lblKw
            // 
            this.lblKw.AutoSize = true;
            this.lblKw.Location = new System.Drawing.Point(12, 13);
            this.lblKw.Name = "lblKw";
            this.lblKw.Size = new System.Drawing.Size(72, 13);
            this.lblKw.TabIndex = 1;
            this.lblKw.Text = "Số hợp đồng:";
            // 
            // txtKw
            // 
            this.txtKw.Location = new System.Drawing.Point(88, 10);
            this.txtKw.Name = "txtKw";
            this.txtKw.Size = new System.Drawing.Size(230, 20);
            this.txtKw.TabIndex = 0;
            // 
            // panelDetail
            // 
            this.panelDetail.Controls.Add(this.label1);
            this.panelDetail.Controls.Add(this.dpThoiGianGiaoDenNgay);
            this.panelDetail.Controls.Add(this.lblHeader);
            this.panelDetail.Controls.Add(this.lblSoHD);
            this.panelDetail.Controls.Add(this.txtSoHD);
            this.panelDetail.Controls.Add(this.lblNgayHD);
            this.panelDetail.Controls.Add(this.dpNgayHD);
            this.panelDetail.Controls.Add(this.lblKhach);
            this.panelDetail.Controls.Add(this.cboKhachHang);
            this.panelDetail.Controls.Add(this.lblSanPham);
            this.panelDetail.Controls.Add(this.cboSanPham);
            this.panelDetail.Controls.Add(this.lblQuiCach);
            this.panelDetail.Controls.Add(this.txtQuiCach);
            this.panelDetail.Controls.Add(this.lblSoLuong);
            this.panelDetail.Controls.Add(this.numSoLuong);
            this.panelDetail.Controls.Add(this.lblDonGia);
            this.panelDetail.Controls.Add(this.numDonGia);
            this.panelDetail.Controls.Add(this.lblGiaTri);
            this.panelDetail.Controls.Add(this.numGiaTri);
            this.panelDetail.Controls.Add(this.lblTGiao);
            this.panelDetail.Controls.Add(this.dpThoiGianGiao);
            this.panelDetail.Controls.Add(this.lblPTGH);
            this.panelDetail.Controls.Add(this.txtPTGH);
            this.panelDetail.Controls.Add(this.btnNew);
            this.panelDetail.Controls.Add(this.btnEdit);
            this.panelDetail.Controls.Add(this.btnSave);
            this.panelDetail.Controls.Add(this.btnCancel);
            this.panelDetail.Controls.Add(this.btnDelete);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetail.Location = new System.Drawing.Point(0, 0);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Size = new System.Drawing.Size(397, 560);
            this.panelDetail.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(20, 16);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(125, 19);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Chi tiết hợp đồng";
            // 
            // lblSoHD
            // 
            this.lblSoHD.AutoSize = true;
            this.lblSoHD.Location = new System.Drawing.Point(20, 56);
            this.lblSoHD.Name = "lblSoHD";
            this.lblSoHD.Size = new System.Drawing.Size(52, 13);
            this.lblSoHD.TabIndex = 1;
            this.lblSoHD.Text = "Số HĐ (*)";
            // 
            // txtSoHD
            // 
            this.txtSoHD.Location = new System.Drawing.Point(120, 53);
            this.txtSoHD.MaxLength = 20;
            this.txtSoHD.Name = "txtSoHD";
            this.txtSoHD.Size = new System.Drawing.Size(220, 20);
            this.txtSoHD.TabIndex = 2;
            // 
            // lblNgayHD
            // 
            this.lblNgayHD.AutoSize = true;
            this.lblNgayHD.Location = new System.Drawing.Point(20, 86);
            this.lblNgayHD.Name = "lblNgayHD";
            this.lblNgayHD.Size = new System.Drawing.Size(51, 13);
            this.lblNgayHD.TabIndex = 3;
            this.lblNgayHD.Text = "Ngày HĐ";
            // 
            // dpNgayHD
            // 
            this.dpNgayHD.CustomFormat = "dd/MM/yyyy";
            this.dpNgayHD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpNgayHD.Location = new System.Drawing.Point(120, 83);
            this.dpNgayHD.Name = "dpNgayHD";
            this.dpNgayHD.ShowCheckBox = true;
            this.dpNgayHD.Size = new System.Drawing.Size(120, 20);
            this.dpNgayHD.TabIndex = 4;
            // 
            // lblKhach
            // 
            this.lblKhach.AutoSize = true;
            this.lblKhach.Location = new System.Drawing.Point(20, 116);
            this.lblKhach.Name = "lblKhach";
            this.lblKhach.Size = new System.Drawing.Size(78, 13);
            this.lblKhach.TabIndex = 5;
            this.lblKhach.Text = "Khách hàng (*)";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Location = new System.Drawing.Point(120, 113);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(220, 21);
            this.cboKhachHang.TabIndex = 6;
            // 
            // lblSanPham
            // 
            this.lblSanPham.AutoSize = true;
            this.lblSanPham.Location = new System.Drawing.Point(20, 146);
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.Size = new System.Drawing.Size(68, 13);
            this.lblSanPham.TabIndex = 7;
            this.lblSanPham.Text = "Sản phẩm (*)";
            // 
            // cboSanPham
            // 
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Location = new System.Drawing.Point(120, 143);
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.Size = new System.Drawing.Size(220, 21);
            this.cboSanPham.TabIndex = 8;
            // 
            // lblQuiCach
            // 
            this.lblQuiCach.AutoSize = true;
            this.lblQuiCach.Location = new System.Drawing.Point(20, 176);
            this.lblQuiCach.Name = "lblQuiCach";
            this.lblQuiCach.Size = new System.Drawing.Size(50, 13);
            this.lblQuiCach.TabIndex = 9;
            this.lblQuiCach.Text = "Qui cách";
            // 
            // txtQuiCach
            // 
            this.txtQuiCach.Location = new System.Drawing.Point(120, 173);
            this.txtQuiCach.MaxLength = 10;
            this.txtQuiCach.Name = "txtQuiCach";
            this.txtQuiCach.Size = new System.Drawing.Size(120, 20);
            this.txtQuiCach.TabIndex = 10;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(20, 206);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(49, 13);
            this.lblSoLuong.TabIndex = 11;
            this.lblSoLuong.Text = "Số lượng";
            // 
            // numSoLuong
            // 
            this.numSoLuong.DecimalPlaces = 2;
            this.numSoLuong.Location = new System.Drawing.Point(120, 203);
            this.numSoLuong.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(120, 20);
            this.numSoLuong.TabIndex = 12;
            // 
            // lblDonGia
            // 
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Location = new System.Drawing.Point(21, 235);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(44, 13);
            this.lblDonGia.TabIndex = 13;
            this.lblDonGia.Text = "Đơn giá";
            // 
            // numDonGia
            // 
            this.numDonGia.DecimalPlaces = 2;
            this.numDonGia.Location = new System.Drawing.Point(120, 233);
            this.numDonGia.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new System.Drawing.Size(120, 20);
            this.numDonGia.TabIndex = 14;
            // 
            // lblGiaTri
            // 
            this.lblGiaTri.AutoSize = true;
            this.lblGiaTri.Location = new System.Drawing.Point(20, 262);
            this.lblGiaTri.Name = "lblGiaTri";
            this.lblGiaTri.Size = new System.Drawing.Size(34, 13);
            this.lblGiaTri.TabIndex = 15;
            this.lblGiaTri.Text = "Giá trị";
            // 
            // numGiaTri
            // 
            this.numGiaTri.DecimalPlaces = 2;
            this.numGiaTri.Location = new System.Drawing.Point(120, 259);
            this.numGiaTri.Maximum = new decimal(new int[] {
            2000000000,
            0,
            0,
            0});
            this.numGiaTri.Name = "numGiaTri";
            this.numGiaTri.Size = new System.Drawing.Size(120, 20);
            this.numGiaTri.TabIndex = 16;
            // 
            // lblTGiao
            // 
            this.lblTGiao.AutoSize = true;
            this.lblTGiao.Location = new System.Drawing.Point(20, 292);
            this.lblTGiao.Name = "lblTGiao";
            this.lblTGiao.Size = new System.Drawing.Size(86, 13);
            this.lblTGiao.TabIndex = 17;
            this.lblTGiao.Text = "Thời gian giao từ";
            // 
            // dpThoiGianGiao
            // 
            this.dpThoiGianGiao.CustomFormat = "dd/MM/yyyy";
            this.dpThoiGianGiao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpThoiGianGiao.Location = new System.Drawing.Point(120, 289);
            this.dpThoiGianGiao.Name = "dpThoiGianGiao";
            this.dpThoiGianGiao.ShowCheckBox = true;
            this.dpThoiGianGiao.Size = new System.Drawing.Size(120, 20);
            this.dpThoiGianGiao.TabIndex = 18;
            // 
            // lblPTGH
            // 
            this.lblPTGH.AutoSize = true;
            this.lblPTGH.Location = new System.Drawing.Point(20, 347);
            this.lblPTGH.Name = "lblPTGH";
            this.lblPTGH.Size = new System.Drawing.Size(71, 13);
            this.lblPTGH.TabIndex = 19;
            this.lblPTGH.Text = "PT giao hàng";
            // 
            // txtPTGH
            // 
            this.txtPTGH.Location = new System.Drawing.Point(120, 344);
            this.txtPTGH.MaxLength = 10;
            this.txtPTGH.Name = "txtPTGH";
            this.txtPTGH.Size = new System.Drawing.Size(120, 20);
            this.txtPTGH.TabIndex = 20;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(11, 387);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(70, 26);
            this.btnNew.TabIndex = 21;
            this.btnNew.Text = "Thêm";
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(87, 387);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(70, 26);
            this.btnEdit.TabIndex = 22;
            this.btnEdit.Text = "Sửa";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(163, 387);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 26);
            this.btnSave.TabIndex = 23;
            this.btnSave.Text = "Lưu";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(239, 387);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(70, 26);
            this.btnCancel.TabIndex = 24;
            this.btnCancel.Text = "Hủy";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(315, 387);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 26);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "Xóa";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 321);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 26;
            this.label1.Text = "Thời gian giao đến";
            // 
            // dpThoiGianGiaoDenNgay
            // 
            this.dpThoiGianGiaoDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dpThoiGianGiaoDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpThoiGianGiaoDenNgay.Location = new System.Drawing.Point(120, 318);
            this.dpThoiGianGiaoDenNgay.Name = "dpThoiGianGiaoDenNgay";
            this.dpThoiGianGiaoDenNgay.ShowCheckBox = true;
            this.dpThoiGianGiaoDenNgay.Size = new System.Drawing.Size(120, 20);
            this.dpThoiGianGiaoDenNgay.TabIndex = 27;
            // 
            // HopDongForm
            // 
            this.ClientSize = new System.Drawing.Size(980, 560);
            this.Controls.Add(this.splitContainer1);
            this.Name = "HopDongForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hợp đồng (Danh sách + Chi tiết)";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGiaTri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dpThoiGianGiaoDenNgay;
    }
}