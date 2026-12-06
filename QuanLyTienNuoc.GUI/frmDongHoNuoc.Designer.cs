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
        pnlActionRow = new TableLayoutPanel();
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
        flpFilterRow.Controls.Add(lblLocKH);
        flpFilterRow.Controls.Add(cboLocKH);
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
        txtTimKiem.PlaceholderText = "Số Seri, mã KH, tên khách hàng...";
        txtTimKiem.Size = new Size(195, 24);
        txtTimKiem.TabIndex = 1;
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;
        // 
        // lblLocKH
        // 
        lblLocKH.AutoSize = true;
        lblLocKH.Font = new Font("Segoe UI", 9.25F);
        lblLocKH.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocKH.Location = new Point(267, 7);
        lblLocKH.Margin = new Padding(0, 7, 5, 0);
        lblLocKH.Name = "lblLocKH";
        lblLocKH.Size = new Size(74, 17);
        lblLocKH.TabIndex = 2;
        lblLocKH.Text = "Khách hàng:";
        // 
        // cboLocKH
        // 
        cboLocKH.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKH.Font = new Font("Segoe UI", 9.5F);
        cboLocKH.Location = new Point(346, 4);
        cboLocKH.Margin = new Padding(0, 4, 12, 0);
        cboLocKH.Name = "cboLocKH";
        cboLocKH.Size = new Size(215, 25);
        cboLocKH.TabIndex = 3;
        cboLocKH.SelectedIndexChanged += Filter_Changed;
        // 
        // lblLocTrangThai
        // 
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Location = new Point(573, 7);
        lblLocTrangThai.Margin = new Padding(0, 7, 5, 0);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(64, 17);
        lblLocTrangThai.TabIndex = 4;
        lblLocTrangThai.Text = "Trạng thái:";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(642, 4);
        cboLocTrangThai.Margin = new Padding(0, 4, 12, 0);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(138, 25);
        cboLocTrangThai.TabIndex = 5;
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;
        // 
        // btnTimKiem
        // 
        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Location = new Point(792, 0);
        btnTimKiem.Margin = new Padding(0, 0, 6, 0);
        btnTimKiem.MinimumSize = new Size(84, 34);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Padding = new Padding(10, 0, 10, 0);
        btnTimKiem.Size = new Size(84, 34);
        btnTimKiem.TabIndex = 6;
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnTaiLai
        // 
        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Location = new Point(882, 0);
        btnTaiLai.Margin = new Padding(0);
        btnTaiLai.MinimumSize = new Size(76, 34);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Size = new Size(76, 34);
        btnTaiLai.TabIndex = 7;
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
        lblToolbarHint.Size = new Size(494, 36);
        lblToolbarHint.TabIndex = 0;
        lblToolbarHint.Text = "💡 Nhấp đúp dòng đồng hồ để chỉnh sửa thông số • Chọn dòng và bấm 'Thay đồng hồ' để lập biên bản";
        lblToolbarHint.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // flpActionsRight
        // 
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Controls.Add(btnGanMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnBaoHong);
        flpActionsRight.Controls.Add(btnMoThayDongHo);
        flpActionsRight.Controls.Add(btnXuatExcel);
        flpActionsRight.Dock = DockStyle.Top;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.Location = new Point(502, 0);
        flpActionsRight.Margin = new Padding(0);
        flpActionsRight.Name = "flpActionsRight";
        flpActionsRight.Size = new Size(650, 36);
        flpActionsRight.TabIndex = 1;
        flpActionsRight.WrapContents = false;
        // 
        // btnGanMoi
        // 
        btnGanMoi.AutoSize = true;
        btnGanMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnGanMoi.Location = new Point(0, 0);
        btnGanMoi.Margin = new Padding(0, 0, 8, 0);
        btnGanMoi.MinimumSize = new Size(138, 36);
        btnGanMoi.Name = "btnGanMoi";
        btnGanMoi.Padding = new Padding(12, 0, 12, 0);
        btnGanMoi.Size = new Size(146, 36);
        btnGanMoi.TabIndex = 0;
        btnGanMoi.Text = "+ Gắn đồng hồ mới";
        btnGanMoi.Click += btnGanMoi_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Location = new Point(154, 0);
        btnSua.Margin = new Padding(0, 0, 8, 0);
        btnSua.MinimumSize = new Size(86, 36);
        btnSua.Name = "btnSua";
        btnSua.Padding = new Padding(12, 0, 12, 0);
        btnSua.Size = new Size(88, 36);
        btnSua.TabIndex = 1;
        btnSua.Text = "✏️ Sửa";
        btnSua.Click += btnSua_Click;
        // 
        // btnBaoHong
        // 
        btnBaoHong.AutoSize = true;
        btnBaoHong.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnBaoHong.Location = new Point(250, 0);
        btnBaoHong.Margin = new Padding(0, 0, 8, 0);
        btnBaoHong.MinimumSize = new Size(118, 36);
        btnBaoHong.Name = "btnBaoHong";
        btnBaoHong.Padding = new Padding(12, 0, 12, 0);
        btnBaoHong.Size = new Size(120, 36);
        btnBaoHong.TabIndex = 2;
        btnBaoHong.Text = "⚠ Báo hỏng";
        btnBaoHong.Click += btnBaoHong_Click;
        // 
        // btnMoThayDongHo
        // 
        btnMoThayDongHo.AutoSize = true;
        btnMoThayDongHo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnMoThayDongHo.Location = new Point(378, 0);
        btnMoThayDongHo.Margin = new Padding(0, 0, 8, 0);
        btnMoThayDongHo.MinimumSize = new Size(135, 36);
        btnMoThayDongHo.Name = "btnMoThayDongHo";
        btnMoThayDongHo.Padding = new Padding(12, 0, 12, 0);
        btnMoThayDongHo.Size = new Size(140, 36);
        btnMoThayDongHo.TabIndex = 3;
        btnMoThayDongHo.Text = "🔄 Thay đồng hồ";
        btnMoThayDongHo.Click += btnMoThayDongHo_Click;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Location = new Point(526, 0);
        btnXuatExcel.Margin = new Padding(0);
        btnXuatExcel.MinimumSize = new Size(112, 36);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Size = new Size(124, 36);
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
        pnlTableCard.Controls.Add(dgvDongHo);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;
        pnlTableCard.Location = new Point(14, 14);
        pnlTableCard.Name = "pnlTableCard";
        pnlTableCard.Size = new Size(1152, 541);
        pnlTableCard.TabIndex = 0;
        // 
        // dgvDongHo
        // 
        dgvDongHo.ColumnHeadersHeight = 29;
        dgvDongHo.Dock = DockStyle.Fill;
        dgvDongHo.Location = new Point(0, 0);
        dgvDongHo.Name = "dgvDongHo";
        dgvDongHo.RowHeadersWidth = 51;
        dgvDongHo.Size = new Size(1152, 493);
        dgvDongHo.TabIndex = 0;
        dgvDongHo.CellDoubleClick += dgvDongHo_CellDoubleClick;
        dgvDongHo.ColumnHeaderMouseClick += dgvDongHo_ColumnHeaderMouseClick;
        dgvDongHo.SelectionChanged += dgvDongHo_SelectionChanged;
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
        // frmDongHoNuoc
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 665);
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
        PerformLayout();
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
    private TableLayoutPanel pnlActionRow;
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
