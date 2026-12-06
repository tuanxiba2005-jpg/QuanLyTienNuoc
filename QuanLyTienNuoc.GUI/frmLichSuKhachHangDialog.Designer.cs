namespace QuanLyTienNuoc.GUI;

partial class frmLichSuKhachHangDialog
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
        pnlHeader = new Panel();
        lblDialogTitle = new Label();
        lblDialogSub = new Label();
        pnlSummaryBar = new Panel();
        lblThongTinHopDong = new Label();
        lblTongKetCongNo = new Label();
        pnlBody = new Panel();
        pnlDongHoSection = new Panel();
        lblSectionDongHo = new Label();
        dgvDongHo = new DataGridView();
        pnlHoaDonSection = new Panel();
        lblSectionHoaDon = new Label();
        dgvHoaDon = new DataGridView();
        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnDong = new Button();
        btnXuatExcel = new Button();
        btnXemChiTietHD = new Button();
        pnlHeader.SuspendLayout();
        pnlSummaryBar.SuspendLayout();
        pnlBody.SuspendLayout();
        pnlDongHoSection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDongHo).BeginInit();
        pnlHoaDonSection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(lblDialogSub);
        pnlHeader.Controls.Add(lblDialogTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(20, 12, 20, 12);
        pnlHeader.Size = new Size(940, 66);
        pnlHeader.TabIndex = 0;
        // 
        // lblDialogTitle
        // 
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.White;
        lblDialogTitle.Location = new Point(20, 12);
        lblDialogTitle.Name = "lblDialogTitle";
        lblDialogTitle.Size = new Size(445, 23);
        lblDialogTitle.TabIndex = 0;
        lblDialogTitle.Text = "TRA CỨU HỒ SƠ, ĐỒNG HỒ & LỊCH SỬ TIÊU THỤ KHÁCH HÀNG";
        // 
        // lblDialogSub
        // 
        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Location = new Point(20, 35);
        lblDialogSub.Name = "lblDialogSub";
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Size = new Size(510, 19);
        lblDialogSub.TabIndex = 1;
        lblDialogSub.Text = "Chức năng CSKH 360°: Tra cứu hợp đồng, đồng hồ lắp đặt, sản lượng và công nợ các kỳ";
        // 
        // pnlSummaryBar
        // 
        pnlSummaryBar.AutoSize = true;
        pnlSummaryBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSummaryBar.BackColor = Color.White;
        pnlSummaryBar.Controls.Add(lblTongKetCongNo);
        pnlSummaryBar.Controls.Add(lblThongTinHopDong);
        pnlSummaryBar.Dock = DockStyle.Top;
        pnlSummaryBar.Location = new Point(0, 66);
        pnlSummaryBar.Name = "pnlSummaryBar";
        pnlSummaryBar.Padding = new Padding(20, 10, 20, 10);
        pnlSummaryBar.Size = new Size(940, 62);
        pnlSummaryBar.TabIndex = 1;
        // 
        // lblThongTinHopDong
        // 
        lblThongTinHopDong.AutoSize = true;
        lblThongTinHopDong.Dock = DockStyle.Top;
        lblThongTinHopDong.Font = new Font("Segoe UI", 9.5F);
        lblThongTinHopDong.ForeColor = Color.FromArgb(30, 41, 59);
        lblThongTinHopDong.Location = new Point(20, 10);
        lblThongTinHopDong.Name = "lblThongTinHopDong";
        lblThongTinHopDong.Size = new Size(320, 17);
        lblThongTinHopDong.TabIndex = 0;
        lblThongTinHopDong.Text = "Thông tin hợp đồng khách hàng";
        // 
        // lblTongKetCongNo
        // 
        lblTongKetCongNo.AutoSize = true;
        lblTongKetCongNo.Dock = DockStyle.Top;
        lblTongKetCongNo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTongKetCongNo.ForeColor = Color.FromArgb(30, 58, 138);
        lblTongKetCongNo.Location = new Point(20, 27);
        lblTongKetCongNo.Name = "lblTongKetCongNo";
        lblTongKetCongNo.Padding = new Padding(0, 4, 0, 0);
        lblTongKetCongNo.Size = new Size(280, 21);
        lblTongKetCongNo.TabIndex = 1;
        lblTongKetCongNo.Text = "Tổng kết tiêu thụ & tình trạng thanh toán";
        // 
        // pnlFooter
        // 
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 576);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(940, 58);
        pnlFooter.TabIndex = 3;
        // 
        // flpFooterButtons
        // 
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Controls.Add(btnDong);
        flpFooterButtons.Controls.Add(btnXuatExcel);
        flpFooterButtons.Controls.Add(btnXemChiTietHD);
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Location = new Point(0, 0);
        flpFooterButtons.Name = "flpFooterButtons";
        flpFooterButtons.Padding = new Padding(20, 10, 20, 12);
        flpFooterButtons.Size = new Size(940, 58);
        flpFooterButtons.TabIndex = 0;
        flpFooterButtons.WrapContents = false;
        // 
        // btnDong
        // 
        btnDong.AutoSize = true;
        btnDong.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDong.Location = new Point(824, 10);
        btnDong.Margin = new Padding(0);
        btnDong.MinimumSize = new Size(96, 36);
        btnDong.Name = "btnDong";
        btnDong.Padding = new Padding(14, 0, 14, 0);
        btnDong.Size = new Size(96, 36);
        btnDong.TabIndex = 0;
        btnDong.Text = "Đóng";
        btnDong.Click += btnDong_Click;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuatExcel.Location = new Point(650, 10);
        btnXuatExcel.Margin = new Padding(0, 0, 10, 0);
        btnXuatExcel.MinimumSize = new Size(164, 36);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Padding = new Padding(14, 0, 14, 0);
        btnXuatExcel.Size = new Size(164, 36);
        btnXuatExcel.TabIndex = 1;
        btnXuatExcel.Text = "📥 Xuất Excel Lịch sử";
        btnXuatExcel.Click += btnXuatExcel_Click;
        // 
        // btnXemChiTietHD
        // 
        btnXemChiTietHD.AutoSize = true;
        btnXemChiTietHD.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXemChiTietHD.Location = new Point(450, 10);
        btnXemChiTietHD.Margin = new Padding(0, 0, 10, 0);
        btnXemChiTietHD.MinimumSize = new Size(190, 36);
        btnXemChiTietHD.Name = "btnXemChiTietHD";
        btnXemChiTietHD.Padding = new Padding(14, 0, 14, 0);
        btnXemChiTietHD.Size = new Size(190, 36);
        btnXemChiTietHD.TabIndex = 2;
        btnXemChiTietHD.Text = "🔍 Xem Bậc thang Hóa đơn";
        btnXemChiTietHD.Click += btnXemChiTietHD_Click;
        // 
        // pnlBody
        // 
        pnlBody.BackColor = Color.FromArgb(241, 245, 249);
        pnlBody.Controls.Add(pnlHoaDonSection);
        pnlBody.Controls.Add(pnlDongHoSection);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 128);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new Padding(16, 12, 16, 12);
        pnlBody.Size = new Size(940, 448);
        pnlBody.TabIndex = 2;
        // 
        // pnlDongHoSection
        // 
        pnlDongHoSection.BackColor = Color.White;
        pnlDongHoSection.Controls.Add(dgvDongHo);
        pnlDongHoSection.Controls.Add(lblSectionDongHo);
        pnlDongHoSection.Dock = DockStyle.Top;
        pnlDongHoSection.Location = new Point(16, 12);
        pnlDongHoSection.Name = "pnlDongHoSection";
        pnlDongHoSection.Padding = new Padding(0, 0, 0, 6);
        pnlDongHoSection.Size = new Size(908, 152);
        pnlDongHoSection.TabIndex = 0;
        // 
        // lblSectionDongHo
        // 
        lblSectionDongHo.BackColor = Color.White;
        lblSectionDongHo.Dock = DockStyle.Top;
        lblSectionDongHo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblSectionDongHo.ForeColor = Color.FromArgb(15, 23, 42);
        lblSectionDongHo.Location = new Point(0, 0);
        lblSectionDongHo.Name = "lblSectionDongHo";
        lblSectionDongHo.Padding = new Padding(12, 0, 0, 0);
        lblSectionDongHo.Size = new Size(908, 32);
        lblSectionDongHo.TabIndex = 0;
        lblSectionDongHo.Text = "1. DANH SÁCH ĐỒNG HỒ NƯỚC ĐÃ LẮP ĐẶT CHO KHÁCH HÀNG";
        lblSectionDongHo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvDongHo
        // 
        dgvDongHo.ColumnHeadersHeight = 29;
        dgvDongHo.Dock = DockStyle.Fill;
        dgvDongHo.Location = new Point(0, 32);
        dgvDongHo.Name = "dgvDongHo";
        dgvDongHo.RowHeadersWidth = 51;
        dgvDongHo.Size = new Size(908, 114);
        dgvDongHo.TabIndex = 1;
        // 
        // pnlHoaDonSection
        // 
        pnlHoaDonSection.BackColor = Color.White;
        pnlHoaDonSection.Controls.Add(dgvHoaDon);
        pnlHoaDonSection.Controls.Add(lblSectionHoaDon);
        pnlHoaDonSection.Dock = DockStyle.Fill;
        pnlHoaDonSection.Location = new Point(16, 164);
        pnlHoaDonSection.Name = "pnlHoaDonSection";
        pnlHoaDonSection.Padding = new Padding(0, 8, 0, 0);
        pnlHoaDonSection.Size = new Size(908, 272);
        pnlHoaDonSection.TabIndex = 1;
        // 
        // lblSectionHoaDon
        // 
        lblSectionHoaDon.BackColor = Color.FromArgb(241, 245, 249);
        lblSectionHoaDon.Dock = DockStyle.Top;
        lblSectionHoaDon.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblSectionHoaDon.ForeColor = Color.FromArgb(30, 58, 138);
        lblSectionHoaDon.Location = new Point(0, 8);
        lblSectionHoaDon.Name = "lblSectionHoaDon";
        lblSectionHoaDon.Padding = new Padding(4, 4, 0, 4);
        lblSectionHoaDon.Size = new Size(908, 30);
        lblSectionHoaDon.TabIndex = 0;
        lblSectionHoaDon.Text = "2. LỊCH SỬ TIÊU THỤ NƯỚC & HÓA ĐƠN QUA CÁC KỲ (Nhấp đúp dòng để xem chi tiết bậc thang)";
        lblSectionHoaDon.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvHoaDon
        // 
        dgvHoaDon.ColumnHeadersHeight = 29;
        dgvHoaDon.Dock = DockStyle.Fill;
        dgvHoaDon.Location = new Point(0, 38);
        dgvHoaDon.Name = "dgvHoaDon";
        dgvHoaDon.RowHeadersWidth = 51;
        dgvHoaDon.Size = new Size(908, 234);
        dgvHoaDon.TabIndex = 1;
        dgvHoaDon.CellDoubleClick += dgvHoaDon_CellDoubleClick;
        dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
        // 
        // frmLichSuKhachHangDialog
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(940, 634);
        Controls.Add(pnlBody);
        Controls.Add(pnlSummaryBar);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);
        KeyPreview = true;
        MinimumSize = new Size(860, 560);
        Name = "frmLichSuKhachHangDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tra cứu Hồ sơ, Đồng hồ & Lịch sử Tiêu thụ Khách hàng";
        Load += frmLichSuKhachHangDialog_Load;
        KeyDown += frmLichSuKhachHangDialog_KeyDown;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlSummaryBar.ResumeLayout(false);
        pnlSummaryBar.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlDongHoSection.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDongHo).EndInit();
        pnlHoaDonSection.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblDialogSub;
    private Panel pnlSummaryBar;
    private Label lblThongTinHopDong;
    private Label lblTongKetCongNo;
    private Panel pnlBody;
    private Panel pnlDongHoSection;
    private Label lblSectionDongHo;
    private DataGridView dgvDongHo;
    private Panel pnlHoaDonSection;
    private Label lblSectionHoaDon;
    private DataGridView dgvHoaDon;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnDong;
    private Button btnXuatExcel;
    private Button btnXemChiTietHD;
}
