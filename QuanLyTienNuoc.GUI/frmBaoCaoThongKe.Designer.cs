namespace QuanLyTienNuoc.GUI;

partial class frmBaoCaoThongKe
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
        pnlFilter = new Panel();
        lblLoaiBaoCao = new Label();
        cboLoaiBaoCao = new ComboBox();
        lblNam = new Label();
        cboNam = new ComboBox();
        lblKy = new Label();
        cboKy = new ComboBox();
        cboPhamViNgay = new ComboBox();
        lblNamTongKet = new Label();
        cboNamTongKet = new ComboBox();
        lblThang = new Label();
        cboThang = new ComboBox();
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        pnlThaoTac = new FlowLayoutPanel();
        lblNhomKhachHang = new Label();
        cboNhomKhachHang = new ComboBox();
        btnThongKe = new Button();
        btnXuatExcel = new Button();
        btnInBaoCao = new Button();
        tlpKpi = new TableLayoutPanel();
        pnlKpi1 = new Panel();
        lblKpi1Title = new Label();
        lblKpiSanLuong = new Label();
        lblKpiSanLuongSub = new Label();
        pnlKpi2 = new Panel();
        lblKpi2Title = new Label();
        lblKpiPhatSinh = new Label();
        lblKpiPhatSinhSub = new Label();
        pnlKpi3 = new Panel();
        lblKpi3Title = new Label();
        lblKpiDaThu = new Label();
        lblKpiDaThuSub = new Label();
        pnlKpi4 = new Panel();
        lblKpi4Title = new Label();
        lblKpiCongNo = new Label();
        lblKpiCongNoSub = new Label();
        tlpCharts = new TableLayoutPanel();
        pnlChartLeftWrap = new Panel();
        lblChartLeftTitle = new Label();
        pnlChartTheoKy = new Panel();
        pnlChartRightWrap = new Panel();
        lblChartRightTitle = new Label();
        pnlChartTheoNhom = new Panel();
        pnlCenter = new Panel();
        lblGridHeader = new Label();
        dgvBaoCao = new DataGridView();
        pagination = new PaginationControl();
        pnlFilter.SuspendLayout();
        pnlThaoTac.SuspendLayout();
        tlpKpi.SuspendLayout();
        pnlKpi1.SuspendLayout();
        pnlKpi2.SuspendLayout();
        pnlKpi3.SuspendLayout();
        pnlKpi4.SuspendLayout();
        tlpCharts.SuspendLayout();
        pnlChartLeftWrap.SuspendLayout();
        pnlChartRightWrap.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(pnlThaoTac);
        pnlFilter.Controls.Add(cboLoaiBaoCao);
        pnlFilter.Controls.Add(lblLoaiBaoCao);
        pnlFilter.Controls.Add(cboKy);
        pnlFilter.Controls.Add(lblKy);
        pnlFilter.Controls.Add(cboNam);
        pnlFilter.Controls.Add(lblNam);
        pnlFilter.Controls.Add(cboPhamViNgay);
        pnlFilter.Controls.Add(lblNamTongKet);
        pnlFilter.Controls.Add(cboNamTongKet);
        pnlFilter.Controls.Add(lblThang);
        pnlFilter.Controls.Add(cboThang);
        pnlFilter.Controls.Add(lblTuNgay);
        pnlFilter.Controls.Add(dtpTuNgay);
        pnlFilter.Controls.Add(lblDenNgay);
        pnlFilter.Controls.Add(dtpDenNgay);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 91;

        lblLoaiBaoCao.AutoSize = true;
        lblLoaiBaoCao.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblLoaiBaoCao.Location = new Point(16, 17);
        lblLoaiBaoCao.Text = "Báo cáo";

        cboLoaiBaoCao.AccessibleName = "Loại báo cáo";
        cboLoaiBaoCao.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoaiBaoCao.Location = new Point(86, 13);
        cboLoaiBaoCao.Size = new Size(212, 25);
        cboLoaiBaoCao.TabIndex = 0;
        cboLoaiBaoCao.SelectedIndexChanged += LoaiBaoCao_Changed;

        // lblNam
        lblNam.AutoSize = true;
        lblNam.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblNam.Location = new Point(306, 17);
        lblNam.Text = "Năm báo cáo:";

        // cboNam
        cboNam.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNam.Font = new Font("Segoe UI", 9.5F);
        cboNam.Location = new Point(403, 13);
        cboNam.Size = new Size(121, 25);
        cboNam.TabIndex = 1;
        cboNam.SelectedIndexChanged += NamBaoCao_Changed;

        // lblKy
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblKy.Location = new Point(536, 17);
        lblKy.Text = "Kỳ ghi chỉ số:";

        // cboKy
        cboKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKy.Font = new Font("Segoe UI", 9.5F);
        cboKy.Location = new Point(632, 13);
        cboKy.Size = new Size(140, 25);
        cboKy.TabIndex = 2;
        cboKy.SelectedIndexChanged += Filter_Changed;

        cboPhamViNgay.AccessibleName = "Cách lọc tổng kết doanh thu";
        cboPhamViNgay.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhamViNgay.Items.AddRange(new object[] { "Theo tháng", "Theo khoảng ngày" });
        cboPhamViNgay.Location = new Point(306, 13);
        cboPhamViNgay.Size = new Size(132, 25);
        cboPhamViNgay.TabIndex = 1;
        cboPhamViNgay.Visible = false;
        cboPhamViNgay.SelectedIndexChanged += PhamViBaoCao_Changed;

        lblNamTongKet.AutoSize = true;
        lblNamTongKet.Location = new Point(450, 17);
        lblNamTongKet.Text = "Năm báo cáo";
        lblNamTongKet.Visible = false;
        cboNamTongKet.AccessibleName = "Năm báo cáo doanh thu";
        cboNamTongKet.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNamTongKet.Location = new Point(534, 13);
        cboNamTongKet.Size = new Size(78, 25);
        cboNamTongKet.TabIndex = 2;
        cboNamTongKet.Visible = false;
        cboNamTongKet.SelectedIndexChanged += Filter_Changed;

        lblThang.AutoSize = true;
        lblThang.Location = new Point(623, 17);
        lblThang.Text = "Tháng";
        lblThang.Visible = false;
        cboThang.AccessibleName = "Tháng báo cáo doanh thu";
        cboThang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboThang.Location = new Point(675, 13);
        cboThang.Size = new Size(97, 25);
        cboThang.TabIndex = 3;
        cboThang.Visible = false;
        cboThang.SelectedIndexChanged += Filter_Changed;

        lblTuNgay.AutoSize = true;
        lblTuNgay.Location = new Point(450, 17);
        lblTuNgay.Text = "Từ ngày";
        lblTuNgay.Visible = false;
        dtpTuNgay.AccessibleName = "Từ ngày thu";
        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpTuNgay.Location = new Point(499, 13);
        dtpTuNgay.Size = new Size(105, 25);
        dtpTuNgay.TabIndex = 2;
        dtpTuNgay.Visible = false;
        dtpTuNgay.ValueChanged += Filter_Changed;

        lblDenNgay.AutoSize = true;
        lblDenNgay.Location = new Point(612, 17);
        lblDenNgay.Text = "Đến ngày";
        lblDenNgay.Visible = false;
        dtpDenNgay.AccessibleName = "Đến ngày thu";
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Location = new Point(673, 13);
        dtpDenNgay.Size = new Size(106, 25);
        dtpDenNgay.TabIndex = 3;
        dtpDenNgay.Visible = false;
        dtpDenNgay.ValueChanged += Filter_Changed;

        pnlThaoTac.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlThaoTac.Location = new Point(16, 46);
        pnlThaoTac.Size = new Size(1113, 40);
        pnlThaoTac.TabIndex = 4;
        pnlThaoTac.WrapContents = false;
        pnlThaoTac.Controls.Add(lblNhomKhachHang);
        pnlThaoTac.Controls.Add(cboNhomKhachHang);
        pnlThaoTac.Controls.Add(btnThongKe);
        pnlThaoTac.Controls.Add(btnXuatExcel);
        pnlThaoTac.Controls.Add(btnInBaoCao);

        lblNhomKhachHang.AutoSize = true;
        lblNhomKhachHang.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblNhomKhachHang.Margin = new Padding(0, 8, 9, 0);
        lblNhomKhachHang.Text = "Nhóm khách hàng";

        cboNhomKhachHang.AccessibleName = "Nhóm khách hàng";
        cboNhomKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNhomKhachHang.Margin = new Padding(0, 4, 12, 0);
        cboNhomKhachHang.Size = new Size(150, 25);
        cboNhomKhachHang.TabIndex = 0;
        cboNhomKhachHang.SelectedIndexChanged += PhamViBaoCao_Changed;

        // btnThongKe
        btnThongKe.Margin = new Padding(0, 0, 8, 0);
        btnThongKe.Size = new Size(125, 34);
        btnThongKe.TabIndex = 1;
        btnThongKe.Text = "Tổng hợp (F5)";
        btnThongKe.Click += btnThongKe_Click;

        // btnXuatExcel
        btnXuatExcel.Margin = new Padding(0, 0, 8, 0);
        btnXuatExcel.Size = new Size(127, 34);
        btnXuatExcel.TabIndex = 2;
        btnXuatExcel.Text = "Xuất CSV";
        btnXuatExcel.Click += btnXuatExcel_Click;

        // btnInBaoCao
        btnInBaoCao.Margin = new Padding(0);
        btnInBaoCao.Size = new Size(151, 34);
        btnInBaoCao.TabIndex = 3;
        btnInBaoCao.Text = "In báo cáo (Ctrl+P)";
        btnInBaoCao.Click += btnInBaoCao_Click;

        // tlpKpi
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
        tlpKpi.Height = 118;
        tlpKpi.Padding = new Padding(8, 8, 8, 4);
        tlpKpi.RowCount = 1;
        tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // KPI 1
        pnlKpi1.BackColor = Color.White;
        pnlKpi1.Controls.Add(lblKpiSanLuongSub);
        pnlKpi1.Controls.Add(lblKpiSanLuong);
        pnlKpi1.Controls.Add(lblKpi1Title);
        pnlKpi1.Dock = DockStyle.Fill;
        pnlKpi1.Margin = new Padding(4);

        lblKpi1Title.AutoSize = true;
        lblKpi1Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi1Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi1Title.Location = new Point(14, 10);
        lblKpi1Title.Text = "💧 TỔNG SẢN LƯỢNG TIÊU THỤ";

        lblKpiSanLuong.AutoSize = true;
        lblKpiSanLuong.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblKpiSanLuong.ForeColor = Color.FromArgb(2, 132, 199);
        lblKpiSanLuong.Location = new Point(14, 34);
        lblKpiSanLuong.Text = "0 m³";

        lblKpiSanLuongSub.AutoSize = true;
        lblKpiSanLuongSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiSanLuongSub.ForeColor = Color.FromArgb(71, 85, 105);
        lblKpiSanLuongSub.Location = new Point(15, 72);
        lblKpiSanLuongSub.Text = "Tổng số hóa đơn: 0";

        // KPI 2
        pnlKpi2.BackColor = Color.White;
        pnlKpi2.Controls.Add(lblKpiPhatSinhSub);
        pnlKpi2.Controls.Add(lblKpiPhatSinh);
        pnlKpi2.Controls.Add(lblKpi2Title);
        pnlKpi2.Dock = DockStyle.Fill;
        pnlKpi2.Margin = new Padding(4);

        lblKpi2Title.AutoSize = true;
        lblKpi2Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi2Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi2Title.Location = new Point(14, 10);
        lblKpi2Title.Text = "🧾 TỔNG DOANH THU PHÁT SINH";

        lblKpiPhatSinh.AutoSize = true;
        lblKpiPhatSinh.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblKpiPhatSinh.ForeColor = Color.FromArgb(30, 58, 138);
        lblKpiPhatSinh.Location = new Point(14, 35);
        lblKpiPhatSinh.Text = "0 đ";

        lblKpiPhatSinhSub.AutoSize = true;
        lblKpiPhatSinhSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiPhatSinhSub.ForeColor = Color.FromArgb(71, 85, 105);
        lblKpiPhatSinhSub.Location = new Point(15, 72);
        lblKpiPhatSinhSub.Text = "Bao gồm VAT & Phí BVMT";

        // KPI 3
        pnlKpi3.BackColor = Color.White;
        pnlKpi3.Controls.Add(lblKpiDaThuSub);
        pnlKpi3.Controls.Add(lblKpiDaThu);
        pnlKpi3.Controls.Add(lblKpi3Title);
        pnlKpi3.Dock = DockStyle.Fill;
        pnlKpi3.Margin = new Padding(4);

        lblKpi3Title.AutoSize = true;
        lblKpi3Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi3Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi3Title.Location = new Point(14, 10);
        lblKpi3Title.Text = "✅ DOANH THU ĐÃ THU";

        lblKpiDaThu.AutoSize = true;
        lblKpiDaThu.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblKpiDaThu.ForeColor = Color.FromArgb(22, 163, 74);
        lblKpiDaThu.Location = new Point(14, 35);
        lblKpiDaThu.Text = "0 đ";

        lblKpiDaThuSub.AutoSize = true;
        lblKpiDaThuSub.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblKpiDaThuSub.ForeColor = Color.FromArgb(21, 128, 61);
        lblKpiDaThuSub.Location = new Point(15, 72);
        lblKpiDaThuSub.Text = "Tỷ lệ thu đạt: 0%";

        // KPI 4
        pnlKpi4.BackColor = Color.White;
        pnlKpi4.Controls.Add(lblKpiCongNoSub);
        pnlKpi4.Controls.Add(lblKpiCongNo);
        pnlKpi4.Controls.Add(lblKpi4Title);
        pnlKpi4.Dock = DockStyle.Fill;
        pnlKpi4.Margin = new Padding(4);

        lblKpi4Title.AutoSize = true;
        lblKpi4Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi4Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi4Title.Location = new Point(14, 10);
        lblKpi4Title.Text = "⏳ CÔNG NỢ TỒN ĐỌNG";

        lblKpiCongNo.AutoSize = true;
        lblKpiCongNo.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblKpiCongNo.ForeColor = Color.FromArgb(220, 38, 38);
        lblKpiCongNo.Location = new Point(14, 35);
        lblKpiCongNo.Text = "0 đ";

        lblKpiCongNoSub.AutoSize = true;
        lblKpiCongNoSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiCongNoSub.ForeColor = Color.FromArgb(185, 28, 28);
        lblKpiCongNoSub.Location = new Point(15, 72);
        lblKpiCongNoSub.Text = "Cần đôn đốc thu hồi";

        // tlpCharts
        tlpCharts.BackColor = Color.FromArgb(241, 245, 249);
        tlpCharts.ColumnCount = 2;
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        tlpCharts.Controls.Add(pnlChartLeftWrap, 0, 0);
        tlpCharts.Controls.Add(pnlChartRightWrap, 1, 0);
        tlpCharts.Dock = DockStyle.Top;
        tlpCharts.Height = 198;
        tlpCharts.Padding = new Padding(8, 2, 8, 4);
        tlpCharts.RowCount = 1;
        tlpCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // pnlChartLeftWrap
        pnlChartLeftWrap.BackColor = Color.White;
        pnlChartLeftWrap.Controls.Add(pnlChartTheoKy);
        pnlChartLeftWrap.Controls.Add(lblChartLeftTitle);
        pnlChartLeftWrap.Dock = DockStyle.Fill;
        pnlChartLeftWrap.Margin = new Padding(4);
        pnlChartLeftWrap.Padding = new Padding(12, 8, 12, 8);

        lblChartLeftTitle.Dock = DockStyle.Top;
        lblChartLeftTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblChartLeftTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblChartLeftTitle.Height = 24;
        lblChartLeftTitle.Text = "📊 BIỂU ĐỒ PHÁT SINH & ĐÃ THU THEO KỲ";

        pnlChartTheoKy.Dock = DockStyle.Fill;
        pnlChartTheoKy.Paint += pnlChartTheoKy_Paint;

        // pnlChartRightWrap
        pnlChartRightWrap.BackColor = Color.White;
        pnlChartRightWrap.Controls.Add(pnlChartTheoNhom);
        pnlChartRightWrap.Controls.Add(lblChartRightTitle);
        pnlChartRightWrap.Dock = DockStyle.Fill;
        pnlChartRightWrap.Margin = new Padding(4);
        pnlChartRightWrap.Padding = new Padding(12, 8, 12, 8);

        lblChartRightTitle.Dock = DockStyle.Top;
        lblChartRightTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblChartRightTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblChartRightTitle.Height = 24;
        lblChartRightTitle.Text = "CƠ CẤU PHÁT SINH THEO NHÓM KHÁCH HÀNG";

        pnlChartTheoNhom.Dock = DockStyle.Fill;
        pnlChartTheoNhom.Paint += pnlChartTheoNhom_Paint;

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvBaoCao);
        pnlCenter.Controls.Add(pagination);
        pnlCenter.Controls.Add(lblGridHeader);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(12, 2, 12, 12);

        // lblGridHeader
        lblGridHeader.BackColor = Color.White;
        lblGridHeader.Dock = DockStyle.Top;
        lblGridHeader.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblGridHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblGridHeader.Height = 34;
        lblGridHeader.Padding = new Padding(12, 0, 0, 0);
        lblGridHeader.AutoEllipsis = true;
        lblGridHeader.Text = "SẢN LƯỢNG & TIỀN NƯỚC THEO NHÓM KHÁCH HÀNG";
        lblGridHeader.TextAlign = ContentAlignment.MiddleLeft;

        // pagination
        pagination.Dock = DockStyle.Bottom;
        pagination.PageChanged += pagination_PageChanged;

        // dgvBaoCao
        dgvBaoCao.Dock = DockStyle.Fill;
        dgvBaoCao.ColumnHeaderMouseClick += dgvBaoCao_ColumnHeaderMouseClick;

        // frmBaoCaoThongKe
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1145, 670);
        Controls.Add(pnlCenter);
        Controls.Add(tlpCharts);
        Controls.Add(tlpKpi);
        Controls.Add(pnlFilter);
        KeyPreview = true;
        Name = "frmBaoCaoThongKe";
        Text = "Báo cáo tiền nước";
        Load += frmBaoCaoThongKe_Load;
        KeyDown += frmBaoCaoThongKe_KeyDown;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlThaoTac.ResumeLayout(false);
        pnlThaoTac.PerformLayout();
        tlpKpi.ResumeLayout(false);
        pnlKpi1.ResumeLayout(false);
        pnlKpi1.PerformLayout();
        pnlKpi2.ResumeLayout(false);
        pnlKpi2.PerformLayout();
        pnlKpi3.ResumeLayout(false);
        pnlKpi3.PerformLayout();
        pnlKpi4.ResumeLayout(false);
        pnlKpi4.PerformLayout();
        tlpCharts.ResumeLayout(false);
        pnlChartLeftWrap.ResumeLayout(false);
        pnlChartRightWrap.ResumeLayout(false);
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblLoaiBaoCao;
    private ComboBox cboLoaiBaoCao;
    private Label lblNam;
    private ComboBox cboNam;
    private Label lblKy;
    private ComboBox cboKy;
    private ComboBox cboPhamViNgay;
    private Label lblNamTongKet;
    private ComboBox cboNamTongKet;
    private Label lblThang;
    private ComboBox cboThang;
    private Label lblTuNgay;
    private DateTimePicker dtpTuNgay;
    private Label lblDenNgay;
    private DateTimePicker dtpDenNgay;
    private FlowLayoutPanel pnlThaoTac;
    private Label lblNhomKhachHang;
    private ComboBox cboNhomKhachHang;
    private Button btnThongKe;
    private Button btnXuatExcel;
    private Button btnInBaoCao;
    private TableLayoutPanel tlpKpi;
    private Panel pnlKpi1;
    private Label lblKpi1Title;
    private Label lblKpiSanLuong;
    private Label lblKpiSanLuongSub;
    private Panel pnlKpi2;
    private Label lblKpi2Title;
    private Label lblKpiPhatSinh;
    private Label lblKpiPhatSinhSub;
    private Panel pnlKpi3;
    private Label lblKpi3Title;
    private Label lblKpiDaThu;
    private Label lblKpiDaThuSub;
    private Panel pnlKpi4;
    private Label lblKpi4Title;
    private Label lblKpiCongNo;
    private Label lblKpiCongNoSub;
    private TableLayoutPanel tlpCharts;
    private Panel pnlChartLeftWrap;
    private Label lblChartLeftTitle;
    private Panel pnlChartTheoKy;
    private Panel pnlChartRightWrap;
    private Label lblChartRightTitle;
    private Panel pnlChartTheoNhom;
    private Panel pnlCenter;
    private Label lblGridHeader;
    private DataGridView dgvBaoCao;
    private PaginationControl pagination;
}
