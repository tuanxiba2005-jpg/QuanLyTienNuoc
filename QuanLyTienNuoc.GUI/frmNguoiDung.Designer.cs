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

        // pnlToolbar
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Controls.Add(flpFilterLeft);
        pnlToolbar.Controls.Add(flpActionsRight);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Height = 64;
        pnlToolbar.Padding = new Padding(14, 12, 14, 10);

        // flpFilterLeft
        flpFilterLeft.AutoSize = true;
        flpFilterLeft.Dock = DockStyle.Left;
        flpFilterLeft.FlowDirection = FlowDirection.LeftToRight;
        flpFilterLeft.WrapContents = false;

        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTim.ForeColor = Color.FromArgb(51, 65, 85);
        lblTim.Margin = new Padding(0, 8, 6, 0);
        lblTim.Text = "Từ khóa:";

        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Margin = new Padding(0, 4, 10, 0);
        txtTimKiem.PlaceholderText = "Tài khoản, họ tên, SĐT...";
        txtTimKiem.Size = new Size(175, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        lblLocVaiTro.AutoSize = true;
        lblLocVaiTro.Font = new Font("Segoe UI", 9.25F);
        lblLocVaiTro.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocVaiTro.Margin = new Padding(0, 8, 5, 0);
        lblLocVaiTro.Text = "Vai trò:";

        cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocVaiTro.Font = new Font("Segoe UI", 9.5F);
        cboLocVaiTro.Margin = new Padding(0, 4, 10, 0);
        cboLocVaiTro.Size = new Size(148, 25);
        cboLocVaiTro.SelectedIndexChanged += Filter_Changed;

        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Margin = new Padding(0, 8, 5, 0);
        lblLocTrangThai.Text = "TT:";

        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Margin = new Padding(0, 4, 10, 0);
        cboLocTrangThai.Size = new Size(122, 25);
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Margin = new Padding(0, 1, 6, 0);
        btnTimKiem.MinimumSize = new Size(82, 34);
        btnTimKiem.Padding = new Padding(10, 0, 10, 0);
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;

        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Margin = new Padding(0, 1, 0, 0);
        btnTaiLai.MinimumSize = new Size(76, 34);
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        flpFilterLeft.Controls.Add(lblTim);
        flpFilterLeft.Controls.Add(txtTimKiem);
        flpFilterLeft.Controls.Add(lblLocVaiTro);
        flpFilterLeft.Controls.Add(cboLocVaiTro);
        flpFilterLeft.Controls.Add(lblLocTrangThai);
        flpFilterLeft.Controls.Add(cboLocTrangThai);
        flpFilterLeft.Controls.Add(btnTimKiem);
        flpFilterLeft.Controls.Add(btnTaiLai);

        // flpActionsRight (các nút AutoSize tự giãn theo độ dài chữ ở mọi mức DPI, không bao giờ khuyết chữ)
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Dock = DockStyle.Right;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.WrapContents = false;

        btnThemMoi.AutoSize = true;
        btnThemMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnThemMoi.Margin = new Padding(0, 1, 8, 0);
        btnThemMoi.MinimumSize = new Size(110, 34);
        btnThemMoi.Padding = new Padding(12, 0, 12, 0);
        btnThemMoi.Text = "+ Thêm mới";
        btnThemMoi.Click += btnThemMoi_Click;

        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Margin = new Padding(0, 1, 8, 0);
        btnSua.MinimumSize = new Size(84, 34);
        btnSua.Padding = new Padding(12, 0, 12, 0);
        btnSua.Text = "✏️ Sửa";
        btnSua.Click += btnSua_Click;

        btnKhoaMo.AutoSize = true;
        btnKhoaMo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnKhoaMo.Margin = new Padding(0, 1, 8, 0);
        btnKhoaMo.MinimumSize = new Size(138, 34);
        btnKhoaMo.Padding = new Padding(12, 0, 12, 0);
        btnKhoaMo.Text = "🔒 Khóa tài khoản";
        btnKhoaMo.Click += btnKhoaMo_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0, 1, 0, 0);
        btnXuatExcel.MinimumSize = new Size(116, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        flpActionsRight.Controls.Add(btnThemMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnKhoaMo);
        flpActionsRight.Controls.Add(btnXuatExcel);

        // pnlContentWrap
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Padding = new Padding(14);

        // pnlTableCard
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvNguoiDung);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;

        // dgvNguoiDung
        dgvNguoiDung.Dock = DockStyle.Fill;
        dgvNguoiDung.SelectionChanged += dgvNguoiDung_SelectionChanged;
        dgvNguoiDung.CellDoubleClick += dgvNguoiDung_CellDoubleClick;
        dgvNguoiDung.ColumnHeaderMouseClick += dgvNguoiDung_ColumnHeaderMouseClick;

        // pagination
        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // frmNguoiDung
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 650);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmNguoiDung";
        Text = "Quản lý Người dùng & Phân quyền";
        Load += frmNguoiDung_Load;
        KeyDown += frmNguoiDung_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        flpActionsRight.ResumeLayout(false);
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
