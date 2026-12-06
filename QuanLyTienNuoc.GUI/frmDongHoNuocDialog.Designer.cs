namespace QuanLyTienNuoc.GUI;

partial class frmDongHoNuocDialog
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblDialogSub = new Label();
        lblDialogTitle = new Label();
        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnHuy = new Button();
        btnLuu = new Button();
        pnlBody = new Panel();
        tlpForm = new TableLayoutPanel();
        pnlFieldKH = new Panel();
        cboKhachHang = new ComboBox();
        lblKhachHang = new Label();
        pnlFieldSeri = new Panel();
        txtSoSeri = new TextBox();
        lblSoSeri = new Label();
        pnlFieldSoChuSo = new Panel();
        cboSoChuSo = new ComboBox();
        lblSoChuSo = new Label();
        pnlFieldChiSoDau = new Panel();
        nudChiSoKhoiTao = new NumericUpDown();
        lblChiSoDau = new Label();
        pnlFieldNgayLap = new Panel();
        dtpNgayLapDat = new DateTimePicker();
        lblNgayLap = new Label();
        lblGhiChuTrangThai = new Label();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldKH.SuspendLayout();
        pnlFieldSeri.SuspendLayout();
        pnlFieldSoChuSo.SuspendLayout();
        pnlFieldChiSoDau.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoKhoiTao).BeginInit();
        pnlFieldNgayLap.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(lblDialogSub);
        pnlHeader.Controls.Add(lblDialogTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(3, 4, 3, 4);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(23, 16, 23, 16);
        pnlHeader.Size = new Size(594, 87);
        pnlHeader.TabIndex = 2;
        // 
        // lblDialogSub
        // 
        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Location = new Point(23, 46);
        lblDialogSub.Name = "lblDialogSub";
        lblDialogSub.Padding = new Padding(0, 5, 0, 0);
        lblDialogSub.Size = new Size(467, 25);
        lblDialogSub.TabIndex = 0;
        lblDialogSub.Text = "Khai báo số Seri, số chữ số bộ đếm và chỉ số khởi tạo cho khách hàng";
        // 
        // lblDialogTitle
        // 
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.White;
        lblDialogTitle.Location = new Point(23, 16);
        lblDialogTitle.Name = "lblDialogTitle";
        lblDialogTitle.Size = new Size(277, 30);
        lblDialogTitle.TabIndex = 1;
        lblDialogTitle.Text = "GẮN ĐỒNG HỒ NƯỚC MỚI";
        // 
        // pnlFooter
        // 
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 613);
        pnlFooter.Margin = new Padding(3, 4, 3, 4);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(594, 80);
        pnlFooter.TabIndex = 1;
        // 
        // flpFooterButtons
        // 
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLuu);
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Location = new Point(0, 0);
        flpFooterButtons.Margin = new Padding(3, 4, 3, 4);
        flpFooterButtons.Name = "flpFooterButtons";
        flpFooterButtons.Padding = new Padding(23, 13, 23, 16);
        flpFooterButtons.Size = new Size(594, 80);
        flpFooterButtons.TabIndex = 0;
        flpFooterButtons.WrapContents = false;
        // 
        // btnHuy
        // 
        btnHuy.AutoSize = true;
        btnHuy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnHuy.Location = new Point(438, 13);
        btnHuy.Margin = new Padding(0);
        btnHuy.MinimumSize = new Size(110, 51);
        btnHuy.Name = "btnHuy";
        btnHuy.Padding = new Padding(16, 0, 16, 0);
        btnHuy.Size = new Size(110, 51);
        btnHuy.TabIndex = 0;
        btnHuy.Text = "Đóng";
        btnHuy.Click += btnHuy_Click;
        // 
        // btnLuu
        // 
        btnLuu.AutoSize = true;
        btnLuu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLuu.Location = new Point(250, 13);
        btnLuu.Margin = new Padding(0, 0, 11, 0);
        btnLuu.MinimumSize = new Size(177, 51);
        btnLuu.Name = "btnLuu";
        btnLuu.Padding = new Padding(18, 0, 18, 0);
        btnLuu.Size = new Size(177, 51);
        btnLuu.TabIndex = 1;
        btnLuu.Text = "💾 Lưu đồng hồ";
        btnLuu.Click += btnLuu_Click;
        // 
        // pnlBody
        // 
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tlpForm);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 87);
        pnlBody.Margin = new Padding(3, 4, 3, 4);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new Padding(23, 19, 23, 19);
        pnlBody.Size = new Size(594, 526);
        pnlBody.TabIndex = 0;
        // 
        // tlpForm
        // 
        tlpForm.AutoSize = true;
        tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpForm.ColumnCount = 1;
        tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpForm.Controls.Add(pnlFieldKH, 0, 0);
        tlpForm.Controls.Add(pnlFieldSeri, 0, 1);
        tlpForm.Controls.Add(pnlFieldSoChuSo, 0, 2);
        tlpForm.Controls.Add(pnlFieldChiSoDau, 0, 3);
        tlpForm.Controls.Add(pnlFieldNgayLap, 0, 4);
        tlpForm.Controls.Add(lblGhiChuTrangThai, 0, 5);
        tlpForm.Dock = DockStyle.Top;
        tlpForm.Location = new Point(23, 19);
        tlpForm.Margin = new Padding(3, 4, 3, 4);
        tlpForm.Name = "tlpForm";
        tlpForm.RowCount = 6;
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.Size = new Size(548, 397);
        tlpForm.TabIndex = 0;
        // 
        // pnlFieldKH
        // 
        pnlFieldKH.AutoSize = true;
        pnlFieldKH.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldKH.Controls.Add(cboKhachHang);
        pnlFieldKH.Controls.Add(lblKhachHang);
        pnlFieldKH.Dock = DockStyle.Fill;
        pnlFieldKH.Location = new Point(0, 0);
        pnlFieldKH.Margin = new Padding(0, 0, 0, 13);
        pnlFieldKH.Name = "pnlFieldKH";
        pnlFieldKH.Size = new Size(548, 57);
        pnlFieldKH.TabIndex = 0;
        // 
        // cboKhachHang
        // 
        cboKhachHang.Dock = DockStyle.Top;
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.Font = new Font("Segoe UI", 10F);
        cboKhachHang.Location = new Point(0, 26);
        cboKhachHang.Margin = new Padding(3, 4, 3, 4);
        cboKhachHang.Name = "cboKhachHang";
        cboKhachHang.Size = new Size(548, 31);
        cboKhachHang.TabIndex = 0;
        // 
        // lblKhachHang
        // 
        lblKhachHang.AutoSize = true;
        lblKhachHang.Dock = DockStyle.Top;
        lblKhachHang.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKhachHang.ForeColor = Color.FromArgb(30, 41, 59);
        lblKhachHang.Location = new Point(0, 0);
        lblKhachHang.Name = "lblKhachHang";
        lblKhachHang.Padding = new Padding(0, 0, 0, 5);
        lblKhachHang.Size = new Size(169, 26);
        lblKhachHang.TabIndex = 1;
        lblKhachHang.Text = "Khách hàng lắp đặt (*)";
        // 
        // pnlFieldSeri
        // 
        pnlFieldSeri.AutoSize = true;
        pnlFieldSeri.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSeri.Controls.Add(txtSoSeri);
        pnlFieldSeri.Controls.Add(lblSoSeri);
        pnlFieldSeri.Dock = DockStyle.Fill;
        pnlFieldSeri.Location = new Point(0, 70);
        pnlFieldSeri.Margin = new Padding(0, 0, 0, 13);
        pnlFieldSeri.Name = "pnlFieldSeri";
        pnlFieldSeri.Size = new Size(548, 56);
        pnlFieldSeri.TabIndex = 1;
        // 
        // txtSoSeri
        // 
        txtSoSeri.CharacterCasing = CharacterCasing.Upper;
        txtSoSeri.Dock = DockStyle.Top;
        txtSoSeri.Font = new Font("Segoe UI", 10F);
        txtSoSeri.Location = new Point(0, 26);
        txtSoSeri.Margin = new Padding(3, 4, 3, 4);
        txtSoSeri.Name = "txtSoSeri";
        txtSoSeri.PlaceholderText = "VD: DH2026-0015";
        txtSoSeri.Size = new Size(548, 30);
        txtSoSeri.TabIndex = 0;
        // 
        // lblSoSeri
        // 
        lblSoSeri.AutoSize = true;
        lblSoSeri.Dock = DockStyle.Top;
        lblSoSeri.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSoSeri.ForeColor = Color.FromArgb(30, 41, 59);
        lblSoSeri.Location = new Point(0, 0);
        lblSoSeri.Name = "lblSoSeri";
        lblSoSeri.Padding = new Padding(0, 0, 0, 5);
        lblSoSeri.Size = new Size(148, 26);
        lblSoSeri.TabIndex = 1;
        lblSoSeri.Text = "Số Seri đồng hồ (*)";
        // 
        // pnlFieldSoChuSo
        // 
        pnlFieldSoChuSo.AutoSize = true;
        pnlFieldSoChuSo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSoChuSo.Controls.Add(cboSoChuSo);
        pnlFieldSoChuSo.Controls.Add(lblSoChuSo);
        pnlFieldSoChuSo.Dock = DockStyle.Fill;
        pnlFieldSoChuSo.Location = new Point(0, 139);
        pnlFieldSoChuSo.Margin = new Padding(0, 0, 0, 13);
        pnlFieldSoChuSo.Name = "pnlFieldSoChuSo";
        pnlFieldSoChuSo.Size = new Size(548, 57);
        pnlFieldSoChuSo.TabIndex = 2;
        // 
        // cboSoChuSo
        // 
        cboSoChuSo.Dock = DockStyle.Top;
        cboSoChuSo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSoChuSo.Font = new Font("Segoe UI", 10F);
        cboSoChuSo.Items.AddRange(new object[] { "4", "5", "6" });
        cboSoChuSo.Location = new Point(0, 26);
        cboSoChuSo.Margin = new Padding(3, 4, 3, 4);
        cboSoChuSo.Name = "cboSoChuSo";
        cboSoChuSo.Size = new Size(548, 31);
        cboSoChuSo.TabIndex = 0;
        // 
        // lblSoChuSo
        // 
        lblSoChuSo.AutoSize = true;
        lblSoChuSo.Dock = DockStyle.Top;
        lblSoChuSo.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSoChuSo.ForeColor = Color.FromArgb(30, 41, 59);
        lblSoChuSo.Location = new Point(0, 0);
        lblSoChuSo.Name = "lblSoChuSo";
        lblSoChuSo.Padding = new Padding(0, 0, 0, 5);
        lblSoChuSo.Size = new Size(323, 26);
        lblSoChuSo.TabIndex = 1;
        lblSoChuSo.Text = "Số chữ số bộ đếm cơ khí (*) (4, 5 hoặc 6 số)";
        // 
        // pnlFieldChiSoDau
        // 
        pnlFieldChiSoDau.AutoSize = true;
        pnlFieldChiSoDau.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldChiSoDau.Controls.Add(nudChiSoKhoiTao);
        pnlFieldChiSoDau.Controls.Add(lblChiSoDau);
        pnlFieldChiSoDau.Dock = DockStyle.Fill;
        pnlFieldChiSoDau.Location = new Point(0, 209);
        pnlFieldChiSoDau.Margin = new Padding(0, 0, 0, 13);
        pnlFieldChiSoDau.Name = "pnlFieldChiSoDau";
        pnlFieldChiSoDau.Size = new Size(548, 56);
        pnlFieldChiSoDau.TabIndex = 3;
        // 
        // nudChiSoKhoiTao
        // 
        nudChiSoKhoiTao.Dock = DockStyle.Top;
        nudChiSoKhoiTao.Font = new Font("Segoe UI", 10F);
        nudChiSoKhoiTao.Location = new Point(0, 26);
        nudChiSoKhoiTao.Margin = new Padding(3, 4, 3, 4);
        nudChiSoKhoiTao.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudChiSoKhoiTao.Name = "nudChiSoKhoiTao";
        nudChiSoKhoiTao.Size = new Size(548, 30);
        nudChiSoKhoiTao.TabIndex = 0;
        // 
        // lblChiSoDau
        // 
        lblChiSoDau.AutoSize = true;
        lblChiSoDau.Dock = DockStyle.Top;
        lblChiSoDau.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblChiSoDau.ForeColor = Color.FromArgb(30, 41, 59);
        lblChiSoDau.Location = new Point(0, 0);
        lblChiSoDau.Name = "lblChiSoDau";
        lblChiSoDau.Padding = new Padding(0, 0, 0, 5);
        lblChiSoDau.Size = new Size(234, 26);
        lblChiSoDau.TabIndex = 1;
        lblChiSoDau.Text = "Chỉ số khởi tạo ban đầu (m³) (*)";
        // 
        // pnlFieldNgayLap
        // 
        pnlFieldNgayLap.AutoSize = true;
        pnlFieldNgayLap.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayLap.Controls.Add(dtpNgayLapDat);
        pnlFieldNgayLap.Controls.Add(lblNgayLap);
        pnlFieldNgayLap.Dock = DockStyle.Fill;
        pnlFieldNgayLap.Location = new Point(0, 278);
        pnlFieldNgayLap.Margin = new Padding(0, 0, 0, 13);
        pnlFieldNgayLap.Name = "pnlFieldNgayLap";
        pnlFieldNgayLap.Size = new Size(548, 56);
        pnlFieldNgayLap.TabIndex = 4;
        // 
        // dtpNgayLapDat
        // 
        dtpNgayLapDat.CustomFormat = "dd/MM/yyyy";
        dtpNgayLapDat.Dock = DockStyle.Top;
        dtpNgayLapDat.Font = new Font("Segoe UI", 10F);
        dtpNgayLapDat.Format = DateTimePickerFormat.Custom;
        dtpNgayLapDat.Location = new Point(0, 26);
        dtpNgayLapDat.Margin = new Padding(3, 4, 3, 4);
        dtpNgayLapDat.Name = "dtpNgayLapDat";
        dtpNgayLapDat.Size = new Size(548, 30);
        dtpNgayLapDat.TabIndex = 0;
        // 
        // lblNgayLap
        // 
        lblNgayLap.AutoSize = true;
        lblNgayLap.Dock = DockStyle.Top;
        lblNgayLap.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayLap.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayLap.Location = new Point(0, 0);
        lblNgayLap.Name = "lblNgayLap";
        lblNgayLap.Padding = new Padding(0, 0, 0, 5);
        lblNgayLap.Size = new Size(189, 26);
        lblNgayLap.TabIndex = 1;
        lblNgayLap.Text = "Ngày lắp đặt đồng hồ (*)";
        // 
        // lblGhiChuTrangThai
        // 
        lblGhiChuTrangThai.AutoSize = true;
        lblGhiChuTrangThai.Dock = DockStyle.Fill;
        lblGhiChuTrangThai.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblGhiChuTrangThai.ForeColor = Color.FromArgb(21, 128, 61);
        lblGhiChuTrangThai.Location = new Point(0, 350);
        lblGhiChuTrangThai.Margin = new Padding(0, 3, 0, 5);
        lblGhiChuTrangThai.Name = "lblGhiChuTrangThai";
        lblGhiChuTrangThai.Size = new Size(548, 42);
        lblGhiChuTrangThai.TabIndex = 5;
        lblGhiChuTrangThai.Text = "● Trạng thái gắn mới: Đang dùng (Mỗi khách hàng tối đa 1 đồng hồ Đang dùng)";
        // 
        // frmDongHoNuocDialog
        // 
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(594, 693);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmDongHoNuocDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Đồng hồ nước";
        Load += frmDongHoNuocDialog_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlBody.PerformLayout();
        tlpForm.ResumeLayout(false);
        tlpForm.PerformLayout();
        pnlFieldKH.ResumeLayout(false);
        pnlFieldKH.PerformLayout();
        pnlFieldSeri.ResumeLayout(false);
        pnlFieldSeri.PerformLayout();
        pnlFieldSoChuSo.ResumeLayout(false);
        pnlFieldSoChuSo.PerformLayout();
        pnlFieldChiSoDau.ResumeLayout(false);
        pnlFieldChiSoDau.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoKhoiTao).EndInit();
        pnlFieldNgayLap.ResumeLayout(false);
        pnlFieldNgayLap.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblDialogSub;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnHuy;
    private Button btnLuu;
    private Panel pnlBody;
    private TableLayoutPanel tlpForm;
    private Panel pnlFieldKH;
    private Label lblKhachHang;
    private ComboBox cboKhachHang;
    private Panel pnlFieldSeri;
    private Label lblSoSeri;
    private TextBox txtSoSeri;
    private Panel pnlFieldSoChuSo;
    private Label lblSoChuSo;
    private ComboBox cboSoChuSo;
    private Panel pnlFieldChiSoDau;
    private Label lblChiSoDau;
    private NumericUpDown nudChiSoKhoiTao;
    private Panel pnlFieldNgayLap;
    private Label lblNgayLap;
    private DateTimePicker dtpNgayLapDat;
    private Label lblGhiChuTrangThai;
}
