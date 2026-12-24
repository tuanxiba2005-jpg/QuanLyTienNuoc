namespace QuanLyTienNuoc.GUI;

partial class frmNguoiDung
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
        pnlToolbar = new Panel();
        tlpToolbar = new TableLayoutPanel();
        flpFilterLeft = new FlowLayoutPanel();
        lblTim = new Label();
        txtTimKiem = new TextBox();
        lblLocVaiTro = new Label();
        cboLocVaiTro = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        pnlActionRow = new TableLayoutPanel();
        lblToolbarHint = new Label();
        flpActionsRight = new FlowLayoutPanel();
        btnHienMatKhau = new Button();
        btnThemMoi = new Button();
        btnSua = new Button();
        btnKhoaMo = new Button();
        btnXuatExcel = new Button();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvNguoiDung = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        tlpToolbar.SuspendLayout();
        flpFilterLeft.SuspendLayout();
        pnlActionRow.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).BeginInit();
        SuspendLayout();

        // pnlToolbar
        pnlToolbar.AutoSize = true;
        pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Controls.Add(tlpToolbar);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Padding = new Padding(14, 10, 14, 10);
        pnlToolbar.Size = new Size(1280, 96);
        pnlToolbar.TabIndex = 1;

        // tlpToolbar
        tlpToolbar.AutoSize = true;
        tlpToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpToolbar.ColumnCount = 1;
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpToolbar.Controls.Add(flpFilterLeft, 0, 0);
        tlpToolbar.Controls.Add(pnlActionRow, 0, 1);
        tlpToolbar.Dock = DockStyle.Top;
        tlpToolbar.Location = new Point(14, 10);
        tlpToolbar.Name = "tlpToolbar";
        tlpToolbar.RowCount = 2;
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpToolbar.Size = new Size(1252, 76);
        tlpToolbar.TabIndex = 0;

        // flpFilterLeft
        flpFilterLeft.AutoSize = true;
        flpFilterLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFilterLeft.Controls.Add(lblTim);
        flpFilterLeft.Controls.Add(txtTimKiem);
        flpFilterLeft.Controls.Add(lblLocVaiTro);
        flpFilterLeft.Controls.Add(cboLocVaiTro);
        flpFilterLeft.Controls.Add(lblLocTrangThai);
        flpFilterLeft.Controls.Add(cboLocTrangThai);
        flpFilterLeft.Controls.Add(btnTimKiem);
        flpFilterLeft.Controls.Add(btnTaiLai);
        flpFilterLeft.Dock = DockStyle.Fill;
        flpFilterLeft.Location = new Point(0, 0);
        flpFilterLeft.Margin = new Padding(0, 0, 0, 8);
        flpFilterLeft.Name = "flpFilterLeft";
        flpFilterLeft.Size = new Size(1252, 34);
        flpFilterLeft.TabIndex = 0;

        // lblTim
        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTim.ForeColor = Color.FromArgb(51, 65, 85);
        lblTim.Location = new Point(0, 7);
        lblTim.Margin = new Padding(0, 7, 6, 0);
        lblTim.Name = "lblTim";
        lblTim.Size = new Size(55, 17);
        lblTim.TabIndex = 0;
        lblTim.Text = "Từ khóa:";

        // txtTimKiem
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(61, 4);
        txtTimKiem.Margin = new Padding(0, 4, 12, 0);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Tài khoản, họ tên, SĐT...";
        txtTimKiem.Size = new Size(210, 24);
        txtTimKiem.TabIndex = 1;
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        // lblLocVaiTro
        lblLocVaiTro.AutoSize = true;
        lblLocVaiTro.Font = new Font("Segoe UI", 9.25F);
        lblLocVaiTro.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocVaiTro.Location = new Point(283, 7);
        lblLocVaiTro.Margin = new Padding(0, 7, 6, 0);
        lblLocVaiTro.Name = "lblLocVaiTro";
        lblLocVaiTro.Size = new Size(46, 17);
        lblLocVaiTro.TabIndex = 2;
        lblLocVaiTro.Text = "Vai trò:";

        // cboLocVaiTro
        cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocVaiTro.Font = new Font("Segoe UI", 9.5F);
        cboLocVaiTro.Location = new Point(335, 4);
        cboLocVaiTro.Margin = new Padding(0, 4, 12, 0);
        cboLocVaiTro.Name = "cboLocVaiTro";
        cboLocVaiTro.Size = new Size(205, 24);
        cboLocVaiTro.TabIndex = 3;
        cboLocVaiTro.SelectedIndexChanged += Filter_Changed;

        // lblLocTrangThai
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Location = new Point(552, 7);
        lblLocTrangThai.Margin = new Padding(0, 7, 6, 0);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(65, 17);
        lblLocTrangThai.TabIndex = 4;
        lblLocTrangThai.Text = "Trạng thái:";

        // cboLocTrangThai
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(623, 4);
        cboLocTrangThai.Margin = new Padding(0, 4, 12, 0);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(145, 24);
        cboLocTrangThai.TabIndex = 5;
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        // btnTimKiem
        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Location = new Point(780, 0);
        btnTimKiem.Margin = new Padding(0, 0, 8, 0);
        btnTimKiem.MinimumSize = new Size(92, 34);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Padding = new Padding(10, 0, 10, 0);
        btnTimKiem.Size = new Size(96, 34);
        btnTimKiem.TabIndex = 6;
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnTaiLai
        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Location = new Point(884, 0);
        btnTaiLai.Margin = new Padding(0);
        btnTaiLai.MinimumSize = new Size(80, 34);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Size = new Size(80, 34);
        btnTaiLai.TabIndex = 7;
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        // pnlActionRow
        pnlActionRow.AutoSize = true;
        pnlActionRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionRow.ColumnCount = 2;
        pnlActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlActionRow.Controls.Add(lblToolbarHint, 0, 0);
        pnlActionRow.Controls.Add(flpActionsRight, 1, 0);
        pnlActionRow.Dock = DockStyle.Fill;
        pnlActionRow.Location = new Point(0, 42);
        pnlActionRow.Margin = new Padding(0);
        pnlActionRow.MinimumSize = new Size(0, 36);
        pnlActionRow.Name = "pnlActionRow";
        pnlActionRow.RowCount = 1;
        pnlActionRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlActionRow.Size = new Size(1252, 36);
        pnlActionRow.TabIndex = 1;

        // lblToolbarHint
        lblToolbarHint.AutoEllipsis = true;
        lblToolbarHint.Dock = DockStyle.Fill;
        lblToolbarHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
        lblToolbarHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblToolbarHint.Location = new Point(0, 0);
        lblToolbarHint.Margin = new Padding(0, 0, 8, 0);
        lblToolbarHint.Name = "lblToolbarHint";
        lblToolbarHint.Size = new Size(570, 36);
        lblToolbarHint.TabIndex = 0;
        lblToolbarHint.Text = "💡 Nhấp đúp dòng tài khoản để chỉnh sửa / đặt lại mật khẩu • Bấm 'Hiện mật khẩu' để Admin tra cứu mật khẩu";
        lblToolbarHint.TextAlign = ContentAlignment.MiddleLeft;

        // flpActionsRight
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Controls.Add(btnHienMatKhau);
        flpActionsRight.Controls.Add(btnThemMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnKhoaMo);
        flpActionsRight.Controls.Add(btnXuatExcel);
        flpActionsRight.Dock = DockStyle.Top;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.Location = new Point(578, 0);
        flpActionsRight.Margin = new Padding(0);
        flpActionsRight.Name = "flpActionsRight";
        flpActionsRight.Size = new Size(674, 36);
        flpActionsRight.TabIndex = 1;
        flpActionsRight.WrapContents = false;

        // btnHienMatKhau
        btnHienMatKhau.AutoSize = true;
        btnHienMatKhau.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnHienMatKhau.Location = new Point(0, 0);
        btnHienMatKhau.Margin = new Padding(0, 0, 8, 0);
        btnHienMatKhau.MinimumSize = new Size(138, 36);
        btnHienMatKhau.Name = "btnHienMatKhau";
        btnHienMatKhau.Padding = new Padding(12, 0, 12, 0);
        btnHienMatKhau.Size = new Size(146, 36);
        btnHienMatKhau.TabIndex = 0;
        btnHienMatKhau.Text = "👁 Hiện mật khẩu";
        btnHienMatKhau.Click += btnHienMatKhau_Click;

        // btnThemMoi
        btnThemMoi.AutoSize = true;
        btnThemMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnThemMoi.Location = new Point(154, 0);
        btnThemMoi.Margin = new Padding(0, 0, 8, 0);
        btnThemMoi.MinimumSize = new Size(118, 36);
        btnThemMoi.Name = "btnThemMoi";
        btnThemMoi.Padding = new Padding(12, 0, 12, 0);
        btnThemMoi.Size = new Size(122, 36);
        btnThemMoi.TabIndex = 1;
        btnThemMoi.Text = "+ Thêm mới";
        btnThemMoi.Click += btnThemMoi_Click;

        // btnSua
        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Location = new Point(284, 0);
        btnSua.Margin = new Padding(0, 0, 8, 0);
        btnSua.MinimumSize = new Size(90, 36);
        btnSua.Name = "btnSua";
        btnSua.Padding = new Padding(12, 0, 12, 0);
        btnSua.Size = new Size(92, 36);
        btnSua.TabIndex = 2;
        btnSua.Text = "✏️ Sửa";
        btnSua.Click += btnSua_Click;

        // btnKhoaMo
        btnKhoaMo.AutoSize = true;
        btnKhoaMo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnKhoaMo.Location = new Point(384, 0);
        btnKhoaMo.Margin = new Padding(0, 0, 8, 0);
        btnKhoaMo.MinimumSize = new Size(152, 36);
        btnKhoaMo.Name = "btnKhoaMo";
        btnKhoaMo.Padding = new Padding(12, 0, 12, 0);
        btnKhoaMo.Size = new Size(160, 36);
        btnKhoaMo.TabIndex = 3;
        btnKhoaMo.Text = "🔒 Khóa tài khoản";
        btnKhoaMo.Click += btnKhoaMo_Click;

        // btnXuatExcel
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Location = new Point(552, 0);
        btnXuatExcel.Margin = new Padding(0);
        btnXuatExcel.MinimumSize = new Size(122, 36);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Size = new Size(122, 36);
        btnXuatExcel.TabIndex = 4;
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        // pnlContentWrap
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Location = new Point(0, 96);
        pnlContentWrap.Name = "pnlContentWrap";
        pnlContentWrap.Padding = new Padding(14, 14, 14, 14);
        pnlContentWrap.Size = new Size(1280, 644);
        pnlContentWrap.TabIndex = 0;

        // pnlTableCard
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvNguoiDung);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;
        pnlTableCard.Location = new Point(14, 14);
        pnlTableCard.Name = "pnlTableCard";
        pnlTableCard.Size = new Size(1252, 616);
        pnlTableCard.TabIndex = 0;

        // dgvNguoiDung
        dgvNguoiDung.ColumnHeadersHeight = 32;
        dgvNguoiDung.Dock = DockStyle.Fill;
        dgvNguoiDung.Location = new Point(0, 0);
        dgvNguoiDung.Name = "dgvNguoiDung";
        dgvNguoiDung.RowHeadersWidth = 51;
        dgvNguoiDung.Size = new Size(1252, 566);
        dgvNguoiDung.TabIndex = 0;
        dgvNguoiDung.CellDoubleClick += dgvNguoiDung_CellDoubleClick;
        dgvNguoiDung.CellFormatting += dgvNguoiDung_CellFormatting;
        dgvNguoiDung.ColumnHeaderMouseClick += dgvNguoiDung_ColumnHeaderMouseClick;
        dgvNguoiDung.SelectionChanged += dgvNguoiDung_SelectionChanged;

        // pagination
        pagination.BackColor = Color.White;
        pagination.Dock = DockStyle.Bottom;
        pagination.Location = new Point(0, 566);
        pagination.Name = "pagination";
        pagination.Padding = new Padding(14, 6, 14, 6);
        pagination.Size = new Size(1252, 50);
        pagination.TabIndex = 1;
        pagination.PageChanged += pagination_PageChanged;

        // frmNguoiDung
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1280, 740);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmNguoiDung";
        Text = "Quản lý Người dùng & Phân quyền";
        Load += frmNguoiDung_Load;
        KeyDown += frmNguoiDung_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        tlpToolbar.ResumeLayout(false);
        tlpToolbar.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        pnlActionRow.ResumeLayout(false);
        pnlActionRow.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlContentWrap.ResumeLayout(false);
        pnlTableCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlToolbar = null!;
    private TableLayoutPanel tlpToolbar = null!;
    private FlowLayoutPanel flpFilterLeft = null!;
    private Label lblTim = null!;
    private TextBox txtTimKiem = null!;
    private Label lblLocVaiTro = null!;
    private ComboBox cboLocVaiTro = null!;
    private Label lblLocTrangThai = null!;
    private ComboBox cboLocTrangThai = null!;
    private Button btnTimKiem = null!;
    private Button btnTaiLai = null!;
    private TableLayoutPanel pnlActionRow = null!;
    private Label lblToolbarHint = null!;
    private FlowLayoutPanel flpActionsRight = null!;
    private Button btnHienMatKhau = null!;
    private Button btnThemMoi = null!;
    private Button btnSua = null!;
    private Button btnKhoaMo = null!;
    private Button btnXuatExcel = null!;
    private Panel pnlContentWrap = null!;
    private Panel pnlTableCard = null!;
    private DataGridView dgvNguoiDung = null!;
    private PaginationControl pagination = null!;
}
