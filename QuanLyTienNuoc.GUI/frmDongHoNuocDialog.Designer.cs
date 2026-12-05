namespace QuanLyTienNuoc.GUI;

partial class frmDongHoNuocDialog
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
        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnHuy = new Button();
        btnLuu = new Button();
        pnlBody = new Panel();
        tlpForm = new TableLayoutPanel();
        pnlFieldKH = new Panel();
        lblKhachHang = new Label();
        cboKhachHang = new ComboBox();
        pnlFieldSeri = new Panel();
        lblSoSeri = new Label();
        txtSoSeri = new TextBox();
        pnlFieldSoChuSo = new Panel();
        lblSoChuSo = new Label();
        cboSoChuSo = new ComboBox();
        pnlFieldChiSoDau = new Panel();
        lblChiSoDau = new Label();
        nudChiSoKhoiTao = new NumericUpDown();
        pnlFieldNgayLap = new Panel();
        lblNgayLap = new Label();
        dtpNgayLapDat = new DateTimePicker();
        lblGhiChuTrangThai = new Label();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldKH.SuspendLayout();
        pnlFieldSeri.SuspendLayout();
        pnlFieldSoChuSo.SuspendLayout();
        pnlFieldChiSoDau.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoKhoiTao).BeginInit();
        pnlFieldNgayLap.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(lblDialogSub);
        pnlHeader.Controls.Add(lblDialogTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Padding = new Padding(20, 12, 20, 12);

        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.White;
        lblDialogTitle.Text = "GẮN ĐỒNG HỒ NƯỚC MỚI";

        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Text = "Khai báo số Seri, số chữ số bộ đếm và chỉ số khởi tạo cho khách hàng";

        // pnlFooter
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Dock = DockStyle.Bottom;

        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Padding = new Padding(20, 10, 20, 12);
        flpFooterButtons.WrapContents = false;

        btnHuy.AutoSize = true;
        btnHuy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnHuy.Margin = new Padding(0);
        btnHuy.MinimumSize = new Size(96, 38);
        btnHuy.Padding = new Padding(14, 0, 14, 0);
        btnHuy.Text = "Đóng";
        btnHuy.Click += btnHuy_Click;

        btnLuu.AutoSize = true;
        btnLuu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLuu.Margin = new Padding(0, 0, 10, 0);
        btnLuu.MinimumSize = new Size(155, 38);
        btnLuu.Padding = new Padding(16, 0, 16, 0);
        btnLuu.Text = "💾 Lưu đồng hồ";
        btnLuu.Click += btnLuu_Click;

        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLuu);

        // pnlBody
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tlpForm);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Padding = new Padding(20, 14, 20, 14);

        // tlpForm - Xếp dọc 1 cột
        tlpForm.AutoSize = true;
        tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpForm.ColumnCount = 1;
        tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpForm.Dock = DockStyle.Top;
        tlpForm.RowCount = 6;
        for (int i = 0; i < 6; i++)
        {
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        // 1. Khách hàng lắp đặt
        pnlFieldKH.AutoSize = true;
        pnlFieldKH.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldKH.Dock = DockStyle.Fill;
        pnlFieldKH.Margin = new Padding(0, 0, 0, 10);

        lblKhachHang.AutoSize = true;
        lblKhachHang.Dock = DockStyle.Top;
        lblKhachHang.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKhachHang.ForeColor = Color.FromArgb(30, 41, 59);
        lblKhachHang.Padding = new Padding(0, 0, 0, 4);
        lblKhachHang.Text = "Khách hàng lắp đặt (*)";

        cboKhachHang.Dock = DockStyle.Top;
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.Font = new Font("Segoe UI", 10F);

        pnlFieldKH.Controls.Add(cboKhachHang);
        pnlFieldKH.Controls.Add(lblKhachHang);

        // 2. Số Seri đồng hồ
        pnlFieldSeri.AutoSize = true;
        pnlFieldSeri.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSeri.Dock = DockStyle.Fill;
        pnlFieldSeri.Margin = new Padding(0, 0, 0, 10);

        lblSoSeri.AutoSize = true;
        lblSoSeri.Dock = DockStyle.Top;
        lblSoSeri.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSoSeri.ForeColor = Color.FromArgb(30, 41, 59);
        lblSoSeri.Padding = new Padding(0, 0, 0, 4);
        lblSoSeri.Text = "Số Seri đồng hồ (*)";

        txtSoSeri.CharacterCasing = CharacterCasing.Upper;
        txtSoSeri.Dock = DockStyle.Top;
        txtSoSeri.Font = new Font("Segoe UI", 10F);
        txtSoSeri.PlaceholderText = "VD: DH2026-0015";

        pnlFieldSeri.Controls.Add(txtSoSeri);
        pnlFieldSeri.Controls.Add(lblSoSeri);

        // 3. Số chữ số bộ đếm
        pnlFieldSoChuSo.AutoSize = true;
        pnlFieldSoChuSo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSoChuSo.Dock = DockStyle.Fill;
        pnlFieldSoChuSo.Margin = new Padding(0, 0, 0, 10);

        lblSoChuSo.AutoSize = true;
        lblSoChuSo.Dock = DockStyle.Top;
        lblSoChuSo.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSoChuSo.ForeColor = Color.FromArgb(30, 41, 59);
        lblSoChuSo.Padding = new Padding(0, 0, 0, 4);
        lblSoChuSo.Text = "Số chữ số bộ đếm cơ khí (*) (4, 5 hoặc 6 số)";

        cboSoChuSo.Dock = DockStyle.Top;
        cboSoChuSo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSoChuSo.Font = new Font("Segoe UI", 10F);
        cboSoChuSo.Items.AddRange(["4", "5", "6"]);

        pnlFieldSoChuSo.Controls.Add(cboSoChuSo);
        pnlFieldSoChuSo.Controls.Add(lblSoChuSo);

        // 4. Chỉ số khởi tạo
        pnlFieldChiSoDau.AutoSize = true;
        pnlFieldChiSoDau.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldChiSoDau.Dock = DockStyle.Fill;
        pnlFieldChiSoDau.Margin = new Padding(0, 0, 0, 10);

        lblChiSoDau.AutoSize = true;
        lblChiSoDau.Dock = DockStyle.Top;
        lblChiSoDau.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblChiSoDau.ForeColor = Color.FromArgb(30, 41, 59);
        lblChiSoDau.Padding = new Padding(0, 0, 0, 4);
        lblChiSoDau.Text = "Chỉ số khởi tạo ban đầu (m³) (*)";

        nudChiSoKhoiTao.Dock = DockStyle.Top;
        nudChiSoKhoiTao.Font = new Font("Segoe UI", 10F);
        nudChiSoKhoiTao.Maximum = 999999;
        nudChiSoKhoiTao.Minimum = 0;

        pnlFieldChiSoDau.Controls.Add(nudChiSoKhoiTao);
        pnlFieldChiSoDau.Controls.Add(lblChiSoDau);

        // 5. Ngày lắp đặt
        pnlFieldNgayLap.AutoSize = true;
        pnlFieldNgayLap.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayLap.Dock = DockStyle.Fill;
        pnlFieldNgayLap.Margin = new Padding(0, 0, 0, 10);

        lblNgayLap.AutoSize = true;
        lblNgayLap.Dock = DockStyle.Top;
        lblNgayLap.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayLap.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayLap.Padding = new Padding(0, 0, 0, 4);
        lblNgayLap.Text = "Ngày lắp đặt đồng hồ (*)";

        dtpNgayLapDat.CustomFormat = "dd/MM/yyyy";
        dtpNgayLapDat.Dock = DockStyle.Top;
        dtpNgayLapDat.Font = new Font("Segoe UI", 10F);
        dtpNgayLapDat.Format = DateTimePickerFormat.Custom;

        pnlFieldNgayLap.Controls.Add(dtpNgayLapDat);
        pnlFieldNgayLap.Controls.Add(lblNgayLap);

        // 6. Trạng thái hiển thị
        lblGhiChuTrangThai.AutoSize = true;
        lblGhiChuTrangThai.Dock = DockStyle.Fill;
        lblGhiChuTrangThai.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblGhiChuTrangThai.ForeColor = Color.FromArgb(21, 128, 61);
        lblGhiChuTrangThai.Margin = new Padding(0, 2, 0, 4);
        lblGhiChuTrangThai.Text = "● Trạng thái gắn mới: Đang dùng (Mỗi khách hàng tối đa 1 đồng hồ Đang dùng)";

        tlpForm.Controls.Add(pnlFieldKH, 0, 0);
        tlpForm.Controls.Add(pnlFieldSeri, 0, 1);
        tlpForm.Controls.Add(pnlFieldSoChuSo, 0, 2);
        tlpForm.Controls.Add(pnlFieldChiSoDau, 0, 3);
        tlpForm.Controls.Add(pnlFieldNgayLap, 0, 4);
        tlpForm.Controls.Add(lblGhiChuTrangThai, 0, 5);

        // frmDongHoNuocDialog
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(520, 520);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmDongHoNuocDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Đồng hồ nước";
        Load += frmDongHoNuocDialog_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlBody.PerformLayout();
        tlpForm.ResumeLayout(false);
        tlpForm.PerformLayout();
        pnlFieldKH.ResumeLayout(false);
        pnlFieldKH.PerformLayout();
        pnlFieldSeri.ResumeLayout(false);
        pnlFieldSeri.PerformLayout();
        pnlFieldSoChuSo.ResumeLayout(false);
        pnlFieldSoChuSo.PerformLayout();
        pnlFieldChiSoDau.ResumeLayout(false);
        pnlFieldChiSoDau.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoKhoiTao).EndInit();
        pnlFieldNgayLap.ResumeLayout(false);
        pnlFieldNgayLap.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblDialogSub;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnHuy;
    private Button btnLuu;
    private Panel pnlBody;
    private TableLayoutPanel tlpForm;
    private Panel pnlFieldKH;
    private Label lblKhachHang;
    private ComboBox cboKhachHang;
    private Panel pnlFieldSeri;
    private Label lblSoSeri;
    private TextBox txtSoSeri;
    private Panel pnlFieldSoChuSo;
    private Label lblSoChuSo;
    private ComboBox cboSoChuSo;
    private Panel pnlFieldChiSoDau;
    private Label lblChiSoDau;
    private NumericUpDown nudChiSoKhoiTao;
    private Panel pnlFieldNgayLap;
    private Label lblNgayLap;
    private DateTimePicker dtpNgayLapDat;
    private Label lblGhiChuTrangThai;
}
