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
        pnlActionRow = new TableLayoutPanel();
        lblToolbarHint = new Label();
        flpActionsRight = new FlowLayoutPanel();
        btnThemMoi = new Button();
        btnSua = new Button();
        btnLichSuKH = new Button();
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
        // 
        // pnlToolbar
        // 
        pnlToolbar.AutoSize = true;
        pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Controls.Add(tlpToolbar);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Padding = new Padding(14, 10, 14, 10);
        pnlToolbar.Size = new Size(1180, 96);
        pnlToolbar.TabIndex = 1;
        // 
        // tlpToolbar
        // 
        tlpToolbar.AutoSize = true;
        tlpToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpToolbar.ColumnCount = 1;
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpToolbar.Controls.Add(flpFilterRow, 0, 0);
        tlpToolbar.Controls.Add(pnlActionRow, 0, 1);
        tlpToolbar.Dock = DockStyle.Top;
        tlpToolbar.Location = new Point(14, 10);
        tlpToolbar.Name = "tlpToolbar";
        tlpToolbar.RowCount = 2;
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpToolbar.Size = new Size(1152, 76);
        tlpToolbar.TabIndex = 0;
        // 
        // flpFilterRow
        // 
        flpFilterRow.AutoSize = true;
        flpFilterRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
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
        flpFilterRow.Dock = DockStyle.Fill;
        flpFilterRow.Location = new Point(0, 0);
        flpFilterRow.Margin = new Padding(0, 0, 0, 8);
        flpFilterRow.Name = "flpFilterRow";
        flpFilterRow.Size = new Size(1152, 34);
        flpFilterRow.TabIndex = 0;
        // 
        // lblTim
        // 
        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTim.ForeColor = Color.FromArgb(51, 65, 85);
        lblTim.Location = new Point(0, 7);
        lblTim.Margin = new Padding(0, 7, 5, 0);
        lblTim.Name = "lblTim";
        lblTim.Size = new Size(55, 17);
        lblTim.TabIndex = 0;
        lblTim.Text = "Từ khóa:";
        // 
        // txtTimKiem
        // 
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(60, 4);
        txtTimKiem.Margin = new Padding(0, 4, 12, 0);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Mã KH, họ tên, địa chỉ, SĐT...";
        txtTimKiem.Size = new Size(195, 24);
        txtTimKiem.TabIndex = 1;
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;
        // 
        // lblLocTuyen
        // 
        lblLocTuyen.AutoSize = true;
        lblLocTuyen.Font = new Font("Segoe UI", 9.25F);
        lblLocTuyen.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTuyen.Location = new Point(267, 7);
        lblLocTuyen.Margin = new Padding(0, 7, 5, 0);
        lblLocTuyen.Name = "lblLocTuyen";
        lblLocTuyen.Size = new Size(52, 17);
        lblLocTuyen.TabIndex = 2;
        lblLocTuyen.Text = "Khu vực:";
        // 
        // cboLocTuyen
        // 
        cboLocTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTuyen.Font = new Font("Segoe UI", 9.5F);
        cboLocTuyen.Location = new Point(324, 4);
        cboLocTuyen.Margin = new Padding(0, 4, 12, 0);
        cboLocTuyen.Name = "cboLocTuyen";
        cboLocTuyen.Size = new Size(165, 25);
        cboLocTuyen.TabIndex = 3;
        cboLocTuyen.SelectedIndexChanged += Filter_Changed;
        // 
        // lblLocNhom
        // 
        lblLocNhom.AutoSize = true;
        lblLocNhom.Font = new Font("Segoe UI", 9.25F);
        lblLocNhom.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocNhom.Location = new Point(501, 7);
        lblLocNhom.Margin = new Padding(0, 7, 5, 0);
        lblLocNhom.Name = "lblLocNhom";
        lblLocNhom.Size = new Size(65, 17);
        lblLocNhom.TabIndex = 4;
        lblLocNhom.Text = "Đối tượng:";
        // 
        // cboLocNhom
        // 
        cboLocNhom.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocNhom.Font = new Font("Segoe UI", 9.5F);
        cboLocNhom.Location = new Point(571, 4);
        cboLocNhom.Margin = new Padding(0, 4, 12, 0);
        cboLocNhom.Name = "cboLocNhom";
        cboLocNhom.Size = new Size(155, 25);
        cboLocNhom.TabIndex = 5;
        cboLocNhom.SelectedIndexChanged += Filter_Changed;
        // 
        // lblLocTrangThai
        // 
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Location = new Point(738, 7);
        lblLocTrangThai.Margin = new Padding(0, 7, 5, 0);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(64, 17);
        lblLocTrangThai.TabIndex = 6;
        lblLocTrangThai.Text = "Trạng thái:";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(807, 4);
        cboLocTrangThai.Margin = new Padding(0, 4, 12, 0);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(130, 25);
        cboLocTrangThai.TabIndex = 7;
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;
        // 
        // btnTimKiem
        // 
        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Location = new Point(949, 0);
        btnTimKiem.Margin = new Padding(0, 0, 6, 0);
        btnTimKiem.MinimumSize = new Size(84, 34);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Padding = new Padding(10, 0, 10, 0);
        btnTimKiem.Size = new Size(84, 34);
        btnTimKiem.TabIndex = 8;
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnTaiLai
        // 
        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Location = new Point(1039, 0);
        btnTaiLai.Margin = new Padding(0);
        btnTaiLai.MinimumSize = new Size(76, 34);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Size = new Size(76, 34);
        btnTaiLai.TabIndex = 9;
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;
        // 
        // pnlActionRow
        // 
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
        pnlActionRow.Size = new Size(1152, 36);
        pnlActionRow.TabIndex = 1;
        // 
        // lblToolbarHint
        // 
        lblToolbarHint.AutoEllipsis = true;
        lblToolbarHint.Dock = DockStyle.Fill;
        lblToolbarHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
        lblToolbarHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblToolbarHint.Location = new Point(0, 0);
        lblToolbarHint.Margin = new Padding(0, 0, 8, 0);
        lblToolbarHint.Name = "lblToolbarHint";
        lblToolbarHint.Size = new Size(462, 36);
        lblToolbarHint.TabIndex = 0;
        lblToolbarHint.Text = "💡 Nhấp đúp dòng khách hàng để sửa nhanh hồ sơ • Bấm tiêu đề cột để sắp xếp";
        lblToolbarHint.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // flpActionsRight
        // 
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Controls.Add(btnThemMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnLichSuKH);
        flpActionsRight.Controls.Add(btnKhoaMo);
        flpActionsRight.Controls.Add(btnXuatExcel);
        flpActionsRight.Dock = DockStyle.Top;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.Location = new Point(470, 0);
        flpActionsRight.Margin = new Padding(0);
        flpActionsRight.Name = "flpActionsRight";
        flpActionsRight.Size = new Size(682, 36);
        flpActionsRight.TabIndex = 1;
        flpActionsRight.WrapContents = false;
        // 
        // btnThemMoi
        // 
        btnThemMoi.AutoSize = true;
        btnThemMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnThemMoi.Location = new Point(0, 0);
        btnThemMoi.Margin = new Padding(0, 0, 8, 0);
        btnThemMoi.MinimumSize = new Size(135, 36);
        btnThemMoi.Name = "btnThemMoi";
        btnThemMoi.Padding = new Padding(12, 0, 12, 0);
        btnThemMoi.Size = new Size(142, 36);
        btnThemMoi.TabIndex = 0;
        btnThemMoi.Text = "+ Thêm khách hàng";
        btnThemMoi.Click += btnThemMoi_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Location = new Point(150, 0);
        btnSua.Margin = new Padding(0, 0, 8, 0);
        btnSua.MinimumSize = new Size(102, 36);
        btnSua.Name = "btnSua";
        btnSua.Padding = new Padding(12, 0, 12, 0);
        btnSua.Size = new Size(108, 36);
        btnSua.TabIndex = 1;
        btnSua.Text = "✏️ Sửa hồ sơ";
        btnSua.Click += btnSua_Click;
        // 
        // btnLichSuKH
        // 
        btnLichSuKH.AutoSize = true;
        btnLichSuKH.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLichSuKH.Location = new Point(266, 0);
        btnLichSuKH.Margin = new Padding(0, 0, 8, 0);
        btnLichSuKH.MinimumSize = new Size(138, 36);
        btnLichSuKH.Name = "btnLichSuKH";
        btnLichSuKH.Padding = new Padding(12, 0, 12, 0);
        btnLichSuKH.Size = new Size(142, 36);
        btnLichSuKH.TabIndex = 2;
        btnLichSuKH.Text = "📜 Lịch sử HĐ & ĐH";
        btnLichSuKH.Click += btnLichSuKH_Click;
        // 
        // btnKhoaMo
        // 
        btnKhoaMo.AutoSize = true;
        btnKhoaMo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnKhoaMo.Location = new Point(416, 0);
        btnKhoaMo.Margin = new Padding(0, 0, 8, 0);
        btnKhoaMo.MinimumSize = new Size(142, 36);
        btnKhoaMo.Name = "btnKhoaMo";
        btnKhoaMo.Padding = new Padding(12, 0, 12, 0);
        btnKhoaMo.Size = new Size(146, 36);
        btnKhoaMo.TabIndex = 3;
        btnKhoaMo.Text = "🔒 Ngừng cấp nước";
        btnKhoaMo.Click += btnKhoaMo_Click;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Location = new Point(570, 0);
        btnXuatExcel.Margin = new Padding(0);
        btnXuatExcel.MinimumSize = new Size(112, 36);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Size = new Size(112, 36);
        btnXuatExcel.TabIndex = 4;
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;
        // 
        // pnlContentWrap
        // 
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Location = new Point(0, 96);
        pnlContentWrap.Name = "pnlContentWrap";
        pnlContentWrap.Padding = new Padding(14, 14, 14, 14);
        pnlContentWrap.Size = new Size(1180, 569);
        pnlContentWrap.TabIndex = 0;
        // 
        // pnlTableCard
        // 
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvKhachHang);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;
        pnlTableCard.Location = new Point(14, 14);
        pnlTableCard.Name = "pnlTableCard";
        pnlTableCard.Size = new Size(1152, 541);
        pnlTableCard.TabIndex = 0;
        // 
        // dgvKhachHang
        // 
        dgvKhachHang.ColumnHeadersHeight = 29;
        dgvKhachHang.Dock = DockStyle.Fill;
        dgvKhachHang.Location = new Point(0, 0);
        dgvKhachHang.Name = "dgvKhachHang";
        dgvKhachHang.RowHeadersWidth = 51;
        dgvKhachHang.Size = new Size(1152, 493);
        dgvKhachHang.TabIndex = 0;
        dgvKhachHang.CellDoubleClick += dgvKhachHang_CellDoubleClick;
        dgvKhachHang.ColumnHeaderMouseClick += dgvKhachHang_ColumnHeaderMouseClick;
        dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
        // 
        // pagination
        // 
        pagination.BackColor = Color.White;
        pagination.Dock = DockStyle.Bottom;
        pagination.Location = new Point(0, 493);
        pagination.Name = "pagination";
        pagination.Padding = new Padding(14, 6, 14, 6);
        pagination.Size = new Size(1152, 48);
        pagination.TabIndex = 1;
        pagination.PageChanged += pagination_PageChanged;
        // 
        // frmKhachHang
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 665);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmKhachHang";
        Text = "Quản lý Hồ sơ Khách hàng & Hợp đồng Cấp nước";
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
        PerformLayout();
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
    private TableLayoutPanel pnlActionRow;
    private Label lblToolbarHint;
    private FlowLayoutPanel flpActionsRight;
    private Button btnThemMoi;
    private Button btnSua;
    private Button btnLichSuKH;
    private Button btnKhoaMo;
    private Button btnXuatExcel;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvKhachHang;
    private PaginationControl pagination;
}
