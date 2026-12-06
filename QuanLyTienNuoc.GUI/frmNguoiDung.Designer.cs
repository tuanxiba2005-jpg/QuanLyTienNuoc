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
        flpFilterLeft = new FlowLayoutPanel();
        lblTim = new Label();
        txtTimKiem = new TextBox();
        lblLocVaiTro = new Label();
        cboLocVaiTro = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        flpActionsRight = new FlowLayoutPanel();
        btnThemMoi = new Button();
        btnSua = new Button();
        btnKhoaMo = new Button();
        btnXuatExcel = new Button();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvNguoiDung = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        flpFilterLeft.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).BeginInit();
        SuspendLayout();
        // 
        // pnlToolbar
        // 
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Controls.Add(flpFilterLeft);
        pnlToolbar.Controls.Add(flpActionsRight);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 0);
        pnlToolbar.Margin = new Padding(3, 4, 3, 4);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Padding = new Padding(16, 16, 16, 13);
        pnlToolbar.Size = new Size(1349, 85);
        pnlToolbar.TabIndex = 1;
        pnlToolbar.Paint += pnlToolbar_Paint;
        // 
        // flpFilterLeft
        // 
        flpFilterLeft.AutoSize = true;
        flpFilterLeft.Controls.Add(lblTim);
        flpFilterLeft.Controls.Add(txtTimKiem);
        flpFilterLeft.Controls.Add(lblLocVaiTro);
        flpFilterLeft.Controls.Add(cboLocVaiTro);
        flpFilterLeft.Controls.Add(lblLocTrangThai);
        flpFilterLeft.Controls.Add(cboLocTrangThai);
        flpFilterLeft.Controls.Add(btnTimKiem);
        flpFilterLeft.Controls.Add(btnTaiLai);
        flpFilterLeft.Dock = DockStyle.Left;
        flpFilterLeft.Location = new Point(16, 16);
        flpFilterLeft.Margin = new Padding(3, 4, 3, 4);
        flpFilterLeft.Name = "flpFilterLeft";
        flpFilterLeft.Size = new Size(914, 56);
        flpFilterLeft.TabIndex = 0;
        flpFilterLeft.WrapContents = false;
        // 
        // lblTim
        // 
        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTim.ForeColor = Color.FromArgb(51, 65, 85);
        lblTim.Location = new Point(0, 11);
        lblTim.Margin = new Padding(0, 11, 7, 0);
        lblTim.Name = "lblTim";
        lblTim.Size = new Size(72, 21);
        lblTim.TabIndex = 0;
        lblTim.Text = "Từ khóa:";
        // 
        // txtTimKiem
        // 
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(79, 5);
        txtTimKiem.Margin = new Padding(0, 5, 11, 0);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Tài khoản, họ tên, SĐT...";
        txtTimKiem.Size = new Size(199, 29);
        txtTimKiem.TabIndex = 1;
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;
        // 
        // lblLocVaiTro
        // 
        lblLocVaiTro.AutoSize = true;
        lblLocVaiTro.Font = new Font("Segoe UI", 9.25F);
        lblLocVaiTro.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocVaiTro.Location = new Point(289, 11);
        lblLocVaiTro.Margin = new Padding(0, 11, 6, 0);
        lblLocVaiTro.Name = "lblLocVaiTro";
        lblLocVaiTro.Size = new Size(58, 21);
        lblLocVaiTro.TabIndex = 2;
        lblLocVaiTro.Text = "Vai trò:";
        // 
        // cboLocVaiTro
        // 
        cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocVaiTro.Font = new Font("Segoe UI", 9.5F);
        cboLocVaiTro.Location = new Point(353, 5);
        cboLocVaiTro.Margin = new Padding(0, 5, 11, 0);
        cboLocVaiTro.Name = "cboLocVaiTro";
        cboLocVaiTro.Size = new Size(169, 29);
        cboLocVaiTro.TabIndex = 3;
        cboLocVaiTro.SelectedIndexChanged += Filter_Changed;
        // 
        // lblLocTrangThai
        // 
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Location = new Point(533, 11);
        lblLocTrangThai.Margin = new Padding(0, 11, 6, 0);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(29, 21);
        lblLocTrangThai.TabIndex = 4;
        lblLocTrangThai.Text = "TT:";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(568, 5);
        cboLocTrangThai.Margin = new Padding(0, 5, 11, 0);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(139, 29);
        cboLocTrangThai.TabIndex = 5;
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;
        // 
        // btnTimKiem
        // 
        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Location = new Point(718, 1);
        btnTimKiem.Margin = new Padding(0, 1, 7, 0);
        btnTimKiem.MinimumSize = new Size(94, 45);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Padding = new Padding(11, 0, 11, 0);
        btnTimKiem.Size = new Size(102, 45);
        btnTimKiem.TabIndex = 6;
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnTaiLai
        // 
        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Location = new Point(827, 1);
        btnTaiLai.Margin = new Padding(0, 1, 0, 0);
        btnTaiLai.MinimumSize = new Size(87, 45);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Padding = new Padding(11, 0, 11, 0);
        btnTaiLai.Size = new Size(87, 45);
        btnTaiLai.TabIndex = 7;
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;
        // 
        // flpActionsRight
        // 
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Controls.Add(btnThemMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnKhoaMo);
        flpActionsRight.Controls.Add(btnXuatExcel);
        flpActionsRight.Dock = DockStyle.Right;
        flpActionsRight.Location = new Point(770, 16);
        flpActionsRight.Margin = new Padding(3, 4, 3, 4);
        flpActionsRight.Name = "flpActionsRight";
        flpActionsRight.Size = new Size(563, 56);
        flpActionsRight.TabIndex = 1;
        flpActionsRight.WrapContents = false;
        // 
        // btnThemMoi
        // 
        btnThemMoi.AutoSize = true;
        btnThemMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnThemMoi.Location = new Point(0, 1);
        btnThemMoi.Margin = new Padding(0, 1, 9, 0);
        btnThemMoi.MinimumSize = new Size(126, 45);
        btnThemMoi.Name = "btnThemMoi";
        btnThemMoi.Padding = new Padding(14, 0, 14, 0);
        btnThemMoi.Size = new Size(128, 45);
        btnThemMoi.TabIndex = 0;
        btnThemMoi.Text = "+ Thêm mới";
        btnThemMoi.Click += btnThemMoi_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Location = new Point(137, 1);
        btnSua.Margin = new Padding(0, 1, 9, 0);
        btnSua.MinimumSize = new Size(96, 45);
        btnSua.Name = "btnSua";
        btnSua.Padding = new Padding(14, 0, 14, 0);
        btnSua.Size = new Size(97, 45);
        btnSua.TabIndex = 1;
        btnSua.Text = "✏️ Sửa";
        btnSua.Click += btnSua_Click;
        // 
        // btnKhoaMo
        // 
        btnKhoaMo.AutoSize = true;
        btnKhoaMo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnKhoaMo.Location = new Point(243, 1);
        btnKhoaMo.Margin = new Padding(0, 1, 9, 0);
        btnKhoaMo.MinimumSize = new Size(158, 45);
        btnKhoaMo.Name = "btnKhoaMo";
        btnKhoaMo.Padding = new Padding(14, 0, 14, 0);
        btnKhoaMo.Size = new Size(171, 45);
        btnKhoaMo.TabIndex = 2;
        btnKhoaMo.Text = "🔒 Khóa tài khoản";
        btnKhoaMo.Click += btnKhoaMo_Click;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Location = new Point(423, 1);
        btnXuatExcel.Margin = new Padding(0, 1, 0, 0);
        btnXuatExcel.MinimumSize = new Size(133, 45);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Padding = new Padding(14, 0, 14, 0);
        btnXuatExcel.Size = new Size(140, 45);
        btnXuatExcel.TabIndex = 3;
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;
        // 
        // pnlContentWrap
        // 
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Location = new Point(0, 85);
        pnlContentWrap.Margin = new Padding(3, 4, 3, 4);
        pnlContentWrap.Name = "pnlContentWrap";
        pnlContentWrap.Padding = new Padding(16, 19, 16, 19);
        pnlContentWrap.Size = new Size(1349, 782);
        pnlContentWrap.TabIndex = 0;
        // 
        // pnlTableCard
        // 
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvNguoiDung);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;
        pnlTableCard.Location = new Point(16, 19);
        pnlTableCard.Margin = new Padding(3, 4, 3, 4);
        pnlTableCard.Name = "pnlTableCard";
        pnlTableCard.Size = new Size(1317, 744);
        pnlTableCard.TabIndex = 0;
        // 
        // dgvNguoiDung
        // 
        dgvNguoiDung.ColumnHeadersHeight = 29;
        dgvNguoiDung.Dock = DockStyle.Fill;
        dgvNguoiDung.Location = new Point(0, 0);
        dgvNguoiDung.Margin = new Padding(3, 4, 3, 4);
        dgvNguoiDung.Name = "dgvNguoiDung";
        dgvNguoiDung.RowHeadersWidth = 51;
        dgvNguoiDung.Size = new Size(1317, 683);
        dgvNguoiDung.TabIndex = 0;
        dgvNguoiDung.CellDoubleClick += dgvNguoiDung_CellDoubleClick;
        dgvNguoiDung.ColumnHeaderMouseClick += dgvNguoiDung_ColumnHeaderMouseClick;
        dgvNguoiDung.SelectionChanged += dgvNguoiDung_SelectionChanged;
        // 
        // pagination
        // 
        pagination.BackColor = Color.White;
        pagination.Dock = DockStyle.Bottom;
        pagination.Location = new Point(0, 683);
        pagination.Margin = new Padding(3, 4, 3, 4);
        pagination.Name = "pagination";
        pagination.Padding = new Padding(16, 8, 16, 8);
        pagination.Size = new Size(1317, 61);
        pagination.TabIndex = 1;
        pagination.PageChanged += pagination_PageChanged;
        // 
        // frmNguoiDung
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1349, 867);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Margin = new Padding(3, 4, 3, 4);
        Name = "frmNguoiDung";
        Text = "Quản lý Người dùng & Phân quyền";
        Load += frmNguoiDung_Load;
        KeyDown += frmNguoiDung_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlContentWrap.ResumeLayout(false);
        pnlTableCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private FlowLayoutPanel flpFilterLeft;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocVaiTro;
    private ComboBox cboLocVaiTro;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private FlowLayoutPanel flpActionsRight;
    private Button btnThemMoi;
    private Button btnSua;
    private Button btnKhoaMo;
    private Button btnXuatExcel;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvNguoiDung;
    private PaginationControl pagination;
}
