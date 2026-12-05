namespace QuanLyTienNuoc.GUI;

partial class frmBangGia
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
        lblToolbarHint = new Label();
        flpActionsRight = new FlowLayoutPanel();
        btnTaoMoiModal = new Button();
        btnKichHoat = new Button();
        btnXoaBangGia = new Button();
        btnXuatExcel = new Button();
        btnTaiLai = new Button();
        pnlMasterWrap = new Panel();
        pnlMasterCard = new Panel();
        lblDsBangGia = new Label();
        dgvBangGia = new DataGridView();
        pnlDetailWrap = new Panel();
        pnlDetailCard = new Panel();
        pnlDetailHeader = new Panel();
        flpDetailLeft = new FlowLayoutPanel();
        lblChiTietTitle = new Label();
        lblGhiChuSuaGia = new Label();
        flpDetailRight = new FlowLayoutPanel();
        btnLuuDonGia = new Button();
        dgvChiTietBac = new DataGridView();
        pnlToolbar.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlMasterWrap.SuspendLayout();
        pnlMasterCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBangGia).BeginInit();
        pnlDetailWrap.SuspendLayout();
        pnlDetailCard.SuspendLayout();
        pnlDetailHeader.SuspendLayout();
        flpDetailLeft.SuspendLayout();
        flpDetailRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietBac).BeginInit();
        SuspendLayout();

        // pnlToolbar (FlowLayoutPanel + AutoSize chống đè nút tuyệt đối ở mọi mức DPI)
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Controls.Add(lblToolbarHint);
        pnlToolbar.Controls.Add(flpActionsRight);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Height = 62;
        pnlToolbar.Padding = new Padding(14, 12, 14, 10);

        lblToolbarHint.AutoSize = true;
        lblToolbarHint.Dock = DockStyle.Left;
        lblToolbarHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblToolbarHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblToolbarHint.Padding = new Padding(0, 8, 0, 0);
        lblToolbarHint.Text = "💡 Chọn đợt biểu giá ở bảng trên để xem hoặc chỉnh sửa 7 bậc giá ở bảng dưới";

        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Dock = DockStyle.Right;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.WrapContents = false;

        btnTaoMoiModal.AutoSize = true;
        btnTaoMoiModal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaoMoiModal.Margin = new Padding(0, 1, 8, 0);
        btnTaoMoiModal.MinimumSize = new Size(140, 34);
        btnTaoMoiModal.Padding = new Padding(12, 0, 12, 0);
        btnTaoMoiModal.Text = "+ Tạo đợt giá mới";
        btnTaoMoiModal.Click += btnTaoMoiModal_Click;

        btnKichHoat.AutoSize = true;
        btnKichHoat.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnKichHoat.Margin = new Padding(0, 1, 8, 0);
        btnKichHoat.MinimumSize = new Size(148, 34);
        btnKichHoat.Padding = new Padding(12, 0, 12, 0);
        btnKichHoat.Text = "✓ Kích hoạt áp dụng";
        btnKichHoat.Click += btnKichHoat_Click;

        btnXoaBangGia.AutoSize = true;
        btnXoaBangGia.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXoaBangGia.Margin = new Padding(0, 1, 8, 0);
        btnXoaBangGia.MinimumSize = new Size(138, 34);
        btnXoaBangGia.Padding = new Padding(12, 0, 12, 0);
        btnXoaBangGia.Text = "🗑 Xóa bảng giá nháp";
        btnXoaBangGia.Click += btnXoaBangGia_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0, 1, 8, 0);
        btnXuatExcel.MinimumSize = new Size(116, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Margin = new Padding(0, 1, 0, 0);
        btnTaiLai.MinimumSize = new Size(76, 34);
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        flpActionsRight.Controls.Add(btnTaoMoiModal);
        flpActionsRight.Controls.Add(btnKichHoat);
        flpActionsRight.Controls.Add(btnXoaBangGia);
        flpActionsRight.Controls.Add(btnXuatExcel);
        flpActionsRight.Controls.Add(btnTaiLai);

        // pnlMasterWrap (Tầng trên: Danh sách đợt Biểu giá rộng 100% chiều ngang)
        pnlMasterWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlMasterWrap.Controls.Add(pnlMasterCard);
        pnlMasterWrap.Dock = DockStyle.Top;
        pnlMasterWrap.Height = 230;
        pnlMasterWrap.Padding = new Padding(14, 12, 14, 6);

        pnlMasterCard.BackColor = Color.White;
        pnlMasterCard.Controls.Add(dgvBangGia);
        pnlMasterCard.Controls.Add(lblDsBangGia);
        pnlMasterCard.Dock = DockStyle.Fill;

        lblDsBangGia.BackColor = Color.White;
        lblDsBangGia.Dock = DockStyle.Top;
        lblDsBangGia.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblDsBangGia.ForeColor = Color.FromArgb(15, 23, 42);
        lblDsBangGia.Height = 36;
        lblDsBangGia.Padding = new Padding(12, 0, 0, 0);
        lblDsBangGia.Text = "DANH SÁCH CÁC ĐỢT BIỂU GIÁ NƯỚC SẠCH";
        lblDsBangGia.TextAlign = ContentAlignment.MiddleLeft;

        dgvBangGia.Dock = DockStyle.Fill;
        dgvBangGia.SelectionChanged += dgvBangGia_SelectionChanged;
        dgvBangGia.ColumnHeaderMouseClick += dgvBangGia_ColumnHeaderMouseClick;

        // pnlDetailWrap (Tầng dưới: Chi tiết 7 bậc thang & đơn giá rộng 100% chiều ngang)
        pnlDetailWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlDetailWrap.Controls.Add(pnlDetailCard);
        pnlDetailWrap.Dock = DockStyle.Fill;
        pnlDetailWrap.Padding = new Padding(14, 6, 14, 14);

        pnlDetailCard.BackColor = Color.White;
        pnlDetailCard.Controls.Add(dgvChiTietBac);
        pnlDetailCard.Controls.Add(pnlDetailHeader);
        pnlDetailCard.Dock = DockStyle.Fill;

        pnlDetailHeader.AutoSize = true;
        pnlDetailHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDetailHeader.BackColor = Color.White;
        pnlDetailHeader.Controls.Add(flpDetailLeft);
        pnlDetailHeader.Controls.Add(flpDetailRight);
        pnlDetailHeader.Dock = DockStyle.Top;
        pnlDetailHeader.MinimumSize = new Size(0, 46);
        pnlDetailHeader.Padding = new Padding(12, 8, 12, 8);

        flpDetailLeft.AutoSize = true;
        flpDetailLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpDetailLeft.Dock = DockStyle.Left;
        flpDetailLeft.FlowDirection = FlowDirection.LeftToRight;
        flpDetailLeft.WrapContents = true;

        lblChiTietTitle.AutoSize = true;
        lblChiTietTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblChiTietTitle.ForeColor = Color.FromArgb(30, 58, 138);
        lblChiTietTitle.Margin = new Padding(0, 6, 14, 0);
        lblChiTietTitle.Text = "CHI TIẾT BẬC THANG & ĐƠN GIÁ (VNĐ/m³)";

        lblGhiChuSuaGia.AutoSize = true;
        lblGhiChuSuaGia.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblGhiChuSuaGia.ForeColor = Color.FromArgb(100, 116, 139);
        lblGhiChuSuaGia.Margin = new Padding(0, 7, 0, 0);
        lblGhiChuSuaGia.Text = "(Chọn biểu giá để xem chi tiết)";

        flpDetailLeft.Controls.Add(lblChiTietTitle);
        flpDetailLeft.Controls.Add(lblGhiChuSuaGia);

        flpDetailRight.AutoSize = true;
        flpDetailRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpDetailRight.Dock = DockStyle.Right;
        flpDetailRight.FlowDirection = FlowDirection.RightToLeft;
        flpDetailRight.WrapContents = false;

        btnLuuDonGia.AutoSize = true;
        btnLuuDonGia.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLuuDonGia.Margin = new Padding(0);
        btnLuuDonGia.MinimumSize = new Size(168, 32);
        btnLuuDonGia.Padding = new Padding(12, 0, 12, 0);
        btnLuuDonGia.Text = "💾 Lưu cập nhật Đơn giá";
        btnLuuDonGia.Click += btnLuuDonGia_Click;

        flpDetailRight.Controls.Add(btnLuuDonGia);

        dgvChiTietBac.Dock = DockStyle.Fill;

        // frmBangGia
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 660);
        Controls.Add(pnlDetailWrap);
        Controls.Add(pnlMasterWrap);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmBangGia";
        Text = "Quản lý Bảng giá nước & Chi tiết bậc thang";
        Load += frmBangGia_Load;
        KeyDown += frmBangGia_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlMasterWrap.ResumeLayout(false);
        pnlMasterCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBangGia).EndInit();
        pnlDetailWrap.ResumeLayout(false);
        pnlDetailCard.ResumeLayout(false);
        pnlDetailCard.PerformLayout();
        pnlDetailHeader.ResumeLayout(false);
        pnlDetailHeader.PerformLayout();
        flpDetailLeft.ResumeLayout(false);
        flpDetailLeft.PerformLayout();
        flpDetailRight.ResumeLayout(false);
        flpDetailRight.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietBac).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private Label lblToolbarHint;
    private FlowLayoutPanel flpActionsRight;
    private Button btnTaoMoiModal;
    private Button btnKichHoat;
    private Button btnXoaBangGia;
    private Button btnXuatExcel;
    private Button btnTaiLai;
    private Panel pnlMasterWrap;
    private Panel pnlMasterCard;
    private Label lblDsBangGia;
    private DataGridView dgvBangGia;
    private Panel pnlDetailWrap;
    private Panel pnlDetailCard;
    private Panel pnlDetailHeader;
    private FlowLayoutPanel flpDetailLeft;
    private Label lblChiTietTitle;
    private Label lblGhiChuSuaGia;
    private FlowLayoutPanel flpDetailRight;
    private Button btnLuuDonGia;
    private DataGridView dgvChiTietBac;
}
