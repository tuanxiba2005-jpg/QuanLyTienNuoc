namespace QuanLyTienNuoc.GUI;

partial class frmKyGhiChiSo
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
        lblLocNam = new Label();
        cboLocNam = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        flpActionsRight = new FlowLayoutPanel();
        btnMoKyMoi = new Button();
        btnSua = new Button();
        btnChotKy = new Button();
        btnXuatExcel = new Button();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvKyGhi = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        flpFilterLeft.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKyGhi).BeginInit();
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
        lblTim.Text = "Mã kỳ:";

        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Margin = new Padding(0, 4, 10, 0);
        txtTimKiem.PlaceholderText = "VD: 2026-12...";
        txtTimKiem.Size = new Size(135, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        lblLocNam.AutoSize = true;
        lblLocNam.Font = new Font("Segoe UI", 9.25F);
        lblLocNam.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocNam.Margin = new Padding(0, 8, 5, 0);
        lblLocNam.Text = "Năm:";

        cboLocNam.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocNam.Font = new Font("Segoe UI", 9.5F);
        cboLocNam.Margin = new Padding(0, 4, 10, 0);
        cboLocNam.Size = new Size(118, 25);
        cboLocNam.SelectedIndexChanged += Filter_Changed;

        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.25F);
        lblLocTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocTrangThai.Margin = new Padding(0, 8, 5, 0);
        lblLocTrangThai.Text = "TT:";

        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Margin = new Padding(0, 4, 10, 0);
        cboLocTrangThai.Size = new Size(125, 25);
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Margin = new Padding(0, 1, 6, 0);
        btnTimKiem.MinimumSize = new Size(80, 34);
        btnTimKiem.Padding = new Padding(10, 0, 10, 0);
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;

        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Margin = new Padding(0, 1, 0, 0);
        btnTaiLai.MinimumSize = new Size(74, 34);
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        flpFilterLeft.Controls.Add(lblTim);
        flpFilterLeft.Controls.Add(txtTimKiem);
        flpFilterLeft.Controls.Add(lblLocNam);
        flpFilterLeft.Controls.Add(cboLocNam);
        flpFilterLeft.Controls.Add(lblLocTrangThai);
        flpFilterLeft.Controls.Add(cboLocTrangThai);
        flpFilterLeft.Controls.Add(btnTimKiem);
        flpFilterLeft.Controls.Add(btnTaiLai);

        // flpActionsRight
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Dock = DockStyle.Right;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.WrapContents = false;

        btnMoKyMoi.AutoSize = true;
        btnMoKyMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnMoKyMoi.Margin = new Padding(0, 1, 8, 0);
        btnMoKyMoi.MinimumSize = new Size(116, 34);
        btnMoKyMoi.Padding = new Padding(12, 0, 12, 0);
        btnMoKyMoi.Text = "+ Mở kỳ mới";
        btnMoKyMoi.Click += btnMoKyMoi_Click;

        btnSua.AutoSize = true;
        btnSua.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSua.Margin = new Padding(0, 1, 8, 0);
        btnSua.MinimumSize = new Size(106, 34);
        btnSua.Padding = new Padding(12, 0, 12, 0);
        btnSua.Text = "✏️ Sửa mốc ngày";
        btnSua.Click += btnSua_Click;

        btnChotKy.AutoSize = true;
        btnChotKy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnChotKy.Margin = new Padding(0, 1, 8, 0);
        btnChotKy.MinimumSize = new Size(106, 34);
        btnChotKy.Padding = new Padding(12, 0, 12, 0);
        btnChotKy.Text = "🔒 Chốt sổ kỳ";
        btnChotKy.Click += btnChotKy_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0, 1, 0, 0);
        btnXuatExcel.MinimumSize = new Size(116, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        flpActionsRight.Controls.Add(btnMoKyMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnChotKy);
        flpActionsRight.Controls.Add(btnXuatExcel);

        // pnlContentWrap
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Padding = new Padding(14);

        // pnlTableCard
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvKyGhi);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;

        // dgvKyGhi
        dgvKyGhi.Dock = DockStyle.Fill;
        dgvKyGhi.SelectionChanged += dgvKyGhi_SelectionChanged;
        dgvKyGhi.CellDoubleClick += dgvKyGhi_CellDoubleClick;
        dgvKyGhi.ColumnHeaderMouseClick += dgvKyGhi_ColumnHeaderMouseClick;

        // pagination
        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // frmKyGhiChiSo
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 650);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmKyGhiChiSo";
        Text = "Quản lý Kỳ ghi chỉ số";
        Load += frmKyGhiChiSo_Load;
        KeyDown += frmKyGhiChiSo_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlContentWrap.ResumeLayout(false);
        pnlTableCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvKyGhi).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private FlowLayoutPanel flpFilterLeft;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocNam;
    private ComboBox cboLocNam;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private FlowLayoutPanel flpActionsRight;
    private Button btnMoKyMoi;
    private Button btnSua;
    private Button btnChotKy;
    private Button btnXuatExcel;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvKyGhi;
    private PaginationControl pagination;
}
