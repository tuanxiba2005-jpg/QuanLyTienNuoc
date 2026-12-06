namespace QuanLyTienNuoc.GUI;

partial class frmTuyenDoc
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
        lblLocNV = new Label();
        cboLocNV = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        flpActionsRight = new FlowLayoutPanel();
        btnThemMoi = new Button();
        btnSua = new Button();
        btnNgungKichHoat = new Button();
        btnXuatExcel = new Button();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvTuyenDoc = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        flpFilterLeft.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTuyenDoc).BeginInit();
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
        txtTimKiem.PlaceholderText = "Mã khu vực, tên khu vực, địa bàn...";
        txtTimKiem.Size = new Size(180, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        lblLocNV.AutoSize = true;
        lblLocNV.Font = new Font("Segoe UI", 9.25F);
        lblLocNV.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocNV.Margin = new Padding(0, 8, 5, 0);
        lblLocNV.Text = "NV ghi số:";

        cboLocNV.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocNV.Font = new Font("Segoe UI", 9.5F);
        cboLocNV.Margin = new Padding(0, 4, 10, 0);
        cboLocNV.Size = new Size(155, 25);
        cboLocNV.SelectedIndexChanged += Filter_Changed;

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
        flpFilterLeft.Controls.Add(lblLocNV);
        flpFilterLeft.Controls.Add(cboLocNV);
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

        btnNgungKichHoat.AutoSize = true;
        btnNgungKichHoat.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnNgungKichHoat.Margin = new Padding(0, 1, 8, 0);
        btnNgungKichHoat.MinimumSize = new Size(138, 34);
        btnNgungKichHoat.Padding = new Padding(12, 0, 12, 0);
        btnNgungKichHoat.Text = "⏸ Ngừng hoạt động";
        btnNgungKichHoat.Click += btnNgungKichHoat_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0, 1, 0, 0);
        btnXuatExcel.MinimumSize = new Size(116, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        flpActionsRight.Controls.Add(btnThemMoi);
        flpActionsRight.Controls.Add(btnSua);
        flpActionsRight.Controls.Add(btnNgungKichHoat);
        flpActionsRight.Controls.Add(btnXuatExcel);

        // pnlContentWrap
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Padding = new Padding(14);

        // pnlTableCard
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvTuyenDoc);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;

        // dgvTuyenDoc
        dgvTuyenDoc.Dock = DockStyle.Fill;
        dgvTuyenDoc.SelectionChanged += dgvTuyenDoc_SelectionChanged;
        dgvTuyenDoc.CellDoubleClick += dgvTuyenDoc_CellDoubleClick;
        dgvTuyenDoc.ColumnHeaderMouseClick += dgvTuyenDoc_ColumnHeaderMouseClick;

        // pagination
        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // frmTuyenDoc
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 650);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmTuyenDoc";
        Text = "Quản lý Khu vực cấp nước & Phân công ghi số";
        Load += frmTuyenDoc_Load;
        KeyDown += frmTuyenDoc_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlContentWrap.ResumeLayout(false);
        pnlTableCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTuyenDoc).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private FlowLayoutPanel flpFilterLeft;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocNV;
    private ComboBox cboLocNV;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private FlowLayoutPanel flpActionsRight;
    private Button btnThemMoi;
    private Button btnSua;
    private Button btnNgungKichHoat;
    private Button btnXuatExcel;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvTuyenDoc;
    private PaginationControl pagination;
}
