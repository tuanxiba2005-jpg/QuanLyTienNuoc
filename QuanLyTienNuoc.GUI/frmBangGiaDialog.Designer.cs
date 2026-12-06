namespace QuanLyTienNuoc.GUI;

partial class frmBangGiaDialog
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
        pnlFieldTen = new Panel();
        lblTen = new Label();
        txtTenBangGia = new TextBox();
        pnlFieldNgayHL = new Panel();
        lblNgayHL = new Label();
        dtpNgayHieuLuc = new DateTimePicker();
        pnlFieldVAT = new Panel();
        lblVAT = new Label();
        nudTyLeVAT = new NumericUpDown();
        pnlFieldBVMT = new Panel();
        lblBVMT = new Label();
        nudTyLeBVMT = new NumericUpDown();
        pnlFieldGhiChu = new Panel();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        pnlFieldApDung = new Panel();
        chkApDungNgay = new CheckBox();
        pnlGridBacWrap = new Panel();
        lblBacCaption = new Label();
        dgvBacMoi = new DataGridView();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldTen.SuspendLayout();
        pnlFieldNgayHL.SuspendLayout();
        pnlFieldVAT.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudTyLeVAT).BeginInit();
        pnlFieldBVMT.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudTyLeBVMT).BeginInit();
        pnlFieldGhiChu.SuspendLayout();
        pnlFieldApDung.SuspendLayout();
        pnlGridBacWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBacMoi).BeginInit();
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
        lblDialogTitle.Text = "BAN HÀNH ĐỢT BẢNG GIÁ NƯỚC MỚI";

        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Text = "Thiết lập thông tin biểu giá, thuế phí và chỉnh sửa đơn giá 7 bậc thang áp dụng";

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
        btnLuu.MinimumSize = new Size(185, 38);
        btnLuu.Padding = new Padding(16, 0, 16, 0);
        btnLuu.Text = "💾 Lưu tạo Bảng giá mới";
        btnLuu.Click += btnLuu_Click;

        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLuu);

        // pnlBody
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tlpForm);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Padding = new Padding(20, 14, 20, 14);

        // tlpForm - Xếp dọc 1 cột duy nhất
        tlpForm.AutoSize = true;
        tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpForm.ColumnCount = 1;
        tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpForm.Dock = DockStyle.Top;
        tlpForm.RowCount = 7;
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // 1. Tên biểu giá
        pnlFieldTen.AutoSize = true;
        pnlFieldTen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldTen.Dock = DockStyle.Fill;
        pnlFieldTen.Margin = new Padding(0, 0, 0, 9);

        lblTen.AutoSize = true;
        lblTen.Dock = DockStyle.Top;
        lblTen.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTen.ForeColor = Color.FromArgb(30, 41, 59);
        lblTen.Padding = new Padding(0, 0, 0, 3);
        lblTen.Text = "Tên đợt biểu giá nước (*)";

        txtTenBangGia.Dock = DockStyle.Top;
        txtTenBangGia.Font = new Font("Segoe UI", 10F);
        txtTenBangGia.PlaceholderText = "VD: Biểu giá nước sạch sinh hoạt & sản xuất áp dụng năm 2027";

        pnlFieldTen.Controls.Add(txtTenBangGia);
        pnlFieldTen.Controls.Add(lblTen);

        // 2. Ngày hiệu lực
        pnlFieldNgayHL.AutoSize = true;
        pnlFieldNgayHL.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayHL.Dock = DockStyle.Fill;
        pnlFieldNgayHL.Margin = new Padding(0, 0, 0, 9);

        lblNgayHL.AutoSize = true;
        lblNgayHL.Dock = DockStyle.Top;
        lblNgayHL.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayHL.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayHL.Padding = new Padding(0, 0, 0, 3);
        lblNgayHL.Text = "Ngày bắt đầu hiệu lực (*)";

        dtpNgayHieuLuc.CustomFormat = "dd/MM/yyyy";
        dtpNgayHieuLuc.Dock = DockStyle.Top;
        dtpNgayHieuLuc.Font = new Font("Segoe UI", 10F);
        dtpNgayHieuLuc.Format = DateTimePickerFormat.Custom;

        pnlFieldNgayHL.Controls.Add(dtpNgayHieuLuc);
        pnlFieldNgayHL.Controls.Add(lblNgayHL);

        // 3. Thuế VAT (%) - xếp dọc riêng 1 dòng
        pnlFieldVAT.AutoSize = true;
        pnlFieldVAT.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldVAT.Dock = DockStyle.Fill;
        pnlFieldVAT.Margin = new Padding(0, 0, 0, 9);

        lblVAT.AutoSize = true;
        lblVAT.Dock = DockStyle.Top;
        lblVAT.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblVAT.ForeColor = Color.FromArgb(30, 41, 59);
        lblVAT.Padding = new Padding(0, 0, 0, 3);
        lblVAT.Text = "Thuế giá trị gia tăng - VAT (%) (*)";

        nudTyLeVAT.DecimalPlaces = 2;
        nudTyLeVAT.Dock = DockStyle.Top;
        nudTyLeVAT.Font = new Font("Segoe UI", 10F);
        nudTyLeVAT.Maximum = 100;
        nudTyLeVAT.Minimum = 0;
        nudTyLeVAT.Value = 5;

        pnlFieldVAT.Controls.Add(nudTyLeVAT);
        pnlFieldVAT.Controls.Add(lblVAT);

        // 4. Phí BVMT (%) - xếp dọc riêng 1 dòng
        pnlFieldBVMT.AutoSize = true;
        pnlFieldBVMT.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldBVMT.Dock = DockStyle.Fill;
        pnlFieldBVMT.Margin = new Padding(0, 0, 0, 9);

        lblBVMT.AutoSize = true;
        lblBVMT.Dock = DockStyle.Top;
        lblBVMT.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblBVMT.ForeColor = Color.FromArgb(30, 41, 59);
        lblBVMT.Padding = new Padding(0, 0, 0, 3);
        lblBVMT.Text = "Phí bảo vệ môi trường nước thải - BVMT (%) (*)";

        nudTyLeBVMT.DecimalPlaces = 2;
        nudTyLeBVMT.Dock = DockStyle.Top;
        nudTyLeBVMT.Font = new Font("Segoe UI", 10F);
        nudTyLeBVMT.Maximum = 100;
        nudTyLeBVMT.Minimum = 0;
        nudTyLeBVMT.Value = 10;

        pnlFieldBVMT.Controls.Add(nudTyLeBVMT);
        pnlFieldBVMT.Controls.Add(lblBVMT);

        // 5. Ghi chú
        pnlFieldGhiChu.AutoSize = true;
        pnlFieldGhiChu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldGhiChu.Dock = DockStyle.Fill;
        pnlFieldGhiChu.Margin = new Padding(0, 0, 0, 9);

        lblGhiChu.AutoSize = true;
        lblGhiChu.Dock = DockStyle.Top;
        lblGhiChu.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblGhiChu.ForeColor = Color.FromArgb(30, 41, 59);
        lblGhiChu.Padding = new Padding(0, 0, 0, 3);
        lblGhiChu.Text = "Số quyết định / Ghi chú ban hành";

        txtGhiChu.Dock = DockStyle.Top;
        txtGhiChu.Font = new Font("Segoe UI", 10F);
        txtGhiChu.PlaceholderText = "VD: Theo Quyết định số .../QĐ-UBND của UBND Tỉnh/Thành phố";

        pnlFieldGhiChu.Controls.Add(txtGhiChu);
        pnlFieldGhiChu.Controls.Add(lblGhiChu);

        // 6. Checkbox kích hoạt ngay
        pnlFieldApDung.AutoSize = true;
        pnlFieldApDung.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldApDung.Dock = DockStyle.Fill;
        pnlFieldApDung.Margin = new Padding(0, 0, 0, 10);

        chkApDungNgay.AutoSize = true;
        chkApDungNgay.Checked = true;
        chkApDungNgay.Dock = DockStyle.Top;
        chkApDungNgay.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        chkApDungNgay.ForeColor = Color.FromArgb(21, 128, 61);
        chkApDungNgay.Padding = new Padding(2, 2, 0, 2);
        chkApDungNgay.Text = "Kích hoạt áp dụng ngay sau khi tạo (Tự động chuyển đợt cũ sang Lịch sử)";

        pnlFieldApDung.Controls.Add(chkApDungNgay);

        // 7. Bảng 7 bậc giá kế thừa cho phép sửa trực tiếp
        pnlGridBacWrap.BackColor = Color.White;
        pnlGridBacWrap.Controls.Add(dgvBacMoi);
        pnlGridBacWrap.Controls.Add(lblBacCaption);
        pnlGridBacWrap.Dock = DockStyle.Fill;
        pnlGridBacWrap.Height = 295;
        pnlGridBacWrap.Margin = new Padding(0, 2, 0, 4);
        pnlGridBacWrap.Padding = new Padding(8, 8, 8, 8);

        lblBacCaption.AutoSize = true;
        lblBacCaption.Dock = DockStyle.Top;
        lblBacCaption.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblBacCaption.ForeColor = Color.FromArgb(30, 58, 138);
        lblBacCaption.Padding = new Padding(0, 0, 0, 6);
        lblBacCaption.Text = "📋 Đơn giá 7 bậc thang áp dụng (Nhấp vào cột Đơn giá để chỉnh sửa số tiền mới):";

        dgvBacMoi.Dock = DockStyle.Fill;

        tlpForm.Controls.Add(pnlFieldTen, 0, 0);
        tlpForm.Controls.Add(pnlFieldNgayHL, 0, 1);
        tlpForm.Controls.Add(pnlFieldVAT, 0, 2);
        tlpForm.Controls.Add(pnlFieldBVMT, 0, 3);
        tlpForm.Controls.Add(pnlFieldGhiChu, 0, 4);
        tlpForm.Controls.Add(pnlFieldApDung, 0, 5);
        tlpForm.Controls.Add(pnlGridBacWrap, 0, 6);

        // frmBangGiaDialog
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(690, 740);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmBangGiaDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ban hành Đợt Bảng giá nước mới";
        Load += frmBangGiaDialog_Load;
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
        pnlFieldTen.ResumeLayout(false);
        pnlFieldTen.PerformLayout();
        pnlFieldNgayHL.ResumeLayout(false);
        pnlFieldNgayHL.PerformLayout();
        pnlFieldVAT.ResumeLayout(false);
        pnlFieldVAT.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudTyLeVAT).EndInit();
        pnlFieldBVMT.ResumeLayout(false);
        pnlFieldBVMT.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudTyLeBVMT).EndInit();
        pnlFieldGhiChu.ResumeLayout(false);
        pnlFieldGhiChu.PerformLayout();
        pnlFieldApDung.ResumeLayout(false);
        pnlFieldApDung.PerformLayout();
        pnlGridBacWrap.ResumeLayout(false);
        pnlGridBacWrap.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBacMoi).EndInit();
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
    private Panel pnlFieldTen;
    private Label lblTen;
    private TextBox txtTenBangGia;
    private Panel pnlFieldNgayHL;
    private Label lblNgayHL;
    private DateTimePicker dtpNgayHieuLuc;
    private Panel pnlFieldVAT;
    private Label lblVAT;
    private NumericUpDown nudTyLeVAT;
    private Panel pnlFieldBVMT;
    private Label lblBVMT;
    private NumericUpDown nudTyLeBVMT;
    private Panel pnlFieldGhiChu;
    private Label lblGhiChu;
    private TextBox txtGhiChu;
    private Panel pnlFieldApDung;
    private CheckBox chkApDungNgay;
    private Panel pnlGridBacWrap;
    private Label lblBacCaption;
    private DataGridView dgvBacMoi;
}
