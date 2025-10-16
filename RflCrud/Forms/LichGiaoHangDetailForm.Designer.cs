namespace RflCrud.Forms
{
    partial class LichGiaoHangDetailForm
    {

        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox txtSI;
        private System.Windows.Forms.TextBox txtBooking;
        private System.Windows.Forms.NumericUpDown numSL;
        private System.Windows.Forms.NumericUpDown numUSD;
        private System.Windows.Forms.NumericUpDown numVND;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.ComboBox cboHopDong;
        private System.Windows.Forms.DateTimePicker dpNgayDongHangDuKien;
        private System.Windows.Forms.DateTimePicker dpNgayDongHang;
        private System.Windows.Forms.DateTimePicker dpNgayTauChay;
        private System.Windows.Forms.DateTimePicker dpSIVGM;
        private System.Windows.Forms.DateTimePicker dpTaiCang;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblSI;
        private System.Windows.Forms.Label lblBooking;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.Label lblUSD;
        private System.Windows.Forms.Label lblVND;
        private System.Windows.Forms.Label lblKh;
        private System.Windows.Forms.Label lblSp;
        private System.Windows.Forms.Label lblHd;
        private System.Windows.Forms.Label lblNdhdk;
        private System.Windows.Forms.Label lblNdH;
        private System.Windows.Forms.Label lblNtC;
        private System.Windows.Forms.Label lblSIVGM;
        private System.Windows.Forms.Label lblTaiCang;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtSI = new System.Windows.Forms.TextBox();
            this.txtBooking = new System.Windows.Forms.TextBox();
            this.numSL = new System.Windows.Forms.NumericUpDown();
            this.numUSD = new System.Windows.Forms.NumericUpDown();
            this.numVND = new System.Windows.Forms.NumericUpDown();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.cboHopDong = new System.Windows.Forms.ComboBox();
            this.dpNgayDongHangDuKien = new System.Windows.Forms.DateTimePicker();
            this.dpNgayDongHang = new System.Windows.Forms.DateTimePicker();
            this.dpNgayTauChay = new System.Windows.Forms.DateTimePicker();
            this.dpSIVGM = new System.Windows.Forms.DateTimePicker();
            this.dpTaiCang = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblSI = new System.Windows.Forms.Label();
            this.lblBooking = new System.Windows.Forms.Label();
            this.lblSL = new System.Windows.Forms.Label();
            this.lblUSD = new System.Windows.Forms.Label();
            this.lblVND = new System.Windows.Forms.Label();
            this.lblKh = new System.Windows.Forms.Label();
            this.lblSp = new System.Windows.Forms.Label();
            this.lblHd = new System.Windows.Forms.Label();
            this.lblNdhdk = new System.Windows.Forms.Label();
            this.lblNdH = new System.Windows.Forms.Label();
            this.lblNtC = new System.Windows.Forms.Label();
            this.lblSIVGM = new System.Windows.Forms.Label();
            this.lblTaiCang = new System.Windows.Forms.Label();
            this.btnChooseHopDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUSD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVND)).BeginInit();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // txtSI
            // 
            this.txtSI.Location = new System.Drawing.Point(130, 15);
            this.txtSI.Name = "txtSI";
            this.txtSI.Size = new System.Drawing.Size(220, 20);
            this.txtSI.TabIndex = 0;
            // 
            // txtBooking
            // 
            this.txtBooking.Location = new System.Drawing.Point(130, 45);
            this.txtBooking.Name = "txtBooking";
            this.txtBooking.Size = new System.Drawing.Size(220, 20);
            this.txtBooking.TabIndex = 1;
            // 
            // numSL
            // 
            this.numSL.DecimalPlaces = 2;
            this.numSL.Location = new System.Drawing.Point(130, 75);
            this.numSL.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numSL.Name = "numSL";
            this.numSL.Size = new System.Drawing.Size(120, 20);
            this.numSL.TabIndex = 2;
            // 
            // numUSD
            // 
            this.numUSD.DecimalPlaces = 2;
            this.numUSD.Location = new System.Drawing.Point(130, 105);
            this.numUSD.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numUSD.Name = "numUSD";
            this.numUSD.Size = new System.Drawing.Size(120, 20);
            this.numUSD.TabIndex = 3;
            // 
            // numVND
            // 
            this.numVND.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numVND.Location = new System.Drawing.Point(130, 135);
            this.numVND.Maximum = new decimal(new int[] {
            2000000000,
            0,
            0,
            0});
            this.numVND.Name = "numVND";
            this.numVND.Size = new System.Drawing.Size(120, 20);
            this.numVND.TabIndex = 4;
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(130, 165);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(300, 21);
            this.cboKhachHang.TabIndex = 5;
            // 
            // cboSanPham
            // 
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.FormattingEnabled = true;
            this.cboSanPham.Location = new System.Drawing.Point(130, 195);
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.Size = new System.Drawing.Size(300, 21);
            this.cboSanPham.TabIndex = 6;
            // 
            // cboHopDong
            // 
            this.cboHopDong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHopDong.FormattingEnabled = true;
            this.cboHopDong.Location = new System.Drawing.Point(130, 225);
            this.cboHopDong.Name = "cboHopDong";
            this.cboHopDong.Size = new System.Drawing.Size(300, 21);
            this.cboHopDong.TabIndex = 7;
            // 
            // dpNgayDongHangDuKien
            // 
            this.dpNgayDongHangDuKien.Checked = false;
            this.dpNgayDongHangDuKien.CustomFormat = "dd/MM/yyyy";
            this.dpNgayDongHangDuKien.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpNgayDongHangDuKien.Location = new System.Drawing.Point(640, 15);
            this.dpNgayDongHangDuKien.Name = "dpNgayDongHangDuKien";
            this.dpNgayDongHangDuKien.ShowCheckBox = true;
            this.dpNgayDongHangDuKien.Size = new System.Drawing.Size(160, 20);
            this.dpNgayDongHangDuKien.TabIndex = 8;
            // 
            // dpNgayDongHang
            // 
            this.dpNgayDongHang.Checked = false;
            this.dpNgayDongHang.CustomFormat = "dd/MM/yyyy";
            this.dpNgayDongHang.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpNgayDongHang.Location = new System.Drawing.Point(640, 45);
            this.dpNgayDongHang.Name = "dpNgayDongHang";
            this.dpNgayDongHang.ShowCheckBox = true;
            this.dpNgayDongHang.Size = new System.Drawing.Size(160, 20);
            this.dpNgayDongHang.TabIndex = 9;
            // 
            // dpNgayTauChay
            // 
            this.dpNgayTauChay.Checked = false;
            this.dpNgayTauChay.CustomFormat = "dd/MM/yyyy";
            this.dpNgayTauChay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpNgayTauChay.Location = new System.Drawing.Point(640, 75);
            this.dpNgayTauChay.Name = "dpNgayTauChay";
            this.dpNgayTauChay.ShowCheckBox = true;
            this.dpNgayTauChay.Size = new System.Drawing.Size(160, 20);
            this.dpNgayTauChay.TabIndex = 10;
            // 
            // dpSIVGM
            // 
            this.dpSIVGM.Checked = false;
            this.dpSIVGM.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dpSIVGM.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpSIVGM.Location = new System.Drawing.Point(640, 105);
            this.dpSIVGM.Name = "dpSIVGM";
            this.dpSIVGM.ShowCheckBox = true;
            this.dpSIVGM.Size = new System.Drawing.Size(160, 20);
            this.dpSIVGM.TabIndex = 11;
            // 
            // dpTaiCang
            // 
            this.dpTaiCang.Checked = false;
            this.dpTaiCang.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dpTaiCang.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpTaiCang.Location = new System.Drawing.Point(640, 135);
            this.dpTaiCang.Name = "dpTaiCang";
            this.dpTaiCang.ShowCheckBox = true;
            this.dpTaiCang.Size = new System.Drawing.Size(160, 20);
            this.dpTaiCang.TabIndex = 12;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(640, 215);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(725, 215);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 30);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // lblSI
            // 
            this.lblSI.AutoSize = true;
            this.lblSI.Location = new System.Drawing.Point(15, 18);
            this.lblSI.Name = "lblSI";
            this.lblSI.Size = new System.Drawing.Size(24, 13);
            this.lblSI.TabIndex = 12;
            this.lblSI.Text = "SI *";
            // 
            // lblBooking
            // 
            this.lblBooking.AutoSize = true;
            this.lblBooking.Location = new System.Drawing.Point(15, 48);
            this.lblBooking.Name = "lblBooking";
            this.lblBooking.Size = new System.Drawing.Size(83, 13);
            this.lblBooking.TabIndex = 11;
            this.lblBooking.Text = "BookingNumber";
            // 
            // lblSL
            // 
            this.lblSL.AutoSize = true;
            this.lblSL.Location = new System.Drawing.Point(15, 77);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(72, 13);
            this.lblSL.TabIndex = 10;
            this.lblSL.Text = "Số lượng xuất";
            // 
            // lblUSD
            // 
            this.lblUSD.AutoSize = true;
            this.lblUSD.Location = new System.Drawing.Point(15, 107);
            this.lblUSD.Name = "lblUSD";
            this.lblUSD.Size = new System.Drawing.Size(60, 13);
            this.lblUSD.TabIndex = 9;
            this.lblUSD.Text = "Giá trị USD";
            // 
            // lblVND
            // 
            this.lblVND.AutoSize = true;
            this.lblVND.Location = new System.Drawing.Point(15, 137);
            this.lblVND.Name = "lblVND";
            this.lblVND.Size = new System.Drawing.Size(60, 13);
            this.lblVND.TabIndex = 8;
            this.lblVND.Text = "Giá trị VND";
            // 
            // lblKh
            // 
            this.lblKh.AutoSize = true;
            this.lblKh.Location = new System.Drawing.Point(15, 168);
            this.lblKh.Name = "lblKh";
            this.lblKh.Size = new System.Drawing.Size(65, 13);
            this.lblKh.TabIndex = 7;
            this.lblKh.Text = "Khách hàng";
            // 
            // lblSp
            // 
            this.lblSp.AutoSize = true;
            this.lblSp.Location = new System.Drawing.Point(15, 198);
            this.lblSp.Name = "lblSp";
            this.lblSp.Size = new System.Drawing.Size(55, 13);
            this.lblSp.TabIndex = 6;
            this.lblSp.Text = "Sản phẩm";
            // 
            // lblHd
            // 
            this.lblHd.AutoSize = true;
            this.lblHd.Location = new System.Drawing.Point(15, 228);
            this.lblHd.Name = "lblHd";
            this.lblHd.Size = new System.Drawing.Size(62, 13);
            this.lblHd.TabIndex = 5;
            this.lblHd.Text = "Hợp đồng *";
            // 
            // lblNdhdk
            // 
            this.lblNdhdk.AutoSize = true;
            this.lblNdhdk.Location = new System.Drawing.Point(460, 18);
            this.lblNdhdk.Name = "lblNdhdk";
            this.lblNdhdk.Size = new System.Drawing.Size(125, 13);
            this.lblNdhdk.TabIndex = 4;
            this.lblNdhdk.Text = "Ngày đóng hàng dự kiến";
            // 
            // lblNdH
            // 
            this.lblNdH.AutoSize = true;
            this.lblNdH.Location = new System.Drawing.Point(460, 48);
            this.lblNdH.Name = "lblNdH";
            this.lblNdH.Size = new System.Drawing.Size(87, 13);
            this.lblNdH.TabIndex = 3;
            this.lblNdH.Text = "Ngày đóng hàng";
            // 
            // lblNtC
            // 
            this.lblNtC.AutoSize = true;
            this.lblNtC.Location = new System.Drawing.Point(460, 78);
            this.lblNtC.Name = "lblNtC";
            this.lblNtC.Size = new System.Drawing.Size(76, 13);
            this.lblNtC.TabIndex = 2;
            this.lblNtC.Text = "Ngày tàu chạy";
            // 
            // lblSIVGM
            // 
            this.lblSIVGM.AutoSize = true;
            this.lblSIVGM.Location = new System.Drawing.Point(460, 108);
            this.lblSIVGM.Name = "lblSIVGM";
            this.lblSIVGM.Size = new System.Drawing.Size(92, 13);
            this.lblSIVGM.TabIndex = 1;
            this.lblSIVGM.Text = "Cắt máng SI VGM";
            // 
            // lblTaiCang
            // 
            this.lblTaiCang.AutoSize = true;
            this.lblTaiCang.Location = new System.Drawing.Point(460, 138);
            this.lblTaiCang.Name = "lblTaiCang";
            this.lblTaiCang.Size = new System.Drawing.Size(93, 13);
            this.lblTaiCang.TabIndex = 0;
            this.lblTaiCang.Text = "Cắt máng tại cảng";
            // 
            // btnChooseHopDong
            // 
            this.btnChooseHopDong.Location = new System.Drawing.Point(449, 223);
            this.btnChooseHopDong.Name = "btnChooseHopDong";
            this.btnChooseHopDong.Size = new System.Drawing.Size(98, 23);
            this.btnChooseHopDong.TabIndex = 15;
            this.btnChooseHopDong.Text = "Chọn hợp đồng";
            this.btnChooseHopDong.UseVisualStyleBackColor = true;
            this.btnChooseHopDong.Click += new System.EventHandler(this.btnChooseHopDong_Click);
            // 
            // LichGiaoHangDetailForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(820, 260);
            this.Controls.Add(this.btnChooseHopDong);
            this.Controls.Add(this.lblTaiCang);
            this.Controls.Add(this.lblSIVGM);
            this.Controls.Add(this.lblNtC);
            this.Controls.Add(this.lblNdH);
            this.Controls.Add(this.lblNdhdk);
            this.Controls.Add(this.lblHd);
            this.Controls.Add(this.lblSp);
            this.Controls.Add(this.lblKh);
            this.Controls.Add(this.lblVND);
            this.Controls.Add(this.lblUSD);
            this.Controls.Add(this.lblSL);
            this.Controls.Add(this.lblBooking);
            this.Controls.Add(this.lblSI);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dpTaiCang);
            this.Controls.Add(this.dpSIVGM);
            this.Controls.Add(this.dpNgayTauChay);
            this.Controls.Add(this.dpNgayDongHang);
            this.Controls.Add(this.dpNgayDongHangDuKien);
            this.Controls.Add(this.cboHopDong);
            this.Controls.Add(this.cboSanPham);
            this.Controls.Add(this.cboKhachHang);
            this.Controls.Add(this.numVND);
            this.Controls.Add(this.numUSD);
            this.Controls.Add(this.numSL);
            this.Controls.Add(this.txtBooking);
            this.Controls.Add(this.txtSI);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LichGiaoHangDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết Lịch giao hàng";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUSD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVND)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnChooseHopDong;
    }
}