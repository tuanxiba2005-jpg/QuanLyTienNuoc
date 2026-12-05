namespace QuanLyTienNuoc.GUI;

partial class frmKhachHang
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
        flpFilterRow = new FlowLayoutPanel();
        lblTim = new Label();
        txtTimKiem = new TextBox();
        lblLocTuyen = new Label();
        cboLocTuyen = new ComboBox();
        lblLocNhom = new Label();
        cboLocNhom = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        pnlActionRow = new Panel();
        lblToolbarHint = new Label();
        flpActionsRight = new FlowLayoutPanel();
        btnThemMoi = new Button();
        btnSua = new Button();
        btnKhoaMo = new Button();
        btnXuatExcel = new Button();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvKhachHang = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        tlpToolbar.SuspendLayout();
        flpFilterRow.SuspendLayout();
        pnlActionRow.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
        SuspendLayout();

        // pnlToolbar (Thanh công cụ 2 tầng chống tràn ở mọi mức phóng to màn hình 100%-175%)
        pnlToolbar.AutoSize = true;
        pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Controls.Add(tlpToolbar);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Padding = new Padding(14, 10, 14, 8);

        tlpToolbar.AutoSize = true;
        tlpToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpToolbar.ColumnCount = 1;
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpToolbar.Dock = DockStyle.Top;
        tlpToolbar.RowCount = 2;
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Tầng 1: Bộ lọc tra cứu
        flpFilterRow.AutoSize = true;
        flpFilterRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFilterRow.Dock = DockStyle.Fill;
        flpFilterRow.FlowDirection = FlowDirection.LeftToRight;
        flpFilterRow.Margin = new Padding(0, 0, 0, 6);

        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTim.ForeColor = Color.FromArgb(51, 65, 85);
        lblTim.Margin = new Padding(0, 7, 5, 0);
        lblTim.Text = "Từ khóa:";

        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Margin = new Padding(0, 3, 12, 0);
        txtTimKiem.PlaceholderText = "Mã KH, họ tên, địa chỉ, SĐT...";
        txtTimKiem.Size = new Size(195, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        lblLocTuyen.AutoSize = true;
        lblLocTuyen.Font = new Font("Segoe UI", 9.25F);
        lblLocTuyen.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTuyen.Margin = new Padding(0, 7, 5, 0);
        lblLocTuyen.Text = "Tuyến:";

        cboLocTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTuyen.Font = new Font("Segoe UI", 9.5F);
        cboLocTuyen.Margin = new Padding(0, 3, 12, 0);
        cboLocTuyen.Size = new Size(165, 25);
        cboLocTuyen.SelectedIndexChanged += Filter_Changed;

        lblLocNhom.AutoSize = true;
        lblLocNhom.Font = new Font("Segoe UI", 9.25F);
        lblLocNhom.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocNhom.Margin = new Padding(0, 7, 5, 0);
        lblLocNhom.Text = "Đối tượng:";

        cboLocNhom.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocNhom.Font = new Font("Segoe UI", 9.5F);
        cboLocNhom.Margin = new Padding(0, 3, 12, 0);
        cboLocNhom.Size = new Size(155, 25);
        cboLocNhom.SelectedIndexChanged += Filter_Changed;

        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Margin = new Padding(0, 7, 5, 0);
        lblLocTrangThai.Text = "Trạng thái:";

        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Margin = new Padding(0, 3, 12, 0);
        cboLocTrangThai.Size = new Size(130, 25);
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Margin = new Padding(0, 0, 6, 0);
        btnTimKiem.MinimumSize = new Size(84, 32);
        btnTimKiem.Padding = new Padding(10, 0, 10, 0);
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;

        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Margin = new Padding(0);
        btnTaiLai.MinimumSize = new Size(76, 32);
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        flpFilterRow.Controls.Add(lblTim);
        flpFilterRow.Controls.Add(txtTimKiem);
        flpFilterRow.Controls.Add(lblLocTuyen);
        flpFilterRow.Controls.Add(cboLocTuyen);
        flpFilterRow.Controls.Add(lblLocNhom);
        flpFilterRow.Controls.Add(cboLocNhom);
        flpFilterRow.Controls.Add(lblLocTrangThai);
        flpFilterRow.Controls.Add(cboLocTrangThai);
        flpFilterRow.Controls.Add(btnTimKiem);
        flpFilterRow.Controls.Add(btnTaiLai);

        // Tầng 2: Chỉ dẫn nhanh bên trái + Cụm nút hành động bên phải
        pnlActionRow.AutoSize = true;
        pnlActionRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionRow.Dock = DockStyle.Fill;
        pnlActionRow.Margin = new Padding(0);

        lblToolbarHint.AutoSize = true;
        lblToolbarHint.Dock = DockStyle.Left;
        lblToolbarHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
        lblToolbarHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblToolbarHint.Padding = new Padding(0, 9, 0, 0);
        lblToolbarHint.Text = "💡 Nhấp đúp dòng khách hàng để sửa nhanh hồ sơ • Bấm tiêu đề cột để sắp xếp";

        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Dock = DockStyle.Right;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.Margin = new Padding(0);
        flpActionsRight.WrapContents = false;

        btnThemMoi.AutoSize = true;
        btnThemMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnThemMoi.Margin = new Padding(0, 0, 8, 0);
        btnThemMoi.MinimumSize = new Size(130, 34);
        btnThemMoi.Padding = new Padding(12, 0, 12, 0);
        btnThemMoi.Text = "+ Thêm khách hàng";
        btnThemMoi.Click += btnThemMoi_Click;

        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Margin = new Padding(0, 0, 8, 0);
        btnSua.MinimumSize = new Size(96, 34);
        btnSua.Padding = new Padding(12, 0, 12, 0);
        btnSua.Text = "✏️ Sửa hồ sơ";
        btnSua.Click += btnSua_Click;

        btnKhoaMo.AutoSize = true;
        btnKhoaMo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnKhoaMo.Margin = new Padding(0, 0, 8, 0);
        btnKhoaMo.MinimumSize = new Size(140, 34);
        btnKhoaMo.Padding = new Padding(12, 0, 12, 0);
        btnKhoaMo.Text = "🔒 Ngừng cấp nước";
        btnKhoaMo.Click += btnKhoaMo_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0);
        btnXuatExcel.MinimumSize = new Size(116, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        flpActionsRight.Controls.Add(btnThemMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnKhoaMo);
        flpActionsRight.Controls.Add(btnXuatExcel);

        pnlActionRow.Controls.Add(lblToolbarHint);
        pnlActionRow.Controls.Add(flpActionsRight);

        tlpToolbar.Controls.Add(flpFilterRow, 0, 0);
        tlpToolbar.Controls.Add(pnlActionRow, 0, 1);

        // pnlContentWrap
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Padding = new Padding(14);

        // pnlTableCard
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvKhachHang);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;

        // dgvKhachHang
        dgvKhachHang.Dock = DockStyle.Fill;
        dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
        dgvKhachHang.CellDoubleClick += dgvKhachHang_CellDoubleClick;
        dgvKhachHang.ColumnHeaderMouseClick += dgvKhachHang_ColumnHeaderMouseClick;

        // pagination
        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // frmKhachHang
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 650);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmKhachHang";
        Text = "Quản lý Khách hàng dùng nước";
        Load += frmKhachHang_Load;
        KeyDown += frmKhachHang_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        tlpToolbar.ResumeLayout(false);
        tlpToolbar.PerformLayout();
        flpFilterRow.ResumeLayout(false);
        flpFilterRow.PerformLayout();
        pnlActionRow.ResumeLayout(false);
        pnlActionRow.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlContentWrap.ResumeLayout(false);
        pnlTableCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private TableLayoutPanel tlpToolbar;
    private FlowLayoutPanel flpFilterRow;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocTuyen;
    private ComboBox cboLocTuyen;
    private Label lblLocNhom;
    private ComboBox cboLocNhom;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Panel pnlActionRow;
    private Label lblToolbarHint;
    private FlowLayoutPanel flpActionsRight;
    private Button btnThemMoi;
    private Button btnSua;
    private Button btnKhoaMo;
    private Button btnXuatExcel;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvKhachHang;
    private PaginationControl pagination;
}
