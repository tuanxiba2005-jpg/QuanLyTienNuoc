namespace QuanLyTienNuoc.GUI;

partial class frmThayDongHo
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
        txtTimLichSu = new TextBox();
        lblLocKy = new Label();
        cboLocKy = new ComboBox();
        btnTimLichSu = new Button();
        btnTaiLai = new Button();
        flpActionsRight = new FlowLayoutPanel();
        btnLapBienBanMoi = new Button();
        btnXuatExcel = new Button();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvLichSu = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        flpFilterLeft.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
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

        txtTimLichSu.Font = new Font("Segoe UI", 9.5F);
        txtTimLichSu.Margin = new Padding(0, 4, 10, 0);
        txtTimLichSu.PlaceholderText = "Mã KH, tên KH, số Seri cũ/mới, lý do...";
        txtTimLichSu.Size = new Size(235, 25);
        txtTimLichSu.KeyDown += txtTimLichSu_KeyDown;

        lblLocKy.AutoSize = true;
        lblLocKy.Font = new Font("Segoe UI", 9.25F);
        lblLocKy.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocKy.Margin = new Padding(0, 8, 5, 0);
        lblLocKy.Text = "Kỳ thay:";

        cboLocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKy.Font = new Font("Segoe UI", 9.5F);
        cboLocKy.Margin = new Padding(0, 4, 10, 0);
        cboLocKy.Size = new Size(135, 25);
        cboLocKy.SelectedIndexChanged += cboLocKy_SelectedIndexChanged;

        btnTimLichSu.AutoSize = true;
        btnTimLichSu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimLichSu.Margin = new Padding(0, 1, 6, 0);
        btnTimLichSu.MinimumSize = new Size(80, 34);
        btnTimLichSu.Padding = new Padding(10, 0, 10, 0);
        btnTimLichSu.Text = "Tìm kiếm";
        btnTimLichSu.Click += btnTimLichSu_Click;

        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Margin = new Padding(0, 1, 0, 0);
        btnTaiLai.MinimumSize = new Size(74, 34);
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        flpFilterLeft.Controls.Add(lblTim);
        flpFilterLeft.Controls.Add(txtTimLichSu);
        flpFilterLeft.Controls.Add(lblLocKy);
        flpFilterLeft.Controls.Add(cboLocKy);
        flpFilterLeft.Controls.Add(btnTimLichSu);
        flpFilterLeft.Controls.Add(btnTaiLai);

        // flpActionsRight
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Dock = DockStyle.Right;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.WrapContents = false;

        btnLapBienBanMoi.AutoSize = true;
        btnLapBienBanMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLapBienBanMoi.Margin = new Padding(0, 1, 8, 0);
        btnLapBienBanMoi.MinimumSize = new Size(175, 34);
        btnLapBienBanMoi.Padding = new Padding(14, 0, 14, 0);
        btnLapBienBanMoi.Text = "+ Lập biên bản thay đồng hồ";
        btnLapBienBanMoi.Click += btnLapBienBanMoi_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0, 1, 0, 0);
        btnXuatExcel.MinimumSize = new Size(116, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        flpActionsRight.Controls.Add(btnLapBienBanMoi);
        flpActionsRight.Controls.Add(btnXuatExcel);

        // pnlContentWrap
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Padding = new Padding(14);

        // pnlTableCard
        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvLichSu);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;

        // dgvLichSu
        dgvLichSu.Dock = DockStyle.Fill;
        dgvLichSu.ColumnHeaderMouseClick += dgvLichSu_ColumnHeaderMouseClick;

        // pagination
        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // frmThayDongHo
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 650);
        Controls.Add(pnlContentWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmThayDongHo";
        Text = "Lịch sử & Biên bản Thay đồng hồ giữa kỳ";
        Load += frmThayDongHo_Load;
        Shown += frmThayDongHo_Shown;
        KeyDown += frmThayDongHo_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlContentWrap.ResumeLayout(false);
        pnlTableCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private FlowLayoutPanel flpFilterLeft;
    private Label lblTim;
    private TextBox txtTimLichSu;
    private Label lblLocKy;
    private ComboBox cboLocKy;
    private Button btnTimLichSu;
    private Button btnTaiLai;
    private FlowLayoutPanel flpActionsRight;
    private Button btnLapBienBanMoi;
    private Button btnXuatExcel;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvLichSu;
    private PaginationControl pagination;
}
