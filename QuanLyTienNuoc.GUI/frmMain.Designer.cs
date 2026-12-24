namespace QuanLyTienNuoc.GUI;

partial class frmMain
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
        components = new System.ComponentModel.Container();
        tlpBrandHeader = new TableLayoutPanel();
        flpBrandLeft = new FlowLayoutPanel();
        lblAppBrand = new Label();
        lblBrandDivider = new Label();
        lblPageTitle = new Label();
        flpUserRight = new FlowLayoutPanel();
        lblCurrentUser = new Label();
        lblCurrentRole = new Label();
        lblClock = new Label();
        btnDoiMatKhau = new Button();
        btnDangXuat = new Button();
        flpMenu = new FlowLayoutPanel();
        pnlNavAccent = new Panel();
        pnlContent = new Panel();
        tmrClock = new System.Windows.Forms.Timer(components);
        tlpBrandHeader.SuspendLayout();
        flpBrandLeft.SuspendLayout();
        flpUserRight.SuspendLayout();
        SuspendLayout();

        // tlpBrandHeader
        tlpBrandHeader.AutoSize = true;
        tlpBrandHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpBrandHeader.BackColor = Color.FromArgb(12, 19, 36);
        tlpBrandHeader.ColumnCount = 2;
        tlpBrandHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBrandHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpBrandHeader.Controls.Add(flpBrandLeft, 0, 0);
        tlpBrandHeader.Controls.Add(flpUserRight, 1, 0);
        tlpBrandHeader.Dock = DockStyle.Top;
        tlpBrandHeader.Location = new Point(0, 0);
        tlpBrandHeader.MinimumSize = new Size(0, 46);
        tlpBrandHeader.Name = "tlpBrandHeader";
        tlpBrandHeader.Padding = new Padding(16, 6, 16, 6);
        tlpBrandHeader.RowCount = 1;
        tlpBrandHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpBrandHeader.Size = new Size(1280, 46);
        tlpBrandHeader.TabIndex = 0;

        // flpBrandLeft
        flpBrandLeft.Anchor = AnchorStyles.Left;
        flpBrandLeft.AutoSize = true;
        flpBrandLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpBrandLeft.Controls.Add(lblAppBrand);
        flpBrandLeft.Controls.Add(lblBrandDivider);
        flpBrandLeft.Controls.Add(lblPageTitle);
        flpBrandLeft.Location = new Point(16, 9);
        flpBrandLeft.Margin = new Padding(0);
        flpBrandLeft.Name = "flpBrandLeft";
        flpBrandLeft.Size = new Size(460, 28);
        flpBrandLeft.TabIndex = 0;
        flpBrandLeft.WrapContents = false;

        // lblAppBrand
        lblAppBrand.AutoSize = true;
        lblAppBrand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblAppBrand.ForeColor = Color.FromArgb(56, 189, 248);
        lblAppBrand.Location = new Point(0, 2);
        lblAppBrand.Margin = new Padding(0, 2, 10, 0);
        lblAppBrand.Name = "lblAppBrand";
        lblAppBrand.Size = new Size(165, 21);
        lblAppBrand.TabIndex = 0;
        lblAppBrand.Text = "💧 CẤP NƯỚC SẠCH";

        // lblBrandDivider
        lblBrandDivider.AutoSize = true;
        lblBrandDivider.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblBrandDivider.ForeColor = Color.FromArgb(71, 85, 105);
        lblBrandDivider.Location = new Point(175, 3);
        lblBrandDivider.Margin = new Padding(0, 3, 10, 0);
        lblBrandDivider.Name = "lblBrandDivider";
        lblBrandDivider.Size = new Size(14, 20);
        lblBrandDivider.TabIndex = 1;
        lblBrandDivider.Text = "|";

        // lblPageTitle
        lblPageTitle.AutoSize = true;
        lblPageTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        lblPageTitle.ForeColor = Color.FromArgb(241, 245, 249);
        lblPageTitle.Location = new Point(199, 4);
        lblPageTitle.Margin = new Padding(0, 4, 0, 0);
        lblPageTitle.Name = "lblPageTitle";
        lblPageTitle.Size = new Size(215, 20);
        lblPageTitle.TabIndex = 2;
        lblPageTitle.Text = "TỔNG QUAN HỆ THỐNG";
        lblPageTitle.UseMnemonic = false;

        // flpUserRight
        flpUserRight.Anchor = AnchorStyles.Right;
        flpUserRight.AutoSize = true;
        flpUserRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpUserRight.Controls.Add(lblCurrentUser);
        flpUserRight.Controls.Add(lblCurrentRole);
        flpUserRight.Controls.Add(lblClock);
        flpUserRight.Controls.Add(btnDoiMatKhau);
        flpUserRight.Controls.Add(btnDangXuat);
        flpUserRight.Location = new Point(620, 7);
        flpUserRight.Margin = new Padding(0);
        flpUserRight.Name = "flpUserRight";
        flpUserRight.Size = new Size(644, 32);
        flpUserRight.TabIndex = 1;
        flpUserRight.WrapContents = false;

        // lblCurrentUser
        lblCurrentUser.AutoSize = true;
        lblCurrentUser.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblCurrentUser.ForeColor = Color.White;
        lblCurrentUser.Location = new Point(0, 7);
        lblCurrentUser.Margin = new Padding(0, 7, 6, 0);
        lblCurrentUser.Name = "lblCurrentUser";
        lblCurrentUser.Size = new Size(90, 17);
        lblCurrentUser.TabIndex = 0;
        lblCurrentUser.Text = "Người dùng";

        // lblCurrentRole
        lblCurrentRole.AutoSize = true;
        lblCurrentRole.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
        lblCurrentRole.ForeColor = Color.FromArgb(148, 163, 184);
        lblCurrentRole.Location = new Point(96, 8);
        lblCurrentRole.Margin = new Padding(0, 8, 12, 0);
        lblCurrentRole.Name = "lblCurrentRole";
        lblCurrentRole.Size = new Size(60, 15);
        lblCurrentRole.TabIndex = 1;
        lblCurrentRole.Text = "• Vai trò";

        // lblClock
        lblClock.AutoSize = true;
        lblClock.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
        lblClock.ForeColor = Color.FromArgb(125, 211, 252);
        lblClock.Location = new Point(168, 8);
        lblClock.Margin = new Padding(0, 8, 14, 0);
        lblClock.Name = "lblClock";
        lblClock.Size = new Size(125, 15);
        lblClock.TabIndex = 2;
        lblClock.Text = "01/01/2026 00:00:00";

        // btnDoiMatKhau
        btnDoiMatKhau.AutoSize = true;
        btnDoiMatKhau.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDoiMatKhau.Location = new Point(307, 1);
        btnDoiMatKhau.Margin = new Padding(0, 1, 8, 1);
        btnDoiMatKhau.MinimumSize = new Size(116, 30);
        btnDoiMatKhau.Name = "btnDoiMatKhau";
        btnDoiMatKhau.Padding = new Padding(10, 0, 10, 0);
        btnDoiMatKhau.Size = new Size(132, 30);
        btnDoiMatKhau.TabIndex = 3;
        btnDoiMatKhau.Text = "🔑 Đổi mật khẩu";
        btnDoiMatKhau.TextAlign = ContentAlignment.MiddleCenter;
        btnDoiMatKhau.Click += btnDoiMatKhau_Click;

        // btnDangXuat
        btnDangXuat.AutoSize = true;
        btnDangXuat.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDangXuat.Location = new Point(447, 1);
        btnDangXuat.Margin = new Padding(0, 1, 0, 1);
        btnDangXuat.MinimumSize = new Size(104, 30);
        btnDangXuat.Name = "btnDangXuat";
        btnDangXuat.Padding = new Padding(10, 0, 10, 0);
        btnDangXuat.Size = new Size(112, 30);
        btnDangXuat.TabIndex = 4;
        btnDangXuat.Text = "🚪 Đăng xuất";
        btnDangXuat.TextAlign = ContentAlignment.MiddleCenter;
        btnDangXuat.Click += btnDangXuat_Click;

        // flpMenu
        flpMenu.AutoSize = true;
        flpMenu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpMenu.BackColor = Color.FromArgb(15, 23, 42);
        flpMenu.Dock = DockStyle.Top;
        flpMenu.FlowDirection = FlowDirection.LeftToRight;
        flpMenu.Location = new Point(0, 46);
        flpMenu.MinimumSize = new Size(0, 46);
        flpMenu.Name = "flpMenu";
        flpMenu.Padding = new Padding(14, 5, 14, 5);
        flpMenu.Size = new Size(1280, 46);
        flpMenu.TabIndex = 1;
        flpMenu.WrapContents = true;

        // pnlNavAccent
        pnlNavAccent.BackColor = Color.FromArgb(2, 132, 199);
        pnlNavAccent.Dock = DockStyle.Top;
        pnlNavAccent.Location = new Point(0, 92);
        pnlNavAccent.Name = "pnlNavAccent";
        pnlNavAccent.Size = new Size(1280, 2);
        pnlNavAccent.TabIndex = 2;

        // pnlContent
        pnlContent.BackColor = Color.FromArgb(241, 245, 249);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 94);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1280, 646);
        pnlContent.TabIndex = 3;

        // tmrClock
        tmrClock.Enabled = true;
        tmrClock.Interval = 1000;
        tmrClock.Tick += tmrClock_Tick;

        // frmMain
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 740);
        Controls.Add(pnlContent);
        Controls.Add(pnlNavAccent);
        Controls.Add(flpMenu);
        Controls.Add(tlpBrandHeader);
        MinimumSize = new Size(1080, 660);
        Name = "frmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Phần mềm Quản lý Tính tiền nước sạch - Client/Server (.NET 8.0)";
        WindowState = FormWindowState.Maximized;
        Load += frmMain_Load;
        FormClosed += frmMain_FormClosed;
        tlpBrandHeader.ResumeLayout(false);
        tlpBrandHeader.PerformLayout();
        flpBrandLeft.ResumeLayout(false);
        flpBrandLeft.PerformLayout();
        flpUserRight.ResumeLayout(false);
        flpUserRight.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private TableLayoutPanel tlpBrandHeader = null!;
    private FlowLayoutPanel flpBrandLeft = null!;
    private Label lblAppBrand = null!;
    private Label lblBrandDivider = null!;
    private Label lblPageTitle = null!;
    private FlowLayoutPanel flpUserRight = null!;
    private Label lblCurrentUser = null!;
    private Label lblCurrentRole = null!;
    private Label lblClock = null!;
    private Button btnDoiMatKhau = null!;
    private Button btnDangXuat = null!;
    private FlowLayoutPanel flpMenu = null!;
    private Panel pnlNavAccent = null!;
    private Panel pnlContent = null!;
    private System.Windows.Forms.Timer tmrClock = null!;
}
