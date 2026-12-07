namespace QuanLyTienNuoc.GUI;

partial class frmGhiChiSo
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
        pnlTop = new Panel();
        tlpToolbar = new TableLayoutPanel();
        flpFilterRow = new FlowLayoutPanel();
        lblKy = new Label();
        cboKyDangMo = new ComboBox();
        lblTuyen = new Label();
        cboTuyenPhanCong = new ComboBox();
        btnTaiDanhSach = new Button();
        lblTimNhanh = new Label();
        txtTimNhanh = new TextBox();
        tlpActionRow = new TableLayoutPanel();
        chkTuDongLuuEnter = new CheckBox();
        flpActionsRight = new FlowLayoutPanel();
        btnInSoGhi = new Button();
        btnLuuToanTuyen = new Button();
        pnlCenter = new Panel();
        dgvGhiSo = new DataGridView();
        pnlFooter = new Panel();
        lblHuongDan = new Label();
        lblThongKe = new Label();
        pnlTop.SuspendLayout();
        tlpToolbar.SuspendLayout();
        flpFilterRow.SuspendLayout();
        tlpActionRow.SuspendLayout();
        flpActionsRight.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGhiSo).BeginInit();
        pnlFooter.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.AutoSize = true;
        pnlTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTop.BackColor = Color.White;
        pnlTop.Controls.Add(tlpToolbar);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(14, 10, 14, 10);
        pnlTop.Size = new Size(1245, 96);
        pnlTop.TabIndex = 0;
        // 
        // tlpToolbar
        // 
        tlpToolbar.AutoSize = true;
        tlpToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpToolbar.ColumnCount = 1;
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpToolbar.Controls.Add(flpFilterRow, 0, 0);
        tlpToolbar.Controls.Add(tlpActionRow, 0, 1);
        tlpToolbar.Dock = DockStyle.Top;
        tlpToolbar.Location = new Point(14, 10);
        tlpToolbar.Name = "tlpToolbar";
        tlpToolbar.RowCount = 2;
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpToolbar.Size = new Size(1217, 76);
        tlpToolbar.TabIndex = 0;
        // 
        // flpFilterRow
        // 
        flpFilterRow.AutoSize = true;
        flpFilterRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFilterRow.Controls.Add(lblKy);
        flpFilterRow.Controls.Add(cboKyDangMo);
        flpFilterRow.Controls.Add(lblTuyen);
        flpFilterRow.Controls.Add(cboTuyenPhanCong);
        flpFilterRow.Controls.Add(btnTaiDanhSach);
        flpFilterRow.Controls.Add(lblTimNhanh);
        flpFilterRow.Controls.Add(txtTimNhanh);
        flpFilterRow.Dock = DockStyle.Fill;
        flpFilterRow.Location = new Point(0, 0);
        flpFilterRow.Margin = new Padding(0, 0, 0, 8);
        flpFilterRow.Name = "flpFilterRow";
        flpFilterRow.Size = new Size(1217, 34);
        flpFilterRow.TabIndex = 0;
        // 
        // lblKy
        // 
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKy.ForeColor = Color.FromArgb(51, 65, 85);
        lblKy.Location = new Point(0, 7);
        lblKy.Margin = new Padding(0, 7, 6, 0);
        lblKy.Name = "lblKy";
        lblKy.Size = new Size(80, 17);
        lblKy.TabIndex = 0;
        lblKy.Text = "Kỳ đang mở:";
        // 
        // cboKyDangMo
        // 
        cboKyDangMo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKyDangMo.Font = new Font("Segoe UI", 9.5F);
        cboKyDangMo.Location = new Point(86, 4);
        cboKyDangMo.Margin = new Padding(0, 4, 14, 0);
        cboKyDangMo.Name = "cboKyDangMo";
        cboKyDangMo.Size = new Size(125, 25);
        cboKyDangMo.TabIndex = 1;
        cboKyDangMo.SelectedIndexChanged += BoLoc_Changed;
        // 
        // lblTuyen
        // 
        lblTuyen.AutoSize = true;
        lblTuyen.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTuyen.ForeColor = Color.FromArgb(51, 65, 85);
        lblTuyen.Location = new Point(225, 7);
        lblTuyen.Margin = new Padding(0, 7, 6, 0);
        lblTuyen.Name = "lblTuyen";
        lblTuyen.Size = new Size(116, 17);
        lblTuyen.TabIndex = 2;
        lblTuyen.Text = "Khu vực phân công:";
        // 
        // cboTuyenPhanCong
        // 
        cboTuyenPhanCong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTuyenPhanCong.Font = new Font("Segoe UI", 9.5F);
        cboTuyenPhanCong.Location = new Point(347, 4);
        cboTuyenPhanCong.Margin = new Padding(0, 4, 12, 0);
        cboTuyenPhanCong.Name = "cboTuyenPhanCong";
        cboTuyenPhanCong.Size = new Size(205, 25);
        cboTuyenPhanCong.TabIndex = 3;
        cboTuyenPhanCong.SelectedIndexChanged += BoLoc_Changed;
        // 
        // btnTaiDanhSach
        // 
        btnTaiDanhSach.AutoSize = true;
        btnTaiDanhSach.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTaiDanhSach.Location = new Point(564, 0);
        btnTaiDanhSach.Margin = new Padding(0, 0, 18, 0);
        btnTaiDanhSach.MinimumSize = new Size(88, 34);
        btnTaiDanhSach.Name = "btnTaiDanhSach";
        btnTaiDanhSach.Padding = new Padding(10, 0, 10, 0);
        btnTaiDanhSach.Size = new Size(88, 34);
        btnTaiDanhSach.TabIndex = 4;
        btnTaiDanhSach.Text = "Nạp (F5)";
        btnTaiDanhSach.Click += btnTaiDanhSach_Click;
        // 
        // lblTimNhanh
        // 
        lblTimNhanh.AutoSize = true;
        lblTimNhanh.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTimNhanh.ForeColor = Color.FromArgb(30, 58, 138);
        lblTimNhanh.Location = new Point(670, 7);
        lblTimNhanh.Margin = new Padding(0, 7, 6, 0);
        lblTimNhanh.Name = "lblTimNhanh";
        lblTimNhanh.Size = new Size(108, 17);
        lblTimNhanh.TabIndex = 5;
        lblTimNhanh.Text = "🔍 Tìm nhảy KH:";
        // 
        // txtTimNhanh
        // 
        txtTimNhanh.Font = new Font("Segoe UI", 9.5F);
        txtTimNhanh.Location = new Point(784, 4);
        txtTimNhanh.Margin = new Padding(0, 4, 0, 0);
        txtTimNhanh.Name = "txtTimNhanh";
        txtTimNhanh.PlaceholderText = "Gõ tên không dấu, Mã KH, Seri -> Enter...";
        txtTimNhanh.Size = new Size(265, 24);
        txtTimNhanh.TabIndex = 6;
        txtTimNhanh.KeyDown += txtTimNhanh_KeyDown;
        // 
        // tlpActionRow
        // 
        tlpActionRow.AutoSize = true;
        tlpActionRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpActionRow.ColumnCount = 2;
        tlpActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpActionRow.Controls.Add(chkTuDongLuuEnter, 0, 0);
        tlpActionRow.Controls.Add(flpActionsRight, 1, 0);
        tlpActionRow.Dock = DockStyle.Fill;
        tlpActionRow.Location = new Point(0, 42);
        tlpActionRow.Margin = new Padding(0);
        tlpActionRow.MinimumSize = new Size(0, 36);
        tlpActionRow.Name = "tlpActionRow";
        tlpActionRow.RowCount = 1;
        tlpActionRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpActionRow.Size = new Size(1217, 36);
        tlpActionRow.TabIndex = 1;
        // 
        // chkTuDongLuuEnter
        // 
        chkTuDongLuuEnter.AutoSize = true;
        chkTuDongLuuEnter.Checked = true;
        chkTuDongLuuEnter.CheckState = CheckState.Checked;
        chkTuDongLuuEnter.Dock = DockStyle.Fill;
        chkTuDongLuuEnter.Font = new Font("Segoe UI", 9F);
        chkTuDongLuuEnter.ForeColor = Color.FromArgb(21, 128, 61);
        chkTuDongLuuEnter.Location = new Point(0, 0);
        chkTuDongLuuEnter.Margin = new Padding(0, 0, 8, 0);
        chkTuDongLuuEnter.Name = "chkTuDongLuuEnter";
        chkTuDongLuuEnter.Size = new Size(865, 36);
        chkTuDongLuuEnter.TabIndex = 0;
        chkTuDongLuuEnter.Text = "Tự động lưu từng dòng ngay khi nhấn Enter (Ctrl+F để tìm nhảy nhanh tới khách hàng cần ghi)";
        // 
        // flpActionsRight
        // 
        flpActionsRight.AutoSize = true;
        flpActionsRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionsRight.Controls.Add(btnInSoGhi);
        flpActionsRight.Controls.Add(btnLuuToanTuyen);
        flpActionsRight.Dock = DockStyle.Top;
        flpActionsRight.FlowDirection = FlowDirection.LeftToRight;
        flpActionsRight.Location = new Point(873, 0);
        flpActionsRight.Margin = new Padding(0);
        flpActionsRight.Name = "flpActionsRight";
        flpActionsRight.Size = new Size(344, 36);
        flpActionsRight.TabIndex = 1;
        flpActionsRight.WrapContents = false;
        // 
        // btnInSoGhi
        // 
        btnInSoGhi.AutoSize = true;
        btnInSoGhi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnInSoGhi.Location = new Point(0, 0);
        btnInSoGhi.Margin = new Padding(0, 0, 8, 0);
        btnInSoGhi.MinimumSize = new Size(160, 36);
        btnInSoGhi.Name = "btnInSoGhi";
        btnInSoGhi.Padding = new Padding(12, 0, 12, 0);
        btnInSoGhi.Size = new Size(160, 36);
        btnInSoGhi.TabIndex = 0;
        btnInSoGhi.Text = "🖨️ In sổ ghi (Ctrl+P)";
        btnInSoGhi.Click += btnInSoGhi_Click;
        // 
        // btnLuuToanTuyen
        // 
        btnLuuToanTuyen.AutoSize = true;
        btnLuuToanTuyen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLuuToanTuyen.Location = new Point(168, 0);
        btnLuuToanTuyen.Margin = new Padding(0);
        btnLuuToanTuyen.MinimumSize = new Size(176, 36);
        btnLuuToanTuyen.Name = "btnLuuToanTuyen";
        btnLuuToanTuyen.Padding = new Padding(12, 0, 12, 0);
        btnLuuToanTuyen.Size = new Size(176, 36);
        btnLuuToanTuyen.TabIndex = 1;
        btnLuuToanTuyen.Text = "💾 Lưu khu vực (Ctrl+S)";
        btnLuuToanTuyen.Click += btnLuuToanTuyen_Click;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(lblThongKe);
        pnlFooter.Controls.Add(lblHuongDan);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 608);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(14, 0, 14, 0);
        pnlFooter.Size = new Size(1245, 42);
        pnlFooter.TabIndex = 1;
        // 
        // lblHuongDan
        // 
        lblHuongDan.AutoSize = true;
        lblHuongDan.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblHuongDan.ForeColor = Color.FromArgb(30, 58, 138);
        lblHuongDan.Location = new Point(14, 12);
        lblHuongDan.Name = "lblHuongDan";
        lblHuongDan.Size = new Size(582, 15);
        lblHuongDan.TabIndex = 0;
        lblHuongDan.Text = "💡 Mẹo nhập nhanh: Gõ Chỉ số mới -> nhấn phím [Enter] để tự tính Sản lượng và nhảy thẳng xuống dòng kế tiếp.";
        // 
        // lblThongKe
        // 
        lblThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblThongKe.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblThongKe.ForeColor = Color.FromArgb(15, 23, 42);
        lblThongKe.Location = new Point(800, 11);
        lblThongKe.Name = "lblThongKe";
        lblThongKe.Size = new Size(430, 22);
        lblThongKe.TabIndex = 1;
        lblThongKe.Text = "Tổng: 0 KH | Đã ghi: 0 | Đã duyệt: 0";
        lblThongKe.TextAlign = ContentAlignment.MiddleRight;
        // 
        // pnlCenter
        // 
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvGhiSo);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Location = new Point(0, 96);
        pnlCenter.Name = "pnlCenter";
        pnlCenter.Padding = new Padding(12);
        pnlCenter.Size = new Size(1245, 512);
        pnlCenter.TabIndex = 2;
        // 
        // dgvGhiSo
        // 
        dgvGhiSo.Dock = DockStyle.Fill;
        dgvGhiSo.Location = new Point(12, 12);
        dgvGhiSo.Name = "dgvGhiSo";
        dgvGhiSo.Size = new Size(1221, 488);
        dgvGhiSo.TabIndex = 0;
        dgvGhiSo.CellBeginEdit += dgvGhiSo_CellBeginEdit;
        dgvGhiSo.CellEndEdit += dgvGhiSo_CellEndEdit;
        dgvGhiSo.CellFormatting += dgvGhiSo_CellFormatting;
        dgvGhiSo.CurrentCellDirtyStateChanged += dgvGhiSo_CurrentCellDirtyStateChanged;
        dgvGhiSo.DataError += dgvGhiSo_DataError;
        // 
        // frmGhiChiSo
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1245, 650);
        Controls.Add(pnlCenter);
        Controls.Add(pnlFooter);
        Controls.Add(pnlTop);
        KeyPreview = true;
        Name = "frmGhiChiSo";
        Text = "Ghi chỉ số đồng hồ nước & In sổ ghi chỉ số";
        Load += frmGhiChiSo_Load;
        KeyDown += frmGhiChiSo_KeyDown;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tlpToolbar.ResumeLayout(false);
        tlpToolbar.PerformLayout();
        flpFilterRow.ResumeLayout(false);
        flpFilterRow.PerformLayout();
        tlpActionRow.ResumeLayout(false);
        tlpActionRow.PerformLayout();
        flpActionsRight.ResumeLayout(false);
        flpActionsRight.PerformLayout();
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvGhiSo).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlTop;
    private TableLayoutPanel tlpToolbar;
    private FlowLayoutPanel flpFilterRow;
    private Label lblKy;
    private ComboBox cboKyDangMo;
    private Label lblTuyen;
    private ComboBox cboTuyenPhanCong;
    private Button btnTaiDanhSach;
    private Label lblTimNhanh;
    private TextBox txtTimNhanh;
    private TableLayoutPanel tlpActionRow;
    private CheckBox chkTuDongLuuEnter;
    private FlowLayoutPanel flpActionsRight;
    private Button btnInSoGhi;
    private Button btnLuuToanTuyen;
    private Panel pnlCenter;
    private DataGridView dgvGhiSo;
    private Panel pnlFooter;
    private Label lblHuongDan;
    private Label lblThongKe;
}
