namespace QuanLyTienNuoc.GUI;

partial class frmDongHoNuoc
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
        lblLocKH = new Label();
        cboLocKH = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        pnlActionRow = new Panel();
        lblToolbarHint = new Label();
        flpActionsRight = new FlowLayoutPanel();
        btnGanMoi = new Button();
        btnSua = new Button();
        btnBaoHong = new Button();
        btnMoThayDongHo = new Button();
        btnXuatExcel = new Button();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvDongHo = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        tlpToolbar.SuspendLayout();
        flpFilterRow.SuspendLayout();
        pnlActionRow.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDongHo).BeginInit();
        SuspendLayout();

        // pnlToolbar (Thanh công cụ 2 tầng chống tràn cho 5 nút hành động đồng hồ)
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

        // Tầng 1: Bộ lọc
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
        txtTimKiem.PlaceholderText = "Số Seri, mã KH, tên khách hàng...";
        txtTimKiem.Size = new Size(195, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        lblLocKH.AutoSize = true;
        lblLocKH.Font = new Font("Segoe UI", 9.25F);
        lblLocKH.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocKH.Margin = new Padding(0, 7, 5, 0);
        lblLocKH.Text = "Khách hàng:";

        cboLocKH.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKH.Font = new Font("Segoe UI", 9.5F);
        cboLocKH.Margin = new Padding(0, 3, 12, 0);
        cboLocKH.Size = new Size(215, 25);
        cboLocKH.SelectedIndexChanged += Filter_Changed;

        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Margin = new Padding(0, 7, 5, 0);
        lblLocTrangThai.Text = "Trạng thái:";

        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Margin = new Padding(0, 3, 12, 0);
        cboLocTrangThai.Size = new Size(135, 25);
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
        flpFilterRow.Controls.Add(lblLocKH);
        flpFilterRow.Controls.Add(cboLocKH);
        flpFilterRow.Controls.Add(lblLocTrangThai);
        flpFilterRow.Controls.Add(cboLocTrangThai);
        flpFilterRow.Controls.Add(btnTimKiem);
        flpFilterRow.Controls.Add(btnTaiLai);

        // Tầng 2: Chỉ dẫn + 5 nút hành động bên phải
        pnlActionRow.AutoSize = true;
        pnlActionRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionRow.Dock = DockStyle.Fill;
        pnlActionRow.Margin = new Padding(0);

        lblToolbarHint.AutoSize = true;
        lblToolbarHint.Dock = DockStyle.Left;
        lblToolbarHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
        lblToolbarHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblToolbarHint.Padding = new Padding(0, 9, 0, 0);
        lblToolbarHint.Text = "💡 Nhấp đúp dòng đồng hồ để chỉnh sửa thông số • Chọn dòng và bấm 'Thay đồng hồ' để lập biên bản";

        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Dock = DockStyle.Right;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.Margin = new Padding(0);
        flpActionsRight.WrapContents = false;

        btnGanMoi.AutoSize = true;
        btnGanMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnGanMoi.Margin = new Padding(0, 0, 8, 0);
        btnGanMoi.MinimumSize = new Size(124, 34);
        btnGanMoi.Padding = new Padding(12, 0, 12, 0);
        btnGanMoi.Text = "+ Gắn đồng hồ mới";
        btnGanMoi.Click += btnGanMoi_Click;

        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Margin = new Padding(0, 0, 8, 0);
        btnSua.MinimumSize = new Size(86, 34);
        btnSua.Padding = new Padding(12, 0, 12, 0);
        btnSua.Text = "✏️ Sửa";
        btnSua.Click += btnSua_Click;

        btnBaoHong.AutoSize = true;
        btnBaoHong.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnBaoHong.Margin = new Padding(0, 0, 8, 0);
        btnBaoHong.MinimumSize = new Size(118, 34);
        btnBaoHong.Padding = new Padding(12, 0, 12, 0);
        btnBaoHong.Text = "⚠ Báo hỏng";
        btnBaoHong.Click += btnBaoHong_Click;

        btnMoThayDongHo.AutoSize = true;
        btnMoThayDongHo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnMoThayDongHo.Margin = new Padding(0, 0, 8, 0);
        btnMoThayDongHo.MinimumSize = new Size(128, 34);
        btnMoThayDongHo.Padding = new Padding(12, 0, 12, 0);
        btnMoThayDongHo.Text = "🔄 Thay đồng hồ";
        btnMoThayDongHo.Click += btnMoThayDongHo_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0);
        btnXuatExcel.MinimumSize = new Size(116, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        flpActionsRight.Controls.Add(btnGanMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnBaoHong);
        flpActionsRight.Controls.Add(btnMoThayDongHo);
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
        pnlTableCard.Controls.Add(dgvDongHo);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;

        // dgvDongHo
        dgvDongHo.Dock = DockStyle.Fill;
        dgvDongHo.SelectionChanged += dgvDongHo_SelectionChanged;
        dgvDongHo.CellDoubleClick += dgvDongHo_CellDoubleClick;
        dgvDongHo.ColumnHeaderMouseClick += dgvDongHo_ColumnHeaderMouseClick;

        // pagination
        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // frmDongHoNuoc
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 650);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmDongHoNuoc";
        Text = "Quản lý Đồng hồ nước";
        Load += frmDongHoNuoc_Load;
        KeyDown += frmDongHoNuoc_KeyDown;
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
        ((System.ComponentModel.ISupportInitialize)dgvDongHo).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private TableLayoutPanel tlpToolbar;
    private FlowLayoutPanel flpFilterRow;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocKH;
    private ComboBox cboLocKH;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Panel pnlActionRow;
    private Label lblToolbarHint;
    private FlowLayoutPanel flpActionsRight;
    private Button btnGanMoi;
    private Button btnSua;
    private Button btnBaoHong;
    private Button btnMoThayDongHo;
    private Button btnXuatExcel;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvDongHo;
    private PaginationControl pagination;
}
