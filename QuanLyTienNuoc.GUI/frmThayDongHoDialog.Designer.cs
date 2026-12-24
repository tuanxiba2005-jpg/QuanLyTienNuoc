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
        lblDialogSub = new Label();
        lblDialogTitle = new Label();
        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnHuy = new Button();
        btnLapBienBan = new Button();
        pnlBody = new Panel();
        tlpForm = new TableLayoutPanel();
        pnlFieldKy = new Panel();
        cboKyGhiChiSo = new ComboBox();
        lblKy = new Label();
        pnlFieldKH = new Panel();
        cboKhachHang = new ComboBox();
        lblKH = new Label();
        pnlFieldDHCu = new Panel();
        txtDongHoCuInfo = new TextBox();
        lblDHCu = new Label();
        pnlFieldCSChotCu = new Panel();
        nudChiSoChotCu = new NumericUpDown();
        lblCSChotCu = new Label();
        pnlFieldSeriMoi = new Panel();
        txtSoSeriMoi = new TextBox();
        lblSeriMoi = new Label();
        pnlFieldSoChuSoMoi = new Panel();
        cboSoChuSoMoi = new ComboBox();
        lblSoChuSoMoi = new Label();
        pnlFieldCSDauMoi = new Panel();
        nudChiSoDauMoi = new NumericUpDown();
        lblCSDauMoi = new Label();
        pnlFieldNgayThay = new Panel();
        dtpNgayThay = new DateTimePicker();
        lblNgayThay = new Label();
        pnlFieldLyDo = new Panel();
        txtLyDo = new TextBox();
        lblLyDo = new Label();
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
        pnlHeader.Size = new Size(629, 87);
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
        lblDialogSub.Size = new Size(552, 25);
        lblDialogSub.TabIndex = 0;
        lblDialogSub.Text = "Chốt chỉ số đồng hồ cũ và kích hoạt đồng hồ mới trong 1 giao dịch SqlTransaction";
        // 
        // lblDialogTitle
        // 
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.White;
        lblDialogTitle.Location = new Point(23, 16);
        lblDialogTitle.Name = "lblDialogTitle";
        lblDialogTitle.Size = new Size(400, 30);
        lblDialogTitle.TabIndex = 1;
        lblDialogTitle.Text = "LẬP BIÊN BẢN THAY ĐỒNG HỒ GIỮA KỲ";
        // 
        // pnlFooter
        // 
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 800);
        pnlFooter.Margin = new Padding(3, 4, 3, 4);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(629, 80);
        pnlFooter.TabIndex = 1;
        // 
        // flpFooterButtons
        // 
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLapBienBan);
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Location = new Point(0, 0);
        flpFooterButtons.Margin = new Padding(3, 4, 3, 4);
        flpFooterButtons.Name = "flpFooterButtons";
        flpFooterButtons.Padding = new Padding(23, 13, 23, 16);
        flpFooterButtons.Size = new Size(629, 80);
        flpFooterButtons.TabIndex = 0;
        flpFooterButtons.WrapContents = false;
        // 
        // btnHuy
        // 
        btnHuy.AutoSize = true;
        btnHuy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnHuy.Location = new Point(473, 13);
        btnHuy.Margin = new Padding(0);
        btnHuy.MinimumSize = new Size(110, 51);
        btnHuy.Name = "btnHuy";
        btnHuy.Padding = new Padding(16, 0, 16, 0);
        btnHuy.Size = new Size(110, 51);
        btnHuy.TabIndex = 0;
        btnHuy.Text = "Đóng";
        btnHuy.Click += btnHuy_Click;
        // 
        // btnLapBienBan
        // 
        btnLapBienBan.AutoSize = true;
        btnLapBienBan.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLapBienBan.Location = new Point(239, 13);
        btnLapBienBan.Margin = new Padding(0, 0, 11, 0);
        btnLapBienBan.MinimumSize = new Size(200, 51);
        btnLapBienBan.Name = "btnLapBienBan";
        btnLapBienBan.Padding = new Padding(18, 0, 18, 0);
        btnLapBienBan.Size = new Size(223, 51);
        btnLapBienBan.TabIndex = 1;
        btnLapBienBan.Text = "💾 Lập biên bản thay thế";
        btnLapBienBan.Click += btnLapBienBan_Click;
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
        pnlBody.Size = new Size(629, 713);
        pnlBody.TabIndex = 0;
        // 
        // tlpForm
        // 
        tlpForm.AutoSize = true;
        tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpForm.ColumnCount = 1;
        tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpForm.Controls.Add(pnlFieldKy, 0, 0);
        tlpForm.Controls.Add(pnlFieldKH, 0, 1);
        tlpForm.Controls.Add(pnlFieldDHCu, 0, 2);
        tlpForm.Controls.Add(pnlFieldCSChotCu, 0, 3);
        tlpForm.Controls.Add(pnlFieldSeriMoi, 0, 4);
        tlpForm.Controls.Add(pnlFieldSoChuSoMoi, 0, 5);
        tlpForm.Controls.Add(pnlFieldCSDauMoi, 0, 6);
        tlpForm.Controls.Add(pnlFieldNgayThay, 0, 7);
        tlpForm.Controls.Add(pnlFieldLyDo, 0, 8);
        tlpForm.Dock = DockStyle.Top;
        tlpForm.Location = new Point(23, 19);
        tlpForm.Margin = new Padding(3, 4, 3, 4);
        tlpForm.Name = "tlpForm";
        tlpForm.RowCount = 9;
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.RowStyles.Add(new RowStyle());
        tlpForm.Size = new Size(583, 598);
        tlpForm.TabIndex = 0;
        // 
        // pnlFieldKy
        // 
        pnlFieldKy.AutoSize = true;
        pnlFieldKy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldKy.Controls.Add(cboKyGhiChiSo);
        pnlFieldKy.Controls.Add(lblKy);
        pnlFieldKy.Dock = DockStyle.Fill;
        pnlFieldKy.Location = new Point(0, 0);
        pnlFieldKy.Margin = new Padding(0, 0, 0, 12);
        pnlFieldKy.Name = "pnlFieldKy";
        pnlFieldKy.Size = new Size(583, 56);
        pnlFieldKy.TabIndex = 0;
        // 
        // cboKyGhiChiSo
        // 
        cboKyGhiChiSo.Dock = DockStyle.Top;
        cboKyGhiChiSo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKyGhiChiSo.Font = new Font("Segoe UI", 10F);
        cboKyGhiChiSo.Location = new Point(0, 25);
        cboKyGhiChiSo.Margin = new Padding(3, 4, 3, 4);
        cboKyGhiChiSo.Name = "cboKyGhiChiSo";
        cboKyGhiChiSo.Size = new Size(583, 31);
        cboKyGhiChiSo.TabIndex = 0;
        // 
        // lblKy
        // 
        lblKy.AutoSize = true;
        lblKy.Dock = DockStyle.Top;
        lblKy.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKy.ForeColor = Color.FromArgb(30, 41, 59);
        lblKy.Location = new Point(0, 0);
        lblKy.Name = "lblKy";
        lblKy.Padding = new Padding(0, 0, 0, 4);
        lblKy.Size = new Size(190, 25);
        lblKy.TabIndex = 1;
        lblKy.Text = "Kỳ ghi chỉ số đang mở (*)";
        // 
        // pnlFieldKH
        // 
        pnlFieldKH.AutoSize = true;
        pnlFieldKH.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldKH.Controls.Add(cboKhachHang);
        pnlFieldKH.Controls.Add(lblKH);
        pnlFieldKH.Dock = DockStyle.Fill;
        pnlFieldKH.Location = new Point(0, 68);
        pnlFieldKH.Margin = new Padding(0, 0, 0, 12);
        pnlFieldKH.Name = "pnlFieldKH";
        pnlFieldKH.Size = new Size(583, 56);
        pnlFieldKH.TabIndex = 1;
        // 
        // cboKhachHang
        // 
        cboKhachHang.Dock = DockStyle.Top;
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.Font = new Font("Segoe UI", 10F);
        cboKhachHang.Location = new Point(0, 25);
        cboKhachHang.Margin = new Padding(3, 4, 3, 4);
        cboKhachHang.Name = "cboKhachHang";
        cboKhachHang.Size = new Size(583, 31);
        cboKhachHang.TabIndex = 0;
        cboKhachHang.SelectedIndexChanged += cboKhachHang_SelectedIndexChanged;
        // 
        // lblKH
        // 
        lblKH.AutoSize = true;
        lblKH.Dock = DockStyle.Top;
        lblKH.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKH.ForeColor = Color.FromArgb(30, 41, 59);
        lblKH.Location = new Point(0, 0);
        lblKH.Name = "lblKH";
        lblKH.Padding = new Padding(0, 0, 0, 4);
        lblKH.Size = new Size(245, 25);
        lblKH.TabIndex = 1;
        lblKH.Text = "Khách hàng cần thay đồng hồ (*)";
        // 
        // pnlFieldDHCu
        // 
        pnlFieldDHCu.AutoSize = true;
        pnlFieldDHCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldDHCu.Controls.Add(txtDongHoCuInfo);
        pnlFieldDHCu.Controls.Add(lblDHCu);
        pnlFieldDHCu.Dock = DockStyle.Fill;
        pnlFieldDHCu.Location = new Point(0, 136);
        pnlFieldDHCu.Margin = new Padding(0, 0, 0, 12);
        pnlFieldDHCu.Name = "pnlFieldDHCu";
        pnlFieldDHCu.Size = new Size(583, 54);
        pnlFieldDHCu.TabIndex = 2;
        // 
        // txtDongHoCuInfo
        // 
        txtDongHoCuInfo.BackColor = Color.FromArgb(226, 232, 240);
        txtDongHoCuInfo.Dock = DockStyle.Top;
        txtDongHoCuInfo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        txtDongHoCuInfo.ForeColor = Color.FromArgb(30, 58, 138);
        txtDongHoCuInfo.Location = new Point(0, 25);
        txtDongHoCuInfo.Margin = new Padding(3, 4, 3, 4);
        txtDongHoCuInfo.Name = "txtDongHoCuInfo";
        txtDongHoCuInfo.ReadOnly = true;
        txtDongHoCuInfo.Size = new Size(583, 29);
        txtDongHoCuInfo.TabIndex = 0;
        // 
        // lblDHCu
        // 
        lblDHCu.AutoSize = true;
        lblDHCu.Dock = DockStyle.Top;
        lblDHCu.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblDHCu.ForeColor = Color.FromArgb(30, 41, 59);
        lblDHCu.Location = new Point(0, 0);
        lblDHCu.Name = "lblDHCu";
        lblDHCu.Padding = new Padding(0, 0, 0, 4);
        lblDHCu.Size = new Size(359, 25);
        lblDHCu.TabIndex = 1;
        lblDHCu.Text = "Thông tin đồng hồ cũ đang gắn trên khách hàng";
        // 
        // pnlFieldCSChotCu
        // 
        pnlFieldCSChotCu.AutoSize = true;
        pnlFieldCSChotCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldCSChotCu.Controls.Add(nudChiSoChotCu);
        pnlFieldCSChotCu.Controls.Add(lblCSChotCu);
        pnlFieldCSChotCu.Dock = DockStyle.Fill;
        pnlFieldCSChotCu.Location = new Point(0, 202);
        pnlFieldCSChotCu.Margin = new Padding(0, 0, 0, 12);
        pnlFieldCSChotCu.Name = "pnlFieldCSChotCu";
        pnlFieldCSChotCu.Size = new Size(583, 55);
        pnlFieldCSChotCu.TabIndex = 3;
        // 
        // nudChiSoChotCu
        // 
        nudChiSoChotCu.Dock = DockStyle.Top;
        nudChiSoChotCu.Font = new Font("Segoe UI", 10F);
        nudChiSoChotCu.Location = new Point(0, 25);
        nudChiSoChotCu.Margin = new Padding(3, 4, 3, 4);
        nudChiSoChotCu.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudChiSoChotCu.Name = "nudChiSoChotCu";
        nudChiSoChotCu.Size = new Size(583, 30);
        nudChiSoChotCu.TabIndex = 0;
        // 
        // lblCSChotCu
        // 
        lblCSChotCu.AutoSize = true;
        lblCSChotCu.Dock = DockStyle.Top;
        lblCSChotCu.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblCSChotCu.ForeColor = Color.FromArgb(30, 41, 59);
        lblCSChotCu.Location = new Point(0, 0);
        lblCSChotCu.Name = "lblCSChotCu";
        lblCSChotCu.Padding = new Padding(0, 0, 0, 4);
        lblCSChotCu.Size = new Size(337, 25);
        lblCSChotCu.TabIndex = 1;
        lblCSChotCu.Text = "Chỉ số chốt cuối cùng của đồng hồ cũ (m³) (*)";
        // 
        // pnlFieldSeriMoi
        // 
        pnlFieldSeriMoi.AutoSize = true;
        pnlFieldSeriMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSeriMoi.Controls.Add(txtSoSeriMoi);
        pnlFieldSeriMoi.Controls.Add(lblSeriMoi);
        pnlFieldSeriMoi.Dock = DockStyle.Fill;
        pnlFieldSeriMoi.Location = new Point(0, 269);
        pnlFieldSeriMoi.Margin = new Padding(0, 0, 0, 12);
        pnlFieldSeriMoi.Name = "pnlFieldSeriMoi";
        pnlFieldSeriMoi.Size = new Size(583, 55);
        pnlFieldSeriMoi.TabIndex = 4;
        // 
        // txtSoSeriMoi
        // 
        txtSoSeriMoi.CharacterCasing = CharacterCasing.Upper;
        txtSoSeriMoi.Dock = DockStyle.Top;
        txtSoSeriMoi.Font = new Font("Segoe UI", 10F);
        txtSoSeriMoi.Location = new Point(0, 25);
        txtSoSeriMoi.Margin = new Padding(3, 4, 3, 4);
        txtSoSeriMoi.Name = "txtSoSeriMoi";
        txtSoSeriMoi.PlaceholderText = "VD: DH2026-M01";
        txtSoSeriMoi.Size = new Size(583, 30);
        txtSoSeriMoi.TabIndex = 0;
        // 
        // lblSeriMoi
        // 
        lblSeriMoi.AutoSize = true;
        lblSeriMoi.Dock = DockStyle.Top;
        lblSeriMoi.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSeriMoi.ForeColor = Color.FromArgb(30, 41, 59);
        lblSeriMoi.Location = new Point(0, 0);
        lblSeriMoi.Name = "lblSeriMoi";
        lblSeriMoi.Padding = new Padding(0, 0, 0, 4);
        lblSeriMoi.Size = new Size(269, 25);
        lblSeriMoi.TabIndex = 1;
        lblSeriMoi.Text = "Số Seri đồng hồ mới lắp thay thế (*)";
        // 
        // pnlFieldSoChuSoMoi
        // 
        pnlFieldSoChuSoMoi.AutoSize = true;
        pnlFieldSoChuSoMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSoChuSoMoi.Controls.Add(cboSoChuSoMoi);
        pnlFieldSoChuSoMoi.Controls.Add(lblSoChuSoMoi);
        pnlFieldSoChuSoMoi.Dock = DockStyle.Fill;
        pnlFieldSoChuSoMoi.Location = new Point(0, 336);
        pnlFieldSoChuSoMoi.Margin = new Padding(0, 0, 0, 12);
        pnlFieldSoChuSoMoi.Name = "pnlFieldSoChuSoMoi";
        pnlFieldSoChuSoMoi.Size = new Size(583, 56);
        pnlFieldSoChuSoMoi.TabIndex = 5;
        // 
        // cboSoChuSoMoi
        // 
        cboSoChuSoMoi.Dock = DockStyle.Top;
        cboSoChuSoMoi.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSoChuSoMoi.Font = new Font("Segoe UI", 10F);
        cboSoChuSoMoi.Items.AddRange(new object[] { "4", "5", "6" });
        cboSoChuSoMoi.Location = new Point(0, 25);
        cboSoChuSoMoi.Margin = new Padding(3, 4, 3, 4);
        cboSoChuSoMoi.Name = "cboSoChuSoMoi";
        cboSoChuSoMoi.Size = new Size(583, 31);
        cboSoChuSoMoi.TabIndex = 0;
        // 
        // lblSoChuSoMoi
        // 
        lblSoChuSoMoi.AutoSize = true;
        lblSoChuSoMoi.Dock = DockStyle.Top;
        lblSoChuSoMoi.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSoChuSoMoi.ForeColor = Color.FromArgb(30, 41, 59);
        lblSoChuSoMoi.Location = new Point(0, 0);
        lblSoChuSoMoi.Name = "lblSoChuSoMoi";
        lblSoChuSoMoi.Padding = new Padding(0, 0, 0, 4);
        lblSoChuSoMoi.Size = new Size(261, 25);
        lblSoChuSoMoi.TabIndex = 1;
        lblSoChuSoMoi.Text = "Số chữ số bộ đếm đồng hồ mới (*)";
        // 
        // pnlFieldCSDauMoi
        // 
        pnlFieldCSDauMoi.AutoSize = true;
        pnlFieldCSDauMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldCSDauMoi.Controls.Add(nudChiSoDauMoi);
        pnlFieldCSDauMoi.Controls.Add(lblCSDauMoi);
        pnlFieldCSDauMoi.Dock = DockStyle.Fill;
        pnlFieldCSDauMoi.Location = new Point(0, 404);
        pnlFieldCSDauMoi.Margin = new Padding(0, 0, 0, 12);
        pnlFieldCSDauMoi.Name = "pnlFieldCSDauMoi";
        pnlFieldCSDauMoi.Size = new Size(583, 55);
        pnlFieldCSDauMoi.TabIndex = 6;
        // 
        // nudChiSoDauMoi
        // 
        nudChiSoDauMoi.Dock = DockStyle.Top;
        nudChiSoDauMoi.Font = new Font("Segoe UI", 10F);
        nudChiSoDauMoi.Location = new Point(0, 25);
        nudChiSoDauMoi.Margin = new Padding(3, 4, 3, 4);
        nudChiSoDauMoi.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudChiSoDauMoi.Name = "nudChiSoDauMoi";
        nudChiSoDauMoi.Size = new Size(583, 30);
        nudChiSoDauMoi.TabIndex = 0;
        // 
        // lblCSDauMoi
        // 
        lblCSDauMoi.AutoSize = true;
        lblCSDauMoi.Dock = DockStyle.Top;
        lblCSDauMoi.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblCSDauMoi.ForeColor = Color.FromArgb(30, 41, 59);
        lblCSDauMoi.Location = new Point(0, 0);
        lblCSDauMoi.Name = "lblCSDauMoi";
        lblCSDauMoi.Padding = new Padding(0, 0, 0, 4);
        lblCSDauMoi.Size = new Size(332, 25);
        lblCSDauMoi.TabIndex = 1;
        lblCSDauMoi.Text = "Chỉ số khởi tạo ban đầu đồng hồ mới (m³) (*)";
        // 
        // pnlFieldNgayThay
        // 
        pnlFieldNgayThay.AutoSize = true;
        pnlFieldNgayThay.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayThay.Controls.Add(dtpNgayThay);
        pnlFieldNgayThay.Controls.Add(lblNgayThay);
        pnlFieldNgayThay.Dock = DockStyle.Fill;
        pnlFieldNgayThay.Location = new Point(0, 471);
        pnlFieldNgayThay.Margin = new Padding(0, 0, 0, 12);
        pnlFieldNgayThay.Name = "pnlFieldNgayThay";
        pnlFieldNgayThay.Size = new Size(583, 55);
        pnlFieldNgayThay.TabIndex = 7;
        // 
        // dtpNgayThay
        // 
        dtpNgayThay.CustomFormat = "dd/MM/yyyy";
        dtpNgayThay.Dock = DockStyle.Top;
        dtpNgayThay.Font = new Font("Segoe UI", 10F);
        dtpNgayThay.Format = DateTimePickerFormat.Custom;
        dtpNgayThay.Location = new Point(0, 25);
        dtpNgayThay.Margin = new Padding(3, 4, 3, 4);
        dtpNgayThay.Name = "dtpNgayThay";
        dtpNgayThay.Size = new Size(583, 30);
        dtpNgayThay.TabIndex = 0;
        dtpNgayThay.ValueChanged += dtpNgayThay_ValueChanged;
        // 
        // lblNgayThay
        // 
        lblNgayThay.AutoSize = true;
        lblNgayThay.Dock = DockStyle.Top;
        lblNgayThay.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayThay.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayThay.Location = new Point(0, 0);
        lblNgayThay.Name = "lblNgayThay";
        lblNgayThay.Padding = new Padding(0, 0, 0, 4);
        lblNgayThay.Size = new Size(188, 25);
        lblNgayThay.TabIndex = 1;
        lblNgayThay.Text = "Ngày thay thế thực tế (*)";
        // 
        // pnlFieldLyDo
        // 
        pnlFieldLyDo.AutoSize = true;
        pnlFieldLyDo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldLyDo.Controls.Add(txtLyDo);
        pnlFieldLyDo.Controls.Add(lblLyDo);
        pnlFieldLyDo.Dock = DockStyle.Fill;
        pnlFieldLyDo.Location = new Point(0, 538);
        pnlFieldLyDo.Margin = new Padding(0, 0, 0, 5);
        pnlFieldLyDo.Name = "pnlFieldLyDo";
        pnlFieldLyDo.Size = new Size(583, 55);
        pnlFieldLyDo.TabIndex = 8;
        // 
        // txtLyDo
        // 
        txtLyDo.Dock = DockStyle.Top;
        txtLyDo.Font = new Font("Segoe UI", 10F);
        txtLyDo.Location = new Point(0, 25);
        txtLyDo.Margin = new Padding(3, 4, 3, 4);
        txtLyDo.Name = "txtLyDo";
        txtLyDo.PlaceholderText = "VD: Đồng hồ cũ kẹt kim / hết hạn kiểm định định kỳ...";
        txtLyDo.Size = new Size(583, 30);
        txtLyDo.TabIndex = 0;
        // 
        // lblLyDo
        // 
        lblLyDo.AutoSize = true;
        lblLyDo.Dock = DockStyle.Top;
        lblLyDo.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblLyDo.ForeColor = Color.FromArgb(30, 41, 59);
        lblLyDo.Location = new Point(0, 0);
        lblLyDo.Name = "lblLyDo";
        lblLyDo.Padding = new Padding(0, 0, 0, 4);
        lblLyDo.Size = new Size(171, 25);
        lblLyDo.TabIndex = 1;
        lblLyDo.Text = "Lý do thay đồng hồ (*)";
        // 
        // frmThayDongHoDialog
        // 
        AcceptButton = btnLapBienBan;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(629, 880);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(3, 4, 3, 4);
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
        PerformLayout();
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
