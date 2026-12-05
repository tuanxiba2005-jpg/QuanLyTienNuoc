namespace QuanLyTienNuoc.GUI;

partial class frmThayDongHoDialog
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
        btnLapBienBan = new Button();
        pnlBody = new Panel();
        tlpForm = new TableLayoutPanel();
        pnlFieldKy = new Panel();
        lblKy = new Label();
        cboKyGhiChiSo = new ComboBox();
        pnlFieldKH = new Panel();
        lblKH = new Label();
        cboKhachHang = new ComboBox();
        pnlFieldDHCu = new Panel();
        lblDHCu = new Label();
        txtDongHoCuInfo = new TextBox();
        pnlFieldCSChotCu = new Panel();
        lblCSChotCu = new Label();
        nudChiSoChotCu = new NumericUpDown();
        pnlFieldSeriMoi = new Panel();
        lblSeriMoi = new Label();
        txtSoSeriMoi = new TextBox();
        pnlFieldSoChuSoMoi = new Panel();
        lblSoChuSoMoi = new Label();
        cboSoChuSoMoi = new ComboBox();
        pnlFieldCSDauMoi = new Panel();
        lblCSDauMoi = new Label();
        nudChiSoDauMoi = new NumericUpDown();
        pnlFieldNgayThay = new Panel();
        lblNgayThay = new Label();
        dtpNgayThay = new DateTimePicker();
        pnlFieldLyDo = new Panel();
        lblLyDo = new Label();
        txtLyDo = new TextBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldKy.SuspendLayout();
        pnlFieldKH.SuspendLayout();
        pnlFieldDHCu.SuspendLayout();
        pnlFieldCSChotCu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoChotCu).BeginInit();
        pnlFieldSeriMoi.SuspendLayout();
        pnlFieldSoChuSoMoi.SuspendLayout();
        pnlFieldCSDauMoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoDauMoi).BeginInit();
        pnlFieldNgayThay.SuspendLayout();
        pnlFieldLyDo.SuspendLayout();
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
        lblDialogTitle.Text = "LẬP BIÊN BẢN THAY ĐỒNG HỒ GIỮA KỲ";

        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Text = "Chốt chỉ số đồng hồ cũ và kích hoạt đồng hồ mới trong 1 giao dịch SqlTransaction";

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

        btnLapBienBan.AutoSize = true;
        btnLapBienBan.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLapBienBan.Margin = new Padding(0, 0, 10, 0);
        btnLapBienBan.MinimumSize = new Size(175, 38);
        btnLapBienBan.Padding = new Padding(16, 0, 16, 0);
        btnLapBienBan.Text = "💾 Lập biên bản thay thế";
        btnLapBienBan.Click += btnLapBienBan_Click;

        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLapBienBan);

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
        tlpForm.RowCount = 9;
        for (int i = 0; i < 9; i++)
        {
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        // 1. Kỳ ghi chỉ số
        pnlFieldKy.AutoSize = true;
        pnlFieldKy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldKy.Dock = DockStyle.Fill;
        pnlFieldKy.Margin = new Padding(0, 0, 0, 9);

        lblKy.AutoSize = true;
        lblKy.Dock = DockStyle.Top;
        lblKy.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKy.ForeColor = Color.FromArgb(30, 41, 59);
        lblKy.Padding = new Padding(0, 0, 0, 3);
        lblKy.Text = "Kỳ ghi chỉ số đang mở (*)";

        cboKyGhiChiSo.Dock = DockStyle.Top;
        cboKyGhiChiSo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKyGhiChiSo.Font = new Font("Segoe UI", 10F);

        pnlFieldKy.Controls.Add(cboKyGhiChiSo);
        pnlFieldKy.Controls.Add(lblKy);

        // 2. Khách hàng
        pnlFieldKH.AutoSize = true;
        pnlFieldKH.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldKH.Dock = DockStyle.Fill;
        pnlFieldKH.Margin = new Padding(0, 0, 0, 9);

        lblKH.AutoSize = true;
        lblKH.Dock = DockStyle.Top;
        lblKH.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKH.ForeColor = Color.FromArgb(30, 41, 59);
        lblKH.Padding = new Padding(0, 0, 0, 3);
        lblKH.Text = "Khách hàng cần thay đồng hồ (*)";

        cboKhachHang.Dock = DockStyle.Top;
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.Font = new Font("Segoe UI", 10F);
        cboKhachHang.SelectedIndexChanged += cboKhachHang_SelectedIndexChanged;

        pnlFieldKH.Controls.Add(cboKhachHang);
        pnlFieldKH.Controls.Add(lblKH);

        // 3. Đồng hồ cũ hiện tại
        pnlFieldDHCu.AutoSize = true;
        pnlFieldDHCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldDHCu.Dock = DockStyle.Fill;
        pnlFieldDHCu.Margin = new Padding(0, 0, 0, 9);

        lblDHCu.AutoSize = true;
        lblDHCu.Dock = DockStyle.Top;
        lblDHCu.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblDHCu.ForeColor = Color.FromArgb(30, 41, 59);
        lblDHCu.Padding = new Padding(0, 0, 0, 3);
        lblDHCu.Text = "Thông tin đồng hồ cũ đang gắn trên khách hàng";

        txtDongHoCuInfo.BackColor = Color.FromArgb(226, 232, 240);
        txtDongHoCuInfo.Dock = DockStyle.Top;
        txtDongHoCuInfo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        txtDongHoCuInfo.ForeColor = Color.FromArgb(30, 58, 138);
        txtDongHoCuInfo.ReadOnly = true;

        pnlFieldDHCu.Controls.Add(txtDongHoCuInfo);
        pnlFieldDHCu.Controls.Add(lblDHCu);

        // 4. Chỉ số chốt đồng hồ cũ
        pnlFieldCSChotCu.AutoSize = true;
        pnlFieldCSChotCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldCSChotCu.Dock = DockStyle.Fill;
        pnlFieldCSChotCu.Margin = new Padding(0, 0, 0, 9);

        lblCSChotCu.AutoSize = true;
        lblCSChotCu.Dock = DockStyle.Top;
        lblCSChotCu.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblCSChotCu.ForeColor = Color.FromArgb(30, 41, 59);
        lblCSChotCu.Padding = new Padding(0, 0, 0, 3);
        lblCSChotCu.Text = "Chỉ số chốt cuối cùng của đồng hồ cũ (m³) (*)";

        nudChiSoChotCu.Dock = DockStyle.Top;
        nudChiSoChotCu.Font = new Font("Segoe UI", 10F);
        nudChiSoChotCu.Maximum = 999999;
        nudChiSoChotCu.Minimum = 0;

        pnlFieldCSChotCu.Controls.Add(nudChiSoChotCu);
        pnlFieldCSChotCu.Controls.Add(lblCSChotCu);

        // 5. Số Seri đồng hồ mới
        pnlFieldSeriMoi.AutoSize = true;
        pnlFieldSeriMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSeriMoi.Dock = DockStyle.Fill;
        pnlFieldSeriMoi.Margin = new Padding(0, 0, 0, 9);

        lblSeriMoi.AutoSize = true;
        lblSeriMoi.Dock = DockStyle.Top;
        lblSeriMoi.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSeriMoi.ForeColor = Color.FromArgb(30, 41, 59);
        lblSeriMoi.Padding = new Padding(0, 0, 0, 3);
        lblSeriMoi.Text = "Số Seri đồng hồ mới lắp thay thế (*)";

        txtSoSeriMoi.CharacterCasing = CharacterCasing.Upper;
        txtSoSeriMoi.Dock = DockStyle.Top;
        txtSoSeriMoi.Font = new Font("Segoe UI", 10F);
        txtSoSeriMoi.PlaceholderText = "VD: DH2026-M01";

        pnlFieldSeriMoi.Controls.Add(txtSoSeriMoi);
        pnlFieldSeriMoi.Controls.Add(lblSeriMoi);

        // 6. Số chữ số đồng hồ mới
        pnlFieldSoChuSoMoi.AutoSize = true;
        pnlFieldSoChuSoMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSoChuSoMoi.Dock = DockStyle.Fill;
        pnlFieldSoChuSoMoi.Margin = new Padding(0, 0, 0, 9);

        lblSoChuSoMoi.AutoSize = true;
        lblSoChuSoMoi.Dock = DockStyle.Top;
        lblSoChuSoMoi.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSoChuSoMoi.ForeColor = Color.FromArgb(30, 41, 59);
        lblSoChuSoMoi.Padding = new Padding(0, 0, 0, 3);
        lblSoChuSoMoi.Text = "Số chữ số bộ đếm đồng hồ mới (*)";

        cboSoChuSoMoi.Dock = DockStyle.Top;
        cboSoChuSoMoi.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSoChuSoMoi.Font = new Font("Segoe UI", 10F);
        cboSoChuSoMoi.Items.AddRange(["4", "5", "6"]);

        pnlFieldSoChuSoMoi.Controls.Add(cboSoChuSoMoi);
        pnlFieldSoChuSoMoi.Controls.Add(lblSoChuSoMoi);

        // 7. Chỉ số đầu đồng hồ mới
        pnlFieldCSDauMoi.AutoSize = true;
        pnlFieldCSDauMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldCSDauMoi.Dock = DockStyle.Fill;
        pnlFieldCSDauMoi.Margin = new Padding(0, 0, 0, 9);

        lblCSDauMoi.AutoSize = true;
        lblCSDauMoi.Dock = DockStyle.Top;
        lblCSDauMoi.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblCSDauMoi.ForeColor = Color.FromArgb(30, 41, 59);
        lblCSDauMoi.Padding = new Padding(0, 0, 0, 3);
        lblCSDauMoi.Text = "Chỉ số khởi tạo ban đầu đồng hồ mới (m³) (*)";

        nudChiSoDauMoi.Dock = DockStyle.Top;
        nudChiSoDauMoi.Font = new Font("Segoe UI", 10F);
        nudChiSoDauMoi.Maximum = 999999;
        nudChiSoDauMoi.Minimum = 0;

        pnlFieldCSDauMoi.Controls.Add(nudChiSoDauMoi);
        pnlFieldCSDauMoi.Controls.Add(lblCSDauMoi);

        // 8. Ngày thay
        pnlFieldNgayThay.AutoSize = true;
        pnlFieldNgayThay.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayThay.Dock = DockStyle.Fill;
        pnlFieldNgayThay.Margin = new Padding(0, 0, 0, 9);

        lblNgayThay.AutoSize = true;
        lblNgayThay.Dock = DockStyle.Top;
        lblNgayThay.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayThay.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayThay.Padding = new Padding(0, 0, 0, 3);
        lblNgayThay.Text = "Ngày thay thế thực tế (*)";

        dtpNgayThay.CustomFormat = "dd/MM/yyyy";
        dtpNgayThay.Dock = DockStyle.Top;
        dtpNgayThay.Font = new Font("Segoe UI", 10F);
        dtpNgayThay.Format = DateTimePickerFormat.Custom;

        pnlFieldNgayThay.Controls.Add(dtpNgayThay);
        pnlFieldNgayThay.Controls.Add(lblNgayThay);

        // 9. Lý do thay
        pnlFieldLyDo.AutoSize = true;
        pnlFieldLyDo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldLyDo.Dock = DockStyle.Fill;
        pnlFieldLyDo.Margin = new Padding(0, 0, 0, 4);

        lblLyDo.AutoSize = true;
        lblLyDo.Dock = DockStyle.Top;
        lblLyDo.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblLyDo.ForeColor = Color.FromArgb(30, 41, 59);
        lblLyDo.Padding = new Padding(0, 0, 0, 3);
        lblLyDo.Text = "Lý do thay đồng hồ (*)";

        txtLyDo.Dock = DockStyle.Top;
        txtLyDo.Font = new Font("Segoe UI", 10F);
        txtLyDo.PlaceholderText = "VD: Đồng hồ cũ kẹt kim / hết hạn kiểm định định kỳ...";

        pnlFieldLyDo.Controls.Add(txtLyDo);
        pnlFieldLyDo.Controls.Add(lblLyDo);

        tlpForm.Controls.Add(pnlFieldKy, 0, 0);
        tlpForm.Controls.Add(pnlFieldKH, 0, 1);
        tlpForm.Controls.Add(pnlFieldDHCu, 0, 2);
        tlpForm.Controls.Add(pnlFieldCSChotCu, 0, 3);
        tlpForm.Controls.Add(pnlFieldSeriMoi, 0, 4);
        tlpForm.Controls.Add(pnlFieldSoChuSoMoi, 0, 5);
        tlpForm.Controls.Add(pnlFieldCSDauMoi, 0, 6);
        tlpForm.Controls.Add(pnlFieldNgayThay, 0, 7);
        tlpForm.Controls.Add(pnlFieldLyDo, 0, 8);

        // frmThayDongHoDialog
        AcceptButton = btnLapBienBan;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(550, 660);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmThayDongHoDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lập biên bản Thay đồng hồ giữa kỳ";
        Load += frmThayDongHoDialog_Load;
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
        pnlFieldKy.ResumeLayout(false);
        pnlFieldKy.PerformLayout();
        pnlFieldKH.ResumeLayout(false);
        pnlFieldKH.PerformLayout();
        pnlFieldDHCu.ResumeLayout(false);
        pnlFieldDHCu.PerformLayout();
        pnlFieldCSChotCu.ResumeLayout(false);
        pnlFieldCSChotCu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoChotCu).EndInit();
        pnlFieldSeriMoi.ResumeLayout(false);
        pnlFieldSeriMoi.PerformLayout();
        pnlFieldSoChuSoMoi.ResumeLayout(false);
        pnlFieldSoChuSoMoi.PerformLayout();
        pnlFieldCSDauMoi.ResumeLayout(false);
        pnlFieldCSDauMoi.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoDauMoi).EndInit();
        pnlFieldNgayThay.ResumeLayout(false);
        pnlFieldNgayThay.PerformLayout();
        pnlFieldLyDo.ResumeLayout(false);
        pnlFieldLyDo.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblDialogSub;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnHuy;
    private Button btnLapBienBan;
    private Panel pnlBody;
    private TableLayoutPanel tlpForm;
    private Panel pnlFieldKy;
    private Label lblKy;
    private ComboBox cboKyGhiChiSo;
    private Panel pnlFieldKH;
    private Label lblKH;
    private ComboBox cboKhachHang;
    private Panel pnlFieldDHCu;
    private Label lblDHCu;
    private TextBox txtDongHoCuInfo;
    private Panel pnlFieldCSChotCu;
    private Label lblCSChotCu;
    private NumericUpDown nudChiSoChotCu;
    private Panel pnlFieldSeriMoi;
    private Label lblSeriMoi;
    private TextBox txtSoSeriMoi;
    private Panel pnlFieldSoChuSoMoi;
    private Label lblSoChuSoMoi;
    private ComboBox cboSoChuSoMoi;
    private Panel pnlFieldCSDauMoi;
    private Label lblCSDauMoi;
    private NumericUpDown nudChiSoDauMoi;
    private Panel pnlFieldNgayThay;
    private Label lblNgayThay;
    private DateTimePicker dtpNgayThay;
    private Panel pnlFieldLyDo;
    private Label lblLyDo;
    private TextBox txtLyDo;
}
