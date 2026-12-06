namespace QuanLyTienNuoc.GUI;

partial class frmDoiSoatThuNgan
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
        flpFilterRow1 = new FlowLayoutPanel();
        chkLocNgay = new CheckBox();
        dtpTuNgay = new DateTimePicker();
        lblDen = new Label();
        dtpDenNgay = new DateTimePicker();
        lblKy = new Label();
        cboLocKy = new ComboBox();
        lblThuNgan = new Label();
        cboLocThuNgan = new ComboBox();
        lblHinhThuc = new Label();
        cboLocHinhThuc = new ComboBox();
        pnlActionRow2 = new TableLayoutPanel();
        flpSearchLeft = new FlowLayoutPanel();
        lblTim = new Label();
        txtTimKiem = new TextBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        flpActionsRight = new FlowLayoutPanel();
        btnXemHoaDon = new Button();
        btnXuatExcel = new Button();
        btnInBangKe = new Button();
        tlpKpi = new TableLayoutPanel();
        pnlKpi1 = new Panel();
        lblKpi1Title = new Label();
        lblKpiTienMat = new Label();
        lblKpiTienMatSub = new Label();
        pnlKpi2 = new Panel();
        lblKpi2Title = new Label();
        lblKpiChuyenKhoan = new Label();
        lblKpiChuyenKhoanSub = new Label();
        pnlKpi3 = new Panel();
        lblKpi3Title = new Label();
        lblKpiThuePhi = new Label();
        lblKpiThuePhiSub = new Label();
        pnlKpi4 = new Panel();
        lblKpi4Title = new Label();
        lblKpiTongThu = new Label();
        lblKpiTongThuSub = new Label();
        pnlContentWrap = new Panel();
        pnlTableCard = new Panel();
        dgvSoQuy = new DataGridView();
        pagination = new PaginationControl();
        pnlToolbar.SuspendLayout();
        tlpToolbar.SuspendLayout();
        flpFilterRow1.SuspendLayout();
        pnlActionRow2.SuspendLayout();
        flpSearchLeft.SuspendLayout();
        flpActionsRight.SuspendLayout();
        tlpKpi.SuspendLayout();
        pnlKpi1.SuspendLayout();
        pnlKpi2.SuspendLayout();
        pnlKpi3.SuspendLayout();
        pnlKpi4.SuspendLayout();
        pnlContentWrap.SuspendLayout();
        pnlTableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSoQuy).BeginInit();
        SuspendLayout();

        // pnlToolbar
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

        // Tầng 1: Lọc Ngày, Kỳ, Thu ngân, Hình thức
        flpFilterRow1.AutoSize = true;
        flpFilterRow1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFilterRow1.Dock = DockStyle.Fill;
        flpFilterRow1.FlowDirection = FlowDirection.LeftToRight;
        flpFilterRow1.Margin = new Padding(0, 0, 0, 6);

        chkLocNgay.AutoSize = true;
        chkLocNgay.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        chkLocNgay.ForeColor = Color.FromArgb(51, 65, 85);
        chkLocNgay.Margin = new Padding(0, 5, 5, 0);
        chkLocNgay.Text = "Từ ngày:";
        chkLocNgay.CheckedChanged += chkLocNgay_CheckedChanged;

        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpTuNgay.Enabled = false;
        dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.Margin = new Padding(0, 2, 8, 0);
        dtpTuNgay.Size = new Size(112, 25);
        dtpTuNgay.ValueChanged += Filter_Changed;

        lblDen.AutoSize = true;
        lblDen.Font = new Font("Segoe UI", 9.25F);
        lblDen.ForeColor = Color.FromArgb(51, 65, 85);
        lblDen.Margin = new Padding(0, 6, 5, 0);
        lblDen.Text = "Đến:";

        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Enabled = false;
        dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.Margin = new Padding(0, 2, 12, 0);
        dtpDenNgay.Size = new Size(112, 25);
        dtpDenNgay.ValueChanged += Filter_Changed;

        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI", 9.25F);
        lblKy.ForeColor = Color.FromArgb(51, 65, 85);
        lblKy.Margin = new Padding(0, 6, 5, 0);
        lblKy.Text = "Kỳ HĐ:";

        cboLocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKy.Font = new Font("Segoe UI", 9.5F);
        cboLocKy.Margin = new Padding(0, 2, 12, 0);
        cboLocKy.Size = new Size(118, 25);
        cboLocKy.SelectedIndexChanged += Filter_Changed;

        lblThuNgan.AutoSize = true;
        lblThuNgan.Font = new Font("Segoe UI", 9.25F);
        lblThuNgan.ForeColor = Color.FromArgb(51, 65, 85);
        lblThuNgan.Margin = new Padding(0, 6, 5, 0);
        lblThuNgan.Text = "Thu ngân:";

        cboLocThuNgan.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocThuNgan.Font = new Font("Segoe UI", 9.5F);
        cboLocThuNgan.Margin = new Padding(0, 2, 12, 0);
        cboLocThuNgan.Size = new Size(168, 25);
        cboLocThuNgan.SelectedIndexChanged += Filter_Changed;

        lblHinhThuc.AutoSize = true;
        lblHinhThuc.Font = new Font("Segoe UI", 9.25F);
        lblHinhThuc.ForeColor = Color.FromArgb(51, 65, 85);
        lblHinhThuc.Margin = new Padding(0, 6, 5, 0);
        lblHinhThuc.Text = "Hình thức:";

        cboLocHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHinhThuc.Font = new Font("Segoe UI", 9.5F);
        cboLocHinhThuc.Margin = new Padding(0, 2, 0, 0);
        cboLocHinhThuc.Size = new Size(135, 25);
        cboLocHinhThuc.SelectedIndexChanged += Filter_Changed;

        flpFilterRow1.Controls.Add(chkLocNgay);
        flpFilterRow1.Controls.Add(dtpTuNgay);
        flpFilterRow1.Controls.Add(lblDen);
        flpFilterRow1.Controls.Add(dtpDenNgay);
        flpFilterRow1.Controls.Add(lblKy);
        flpFilterRow1.Controls.Add(cboLocKy);
        flpFilterRow1.Controls.Add(lblThuNgan);
        flpFilterRow1.Controls.Add(cboLocThuNgan);
        flpFilterRow1.Controls.Add(lblHinhThuc);
        flpFilterRow1.Controls.Add(cboLocHinhThuc);

        // Tầng 2: Từ khóa tìm kiếm bên trái + Cụm nút đối soát bên phải
        pnlActionRow2.AutoSize = true;
        pnlActionRow2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionRow2.ColumnCount = 2;
        pnlActionRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlActionRow2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlActionRow2.Dock = DockStyle.Fill;
        pnlActionRow2.Margin = new Padding(0);
        pnlActionRow2.MinimumSize = new Size(0, 36);
        pnlActionRow2.RowCount = 1;
        pnlActionRow2.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        flpSearchLeft.AutoSize = true;
        flpSearchLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpSearchLeft.Dock = DockStyle.Fill;
        flpSearchLeft.FlowDirection = FlowDirection.LeftToRight;
        flpSearchLeft.Margin = new Padding(0, 0, 8, 0);
        flpSearchLeft.WrapContents = false;

        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTim.ForeColor = Color.FromArgb(51, 65, 85);
        lblTim.Margin = new Padding(0, 7, 5, 0);
        lblTim.Text = "Từ khóa:";

        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Margin = new Padding(0, 4, 8, 0);
        txtTimKiem.PlaceholderText = "Số phiếu thu, Mã HĐ, Mã KH, Tên KH...";
        txtTimKiem.Size = new Size(235, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        btnTimKiem.AutoSize = true;
        btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTimKiem.Margin = new Padding(0, 0, 6, 0);
        btnTimKiem.MinimumSize = new Size(86, 33);
        btnTimKiem.Padding = new Padding(10, 0, 10, 0);
        btnTimKiem.Text = "Tra cứu";
        btnTimKiem.Click += btnTimKiem_Click;

        btnTaiLai.AutoSize = true;
        btnTaiLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiLai.Margin = new Padding(0);
        btnTaiLai.MinimumSize = new Size(80, 33);
        btnTaiLai.Padding = new Padding(10, 0, 10, 0);
        btnTaiLai.Text = "Đặt lại";
        btnTaiLai.Click += btnTaiLai_Click;

        flpSearchLeft.Controls.Add(lblTim);
        flpSearchLeft.Controls.Add(txtTimKiem);
        flpSearchLeft.Controls.Add(btnTimKiem);
        flpSearchLeft.Controls.Add(btnTaiLai);

        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Dock = DockStyle.Top;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.Margin = new Padding(0);
        flpActionsRight.WrapContents = false;

        btnXemHoaDon.AutoSize = true;
        btnXemHoaDon.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXemHoaDon.Margin = new Padding(0, 0, 8, 0);
        btnXemHoaDon.MinimumSize = new Size(138, 34);
        btnXemHoaDon.Padding = new Padding(12, 0, 12, 0);
        btnXemHoaDon.Text = "🔍 Xem Hóa đơn";
        btnXemHoaDon.Click += btnXemHoaDon_Click;

        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Margin = new Padding(0, 0, 8, 0);
        btnXuatExcel.MinimumSize = new Size(136, 34);
        btnXuatExcel.Padding = new Padding(12, 0, 12, 0);
        btnXuatExcel.Text = "📥 Xuất Excel Sổ quỹ";
        btnXuatExcel.Click += btnXuatExcel_Click;

        btnInBangKe.AutoSize = true;
        btnInBangKe.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnInBangKe.Margin = new Padding(0);
        btnInBangKe.MinimumSize = new Size(165, 34);
        btnInBangKe.Padding = new Padding(12, 0, 12, 0);
        btnInBangKe.Text = "🖨️ In Bảng kê nộp quỹ";
        btnInBangKe.Click += btnInBangKe_Click;

        flpActionsRight.Controls.Add(btnXemHoaDon);
        flpActionsRight.Controls.Add(btnXuatExcel);
        flpActionsRight.Controls.Add(btnInBangKe);

        pnlActionRow2.Controls.Add(flpSearchLeft, 0, 0);
        pnlActionRow2.Controls.Add(flpActionsRight, 1, 0);

        tlpToolbar.Controls.Add(flpFilterRow1, 0, 0);
        tlpToolbar.Controls.Add(pnlActionRow2, 0, 1);

        // tlpKpi - 4 Thẻ đối soát tài chính
        tlpKpi.BackColor = Color.FromArgb(241, 245, 249);
        tlpKpi.ColumnCount = 4;
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.Controls.Add(pnlKpi1, 0, 0);
        tlpKpi.Controls.Add(pnlKpi2, 1, 0);
        tlpKpi.Controls.Add(pnlKpi3, 2, 0);
        tlpKpi.Controls.Add(pnlKpi4, 3, 0);
        tlpKpi.Dock = DockStyle.Top;
        tlpKpi.Height = 104;
        tlpKpi.Padding = new Padding(10, 8, 10, 4);
        tlpKpi.RowCount = 1;
        tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // KPI 1 - Tiền mặt
        pnlKpi1.BackColor = Color.White;
        pnlKpi1.Controls.Add(lblKpiTienMatSub);
        pnlKpi1.Controls.Add(lblKpiTienMat);
        pnlKpi1.Controls.Add(lblKpi1Title);
        pnlKpi1.Dock = DockStyle.Fill;
        pnlKpi1.Margin = new Padding(4);

        lblKpi1Title.AutoSize = true;
        lblKpi1Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi1Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi1Title.Location = new Point(14, 9);
        lblKpi1Title.Text = "💵 QUỸ TIỀN MẶT PHẢI NỘP";

        lblKpiTienMat.AutoSize = true;
        lblKpiTienMat.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblKpiTienMat.ForeColor = Color.FromArgb(22, 163, 74);
        lblKpiTienMat.Location = new Point(14, 33);
        lblKpiTienMat.Text = "0 đ";

        lblKpiTienMatSub.AutoSize = true;
        lblKpiTienMatSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiTienMatSub.ForeColor = Color.FromArgb(71, 85, 105);
        lblKpiTienMatSub.Location = new Point(14, 66);
        lblKpiTienMatSub.Text = "Số phiếu thu tiền mặt: 0";

        // KPI 2 - Chuyển khoản
        pnlKpi2.BackColor = Color.White;
        pnlKpi2.Controls.Add(lblKpiChuyenKhoanSub);
        pnlKpi2.Controls.Add(lblKpiChuyenKhoan);
        pnlKpi2.Controls.Add(lblKpi2Title);
        pnlKpi2.Dock = DockStyle.Fill;
        pnlKpi2.Margin = new Padding(4);

        lblKpi2Title.AutoSize = true;
        lblKpi2Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi2Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi2Title.Location = new Point(14, 9);
        lblKpi2Title.Text = "🏦 CHUYỂN KHOẢN NGÂN HÀNG";

        lblKpiChuyenKhoan.AutoSize = true;
        lblKpiChuyenKhoan.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblKpiChuyenKhoan.ForeColor = Color.FromArgb(2, 132, 199);
        lblKpiChuyenKhoan.Location = new Point(14, 33);
        lblKpiChuyenKhoan.Text = "0 đ";

        lblKpiChuyenKhoanSub.AutoSize = true;
        lblKpiChuyenKhoanSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiChuyenKhoanSub.ForeColor = Color.FromArgb(71, 85, 105);
        lblKpiChuyenKhoanSub.Location = new Point(14, 66);
        lblKpiChuyenKhoanSub.Text = "Số giao dịch CK/UNC: 0";

        // KPI 3 - Thuế VAT & Phí BVMT
        pnlKpi3.BackColor = Color.White;
        pnlKpi3.Controls.Add(lblKpiThuePhiSub);
        pnlKpi3.Controls.Add(lblKpiThuePhi);
        pnlKpi3.Controls.Add(lblKpi3Title);
        pnlKpi3.Dock = DockStyle.Fill;
        pnlKpi3.Margin = new Padding(4);

        lblKpi3Title.AutoSize = true;
        lblKpi3Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi3Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi3Title.Location = new Point(14, 9);
        lblKpi3Title.Text = "🧾 THUẾ VAT & PHÍ BVMT ĐÃ THU";

        lblKpiThuePhi.AutoSize = true;
        lblKpiThuePhi.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblKpiThuePhi.ForeColor = Color.FromArgb(180, 83, 9);
        lblKpiThuePhi.Location = new Point(14, 33);
        lblKpiThuePhi.Text = "0 đ";

        lblKpiThuePhiSub.AutoSize = true;
        lblKpiThuePhiSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiThuePhiSub.ForeColor = Color.FromArgb(71, 85, 105);
        lblKpiThuePhiSub.Location = new Point(14, 66);
        lblKpiThuePhiSub.Text = "VAT: 0 đ | BVMT: 0 đ";

        // KPI 4 - Tổng thực thu
        pnlKpi4.BackColor = Color.White;
        pnlKpi4.Controls.Add(lblKpiTongThuSub);
        pnlKpi4.Controls.Add(lblKpiTongThu);
        pnlKpi4.Controls.Add(lblKpi4Title);
        pnlKpi4.Dock = DockStyle.Fill;
        pnlKpi4.Margin = new Padding(4);

        lblKpi4Title.AutoSize = true;
        lblKpi4Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi4Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi4Title.Location = new Point(14, 9);
        lblKpi4Title.Text = "✅ TỔNG THỰC THU SỔ QUỸ";

        lblKpiTongThu.AutoSize = true;
        lblKpiTongThu.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblKpiTongThu.ForeColor = Color.FromArgb(30, 58, 138);
        lblKpiTongThu.Location = new Point(14, 33);
        lblKpiTongThu.Text = "0 đ";

        lblKpiTongThuSub.AutoSize = true;
        lblKpiTongThuSub.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblKpiTongThuSub.ForeColor = Color.FromArgb(30, 58, 138);
        lblKpiTongThuSub.Location = new Point(14, 66);
        lblKpiTongThuSub.Text = "Tổng cộng: 0 phiếu thu";

        // pnlContentWrap
        pnlContentWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlContentWrap.Controls.Add(pnlTableCard);
        pnlContentWrap.Dock = DockStyle.Fill;
        pnlContentWrap.Padding = new Padding(14, 6, 14, 14);

        pnlTableCard.BackColor = Color.White;
        pnlTableCard.Controls.Add(dgvSoQuy);
        pnlTableCard.Controls.Add(pagination);
        pnlTableCard.Dock = DockStyle.Fill;

        dgvSoQuy.Dock = DockStyle.Fill;
        dgvSoQuy.CellDoubleClick += dgvSoQuy_CellDoubleClick;
        dgvSoQuy.ColumnHeaderMouseClick += dgvSoQuy_ColumnHeaderMouseClick;

        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // frmDoiSoatThuNgan
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 665);
        Controls.Add(pnlContentWrap);
        Controls.Add(tlpKpi);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        Name = "frmDoiSoatThuNgan";
        Text = "Đối soát Phiếu thu & Chốt Sổ quỹ Thu ngân";
        Load += frmDoiSoatThuNgan_Load;
        KeyDown += frmDoiSoatThuNgan_KeyDown;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        tlpToolbar.ResumeLayout(false);
        tlpToolbar.PerformLayout();
        flpFilterRow1.ResumeLayout(false);
        flpFilterRow1.PerformLayout();
        pnlActionRow2.ResumeLayout(false);
        pnlActionRow2.PerformLayout();
        flpSearchLeft.ResumeLayout(false);
        flpSearchLeft.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        tlpKpi.ResumeLayout(false);
        pnlKpi1.ResumeLayout(false);
        pnlKpi1.PerformLayout();
        pnlKpi2.ResumeLayout(false);
        pnlKpi2.PerformLayout();
        pnlKpi3.ResumeLayout(false);
        pnlKpi3.PerformLayout();
        pnlKpi4.ResumeLayout(false);
        pnlKpi4.PerformLayout();
        pnlContentWrap.ResumeLayout(false);
        pnlTableCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSoQuy).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlToolbar;
    private TableLayoutPanel tlpToolbar;
    private FlowLayoutPanel flpFilterRow1;
    private CheckBox chkLocNgay;
    private DateTimePicker dtpTuNgay;
    private Label lblDen;
    private DateTimePicker dtpDenNgay;
    private Label lblKy;
    private ComboBox cboLocKy;
    private Label lblThuNgan;
    private ComboBox cboLocThuNgan;
    private Label lblHinhThuc;
    private ComboBox cboLocHinhThuc;
    private TableLayoutPanel pnlActionRow2;
    private FlowLayoutPanel flpSearchLeft;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private FlowLayoutPanel flpActionsRight;
    private Button btnXemHoaDon;
    private Button btnXuatExcel;
    private Button btnInBangKe;
    private TableLayoutPanel tlpKpi;
    private Panel pnlKpi1;
    private Label lblKpi1Title;
    private Label lblKpiTienMat;
    private Label lblKpiTienMatSub;
    private Panel pnlKpi2;
    private Label lblKpi2Title;
    private Label lblKpiChuyenKhoan;
    private Label lblKpiChuyenKhoanSub;
    private Panel pnlKpi3;
    private Label lblKpi3Title;
    private Label lblKpiThuePhi;
    private Label lblKpiThuePhiSub;
    private Panel pnlKpi4;
    private Label lblKpi4Title;
    private Label lblKpiTongThu;
    private Label lblKpiTongThuSub;
    private Panel pnlContentWrap;
    private Panel pnlTableCard;
    private DataGridView dgvSoQuy;
    private PaginationControl pagination;
}
