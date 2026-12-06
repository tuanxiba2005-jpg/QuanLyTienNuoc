namespace QuanLyTienNuoc.GUI;

partial class frmKyGhiChiSoDialog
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
        lblDialogTitle = new Label();
        lblDialogSub = new Label();
        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnHuy = new Button();
        btnLuu = new Button();
        pnlBody = new Panel();
        tlpForm = new TableLayoutPanel();
        pnlFieldThang = new Panel();
        lblThang = new Label();
        nudThang = new NumericUpDown();
        pnlFieldNam = new Panel();
        lblNam = new Label();
        nudNam = new NumericUpDown();
        pnlFieldMaKy = new Panel();
        lblMaKy = new Label();
        txtMaKy = new TextBox();
        pnlFieldNgayBD = new Panel();
        lblNgayBD = new Label();
        dtpNgayBatDau = new DateTimePicker();
        pnlFieldNgayKT = new Panel();
        lblNgayKT = new Label();
        dtpNgayKetThuc = new DateTimePicker();
        pnlFieldHanTT = new Panel();
        lblHanTT = new Label();
        dtpHanThanhToan = new DateTimePicker();
        lblGhiChuTrangThai = new Label();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldThang.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudThang).BeginInit();
        pnlFieldNam.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudNam).BeginInit();
        pnlFieldMaKy.SuspendLayout();
        pnlFieldNgayBD.SuspendLayout();
        pnlFieldNgayKT.SuspendLayout();
        pnlFieldHanTT.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(lblDialogSub);
        pnlHeader.Controls.Add(lblDialogTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Padding = new Padding(20, 12, 20, 12);

        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.White;
        lblDialogTitle.Text = "MỞ KỲ GHI CHỈ SỐ MỚI";

        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Text = "Thiết lập tháng/năm, khoảng thời gian ghi số và hạn thanh toán hóa đơn";

        // pnlFooter
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Dock = DockStyle.Bottom;

        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Padding = new Padding(20, 10, 20, 12);
        flpFooterButtons.WrapContents = false;

        btnHuy.AutoSize = true;
        btnHuy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnHuy.Margin = new Padding(0);
        btnHuy.MinimumSize = new Size(96, 38);
        btnHuy.Padding = new Padding(14, 0, 14, 0);
        btnHuy.Text = "Đóng";
        btnHuy.Click += btnHuy_Click;

        btnLuu.AutoSize = true;
        btnLuu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLuu.Margin = new Padding(0, 0, 10, 0);
        btnLuu.MinimumSize = new Size(155, 38);
        btnLuu.Padding = new Padding(16, 0, 16, 0);
        btnLuu.Text = "💾 Mở kỳ ghi số";
        btnLuu.Click += btnLuu_Click;

        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLuu);

        // pnlBody
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tlpForm);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Padding = new Padding(20, 14, 20, 14);

        // tlpForm - Xếp dọc 1 cột
        tlpForm.AutoSize = true;
        tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpForm.ColumnCount = 1;
        tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpForm.Dock = DockStyle.Top;
        tlpForm.RowCount = 7;
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // 1. Tháng
        pnlFieldThang.AutoSize = true;
        pnlFieldThang.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldThang.Dock = DockStyle.Fill;
        pnlFieldThang.Margin = new Padding(0, 0, 0, 10);

        lblThang.AutoSize = true;
        lblThang.Dock = DockStyle.Top;
        lblThang.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblThang.ForeColor = Color.FromArgb(30, 41, 59);
        lblThang.Padding = new Padding(0, 0, 0, 4);
        lblThang.Text = "Tháng ghi chỉ số (1–12) (*)";

        nudThang.Dock = DockStyle.Top;
        nudThang.Font = new Font("Segoe UI", 10F);
        nudThang.Maximum = 12;
        nudThang.Minimum = 1;
        nudThang.Value = 1;
        nudThang.ValueChanged += ThangNam_ValueChanged;

        pnlFieldThang.Controls.Add(nudThang);
        pnlFieldThang.Controls.Add(lblThang);

        // 2. Năm
        pnlFieldNam.AutoSize = true;
        pnlFieldNam.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNam.Dock = DockStyle.Fill;
        pnlFieldNam.Margin = new Padding(0, 0, 0, 10);

        lblNam.AutoSize = true;
        lblNam.Dock = DockStyle.Top;
        lblNam.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNam.ForeColor = Color.FromArgb(30, 41, 59);
        lblNam.Padding = new Padding(0, 0, 0, 4);
        lblNam.Text = "Năm ghi chỉ số (*)";

        nudNam.Dock = DockStyle.Top;
        nudNam.Font = new Font("Segoe UI", 10F);
        nudNam.Maximum = 2100;
        nudNam.Minimum = 2020;
        nudNam.Value = 2026;
        nudNam.ValueChanged += ThangNam_ValueChanged;

        pnlFieldNam.Controls.Add(nudNam);
        pnlFieldNam.Controls.Add(lblNam);

        // 3. Mã kỳ
        pnlFieldMaKy.AutoSize = true;
        pnlFieldMaKy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldMaKy.Dock = DockStyle.Fill;
        pnlFieldMaKy.Margin = new Padding(0, 0, 0, 10);

        lblMaKy.AutoSize = true;
        lblMaKy.Dock = DockStyle.Top;
        lblMaKy.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblMaKy.ForeColor = Color.FromArgb(30, 41, 59);
        lblMaKy.Padding = new Padding(0, 0, 0, 4);
        lblMaKy.Text = "Mã kỳ hệ thống (tự động YYYY-MM)";

        txtMaKy.BackColor = Color.FromArgb(226, 232, 240);
        txtMaKy.Dock = DockStyle.Top;
        txtMaKy.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        txtMaKy.ForeColor = Color.FromArgb(30, 58, 138);
        txtMaKy.ReadOnly = true;

        pnlFieldMaKy.Controls.Add(txtMaKy);
        pnlFieldMaKy.Controls.Add(lblMaKy);

        // 4. Ngày bắt đầu
        pnlFieldNgayBD.AutoSize = true;
        pnlFieldNgayBD.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayBD.Dock = DockStyle.Fill;
        pnlFieldNgayBD.Margin = new Padding(0, 0, 0, 10);

        lblNgayBD.AutoSize = true;
        lblNgayBD.Dock = DockStyle.Top;
        lblNgayBD.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayBD.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayBD.Padding = new Padding(0, 0, 0, 4);
        lblNgayBD.Text = "Ngày bắt đầu kỳ (*)";

        dtpNgayBatDau.CustomFormat = "dd/MM/yyyy";
        dtpNgayBatDau.Dock = DockStyle.Top;
        dtpNgayBatDau.Font = new Font("Segoe UI", 10F);
        dtpNgayBatDau.Format = DateTimePickerFormat.Custom;

        pnlFieldNgayBD.Controls.Add(dtpNgayBatDau);
        pnlFieldNgayBD.Controls.Add(lblNgayBD);

        // 5. Ngày kết thúc
        pnlFieldNgayKT.AutoSize = true;
        pnlFieldNgayKT.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayKT.Dock = DockStyle.Fill;
        pnlFieldNgayKT.Margin = new Padding(0, 0, 0, 10);

        lblNgayKT.AutoSize = true;
        lblNgayKT.Dock = DockStyle.Top;
        lblNgayKT.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayKT.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayKT.Padding = new Padding(0, 0, 0, 4);
        lblNgayKT.Text = "Ngày kết thúc kỳ (*)";

        dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
        dtpNgayKetThuc.Dock = DockStyle.Top;
        dtpNgayKetThuc.Font = new Font("Segoe UI", 10F);
        dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;

        pnlFieldNgayKT.Controls.Add(dtpNgayKetThuc);
        pnlFieldNgayKT.Controls.Add(lblNgayKT);

        // 6. Hạn thanh toán
        pnlFieldHanTT.AutoSize = true;
        pnlFieldHanTT.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldHanTT.Dock = DockStyle.Fill;
        pnlFieldHanTT.Margin = new Padding(0, 0, 0, 10);

        lblHanTT.AutoSize = true;
        lblHanTT.Dock = DockStyle.Top;
        lblHanTT.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblHanTT.ForeColor = Color.FromArgb(30, 41, 59);
        lblHanTT.Padding = new Padding(0, 0, 0, 4);
        lblHanTT.Text = "Hạn thanh toán hóa đơn (*)";

        dtpHanThanhToan.CustomFormat = "dd/MM/yyyy";
        dtpHanThanhToan.Dock = DockStyle.Top;
        dtpHanThanhToan.Font = new Font("Segoe UI", 10F);
        dtpHanThanhToan.Format = DateTimePickerFormat.Custom;

        pnlFieldHanTT.Controls.Add(dtpHanThanhToan);
        pnlFieldHanTT.Controls.Add(lblHanTT);

        // 7. Ghi chú trạng thái
        lblGhiChuTrangThai.AutoSize = true;
        lblGhiChuTrangThai.Dock = DockStyle.Fill;
        lblGhiChuTrangThai.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblGhiChuTrangThai.ForeColor = Color.FromArgb(21, 128, 61);
        lblGhiChuTrangThai.Margin = new Padding(0, 2, 0, 4);
        lblGhiChuTrangThai.Text = "● Trạng thái mở mới: Đang mở (DangMo)";

        tlpForm.Controls.Add(pnlFieldThang, 0, 0);
        tlpForm.Controls.Add(pnlFieldNam, 0, 1);
        tlpForm.Controls.Add(pnlFieldMaKy, 0, 2);
        tlpForm.Controls.Add(pnlFieldNgayBD, 0, 3);
        tlpForm.Controls.Add(pnlFieldNgayKT, 0, 4);
        tlpForm.Controls.Add(pnlFieldHanTT, 0, 5);
        tlpForm.Controls.Add(lblGhiChuTrangThai, 0, 6);

        // frmKyGhiChiSoDialog
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(490, 560);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmKyGhiChiSoDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Kỳ ghi chỉ số";
        Load += frmKyGhiChiSoDialog_Load;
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
        pnlFieldThang.ResumeLayout(false);
        pnlFieldThang.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudThang).EndInit();
        pnlFieldNam.ResumeLayout(false);
        pnlFieldNam.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudNam).EndInit();
        pnlFieldMaKy.ResumeLayout(false);
        pnlFieldMaKy.PerformLayout();
        pnlFieldNgayBD.ResumeLayout(false);
        pnlFieldNgayBD.PerformLayout();
        pnlFieldNgayKT.ResumeLayout(false);
        pnlFieldNgayKT.PerformLayout();
        pnlFieldHanTT.ResumeLayout(false);
        pnlFieldHanTT.PerformLayout();
        ResumeLayout(false);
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
    private Panel pnlFieldThang;
    private Label lblThang;
    private NumericUpDown nudThang;
    private Panel pnlFieldNam;
    private Label lblNam;
    private NumericUpDown nudNam;
    private Panel pnlFieldMaKy;
    private Label lblMaKy;
    private TextBox txtMaKy;
    private Panel pnlFieldNgayBD;
    private Label lblNgayBD;
    private DateTimePicker dtpNgayBatDau;
    private Panel pnlFieldNgayKT;
    private Label lblNgayKT;
    private DateTimePicker dtpNgayKetThuc;
    private Panel pnlFieldHanTT;
    private Label lblHanTT;
    private DateTimePicker dtpHanThanhToan;
    private Label lblGhiChuTrangThai;
}
