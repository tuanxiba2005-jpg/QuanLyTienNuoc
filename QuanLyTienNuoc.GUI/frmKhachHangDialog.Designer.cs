namespace QuanLyTienNuoc.GUI;

partial class frmKhachHangDialog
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
        pnlFieldMaKH = new Panel();
        lblMaKH = new Label();
        txtMaKH = new TextBox();
        pnlFieldHoTen = new Panel();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        pnlFieldDiaChi = new Panel();
        lblDiaChi = new Label();
        txtDiaChi = new TextBox();
        pnlFieldSDT = new Panel();
        lblSDT = new Label();
        txtSoDienThoai = new TextBox();
        pnlFieldCCCD = new Panel();
        lblCCCD = new Label();
        txtCCCD = new TextBox();
        pnlFieldNhom = new Panel();
        lblNhom = new Label();
        cboNhomDoiTuong = new ComboBox();
        pnlFieldSoHo = new Panel();
        lblSoHo = new Label();
        nudSoHoDungChung = new NumericUpDown();
        pnlFieldTuyen = new Panel();
        lblTuyen = new Label();
        cboMaTuyen = new ComboBox();
        pnlFieldNgayDK = new Panel();
        lblNgayDK = new Label();
        dtpNgayDangKy = new DateTimePicker();
        pnlFieldTrangThai = new Panel();
        lblTrangThaiCaption = new Label();
        chkTrangThai = new CheckBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldMaKH.SuspendLayout();
        pnlFieldHoTen.SuspendLayout();
        pnlFieldDiaChi.SuspendLayout();
        pnlFieldSDT.SuspendLayout();
        pnlFieldCCCD.SuspendLayout();
        pnlFieldNhom.SuspendLayout();
        pnlFieldSoHo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoHoDungChung).BeginInit();
        pnlFieldTuyen.SuspendLayout();
        pnlFieldNgayDK.SuspendLayout();
        pnlFieldTrangThai.SuspendLayout();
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
        lblDialogTitle.Text = "THÊM HỒ SƠ KHÁCH HÀNG MỚI";

        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Text = "Khai báo thông tin hộ dùng nước, nhóm đối tượng áp giá và khu vực cấp nước";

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
        btnLuu.Text = "💾 Lưu khách hàng";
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
        tlpForm.RowCount = 10;
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // 1. Mã KH
        pnlFieldMaKH.AutoSize = true;
        pnlFieldMaKH.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldMaKH.Dock = DockStyle.Fill;
        pnlFieldMaKH.Margin = new Padding(0, 0, 0, 9);

        lblMaKH.AutoSize = true;
        lblMaKH.Dock = DockStyle.Top;
        lblMaKH.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblMaKH.ForeColor = Color.FromArgb(30, 41, 59);
        lblMaKH.Padding = new Padding(0, 0, 0, 3);
        lblMaKH.Text = "Mã khách hàng (*)";

        txtMaKH.CharacterCasing = CharacterCasing.Upper;
        txtMaKH.Dock = DockStyle.Top;
        txtMaKH.Font = new Font("Segoe UI", 10F);
        txtMaKH.PlaceholderText = "VD: KH0011";

        pnlFieldMaKH.Controls.Add(txtMaKH);
        pnlFieldMaKH.Controls.Add(lblMaKH);

        // 2. Họ tên / Đơn vị
        pnlFieldHoTen.AutoSize = true;
        pnlFieldHoTen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldHoTen.Dock = DockStyle.Fill;
        pnlFieldHoTen.Margin = new Padding(0, 0, 0, 9);

        lblHoTen.AutoSize = true;
        lblHoTen.Dock = DockStyle.Top;
        lblHoTen.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblHoTen.ForeColor = Color.FromArgb(30, 41, 59);
        lblHoTen.Padding = new Padding(0, 0, 0, 3);
        lblHoTen.Text = "Họ tên chủ hộ / Tên đơn vị (*)";

        txtHoTen.Dock = DockStyle.Top;
        txtHoTen.Font = new Font("Segoe UI", 10F);
        txtHoTen.PlaceholderText = "Nhập đầy đủ tên khách hàng hoặc cơ quan, doanh nghiệp";

        pnlFieldHoTen.Controls.Add(txtHoTen);
        pnlFieldHoTen.Controls.Add(lblHoTen);

        // 3. Địa chỉ
        pnlFieldDiaChi.AutoSize = true;
        pnlFieldDiaChi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldDiaChi.Dock = DockStyle.Fill;
        pnlFieldDiaChi.Margin = new Padding(0, 0, 0, 9);

        lblDiaChi.AutoSize = true;
        lblDiaChi.Dock = DockStyle.Top;
        lblDiaChi.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblDiaChi.ForeColor = Color.FromArgb(30, 41, 59);
        lblDiaChi.Padding = new Padding(0, 0, 0, 3);
        lblDiaChi.Text = "Địa chỉ lắp đặt cấp nước (*)";

        txtDiaChi.Dock = DockStyle.Top;
        txtDiaChi.Font = new Font("Segoe UI", 10F);
        txtDiaChi.PlaceholderText = "Số nhà, đường, tổ/khu phố, phường/xã...";

        pnlFieldDiaChi.Controls.Add(txtDiaChi);
        pnlFieldDiaChi.Controls.Add(lblDiaChi);

        // 4. Số điện thoại
        pnlFieldSDT.AutoSize = true;
        pnlFieldSDT.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSDT.Dock = DockStyle.Fill;
        pnlFieldSDT.Margin = new Padding(0, 0, 0, 9);

        lblSDT.AutoSize = true;
        lblSDT.Dock = DockStyle.Top;
        lblSDT.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSDT.ForeColor = Color.FromArgb(30, 41, 59);
        lblSDT.Padding = new Padding(0, 0, 0, 3);
        lblSDT.Text = "Số điện thoại liên hệ";

        txtSoDienThoai.Dock = DockStyle.Top;
        txtSoDienThoai.Font = new Font("Segoe UI", 10F);
        txtSoDienThoai.PlaceholderText = "VD: 0909123456";

        pnlFieldSDT.Controls.Add(txtSoDienThoai);
        pnlFieldSDT.Controls.Add(lblSDT);

        // 5. CCCD / MST
        pnlFieldCCCD.AutoSize = true;
        pnlFieldCCCD.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldCCCD.Dock = DockStyle.Fill;
        pnlFieldCCCD.Margin = new Padding(0, 0, 0, 9);

        lblCCCD.AutoSize = true;
        lblCCCD.Dock = DockStyle.Top;
        lblCCCD.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblCCCD.ForeColor = Color.FromArgb(30, 41, 59);
        lblCCCD.Padding = new Padding(0, 0, 0, 3);
        lblCCCD.Text = "Số CCCD / Mã số thuế";

        txtCCCD.Dock = DockStyle.Top;
        txtCCCD.Font = new Font("Segoe UI", 10F);
        txtCCCD.PlaceholderText = "CCCD 12 số hoặc Mã số thuế đơn vị";

        pnlFieldCCCD.Controls.Add(txtCCCD);
        pnlFieldCCCD.Controls.Add(lblCCCD);

        // 6. Nhóm đối tượng
        pnlFieldNhom.AutoSize = true;
        pnlFieldNhom.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNhom.Dock = DockStyle.Fill;
        pnlFieldNhom.Margin = new Padding(0, 0, 0, 9);

        lblNhom.AutoSize = true;
        lblNhom.Dock = DockStyle.Top;
        lblNhom.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNhom.ForeColor = Color.FromArgb(30, 41, 59);
        lblNhom.Padding = new Padding(0, 0, 0, 3);
        lblNhom.Text = "Nhóm đối tượng sử dụng nước (*)";

        cboNhomDoiTuong.Dock = DockStyle.Top;
        cboNhomDoiTuong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNhomDoiTuong.Font = new Font("Segoe UI", 10F);
        cboNhomDoiTuong.SelectedIndexChanged += cboNhomDoiTuong_SelectedIndexChanged;

        pnlFieldNhom.Controls.Add(cboNhomDoiTuong);
        pnlFieldNhom.Controls.Add(lblNhom);

        // 7. Số hộ dùng chung
        pnlFieldSoHo.AutoSize = true;
        pnlFieldSoHo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSoHo.Dock = DockStyle.Fill;
        pnlFieldSoHo.Margin = new Padding(0, 0, 0, 9);

        lblSoHo.AutoSize = true;
        lblSoHo.Dock = DockStyle.Top;
        lblSoHo.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSoHo.ForeColor = Color.FromArgb(30, 41, 59);
        lblSoHo.Padding = new Padding(0, 0, 0, 3);
        lblSoHo.Text = "Số hộ dùng chung đồng hồ (chỉ bật cho nhóm Sinh hoạt)";

        nudSoHoDungChung.Dock = DockStyle.Top;
        nudSoHoDungChung.Font = new Font("Segoe UI", 10F);
        nudSoHoDungChung.Maximum = 100;
        nudSoHoDungChung.Minimum = 1;
        nudSoHoDungChung.Value = 1;

        pnlFieldSoHo.Controls.Add(nudSoHoDungChung);
        pnlFieldSoHo.Controls.Add(lblSoHo);

        // 8. Tuyến đọc
        pnlFieldTuyen.AutoSize = true;
        pnlFieldTuyen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldTuyen.Dock = DockStyle.Fill;
        pnlFieldTuyen.Margin = new Padding(0, 0, 0, 9);

        lblTuyen.AutoSize = true;
        lblTuyen.Dock = DockStyle.Top;
        lblTuyen.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTuyen.ForeColor = Color.FromArgb(30, 41, 59);
        lblTuyen.Padding = new Padding(0, 0, 0, 3);
        lblTuyen.Text = "Khu vực cấp nước quản lý (*)";

        cboMaTuyen.Dock = DockStyle.Top;
        cboMaTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMaTuyen.Font = new Font("Segoe UI", 10F);

        pnlFieldTuyen.Controls.Add(cboMaTuyen);
        pnlFieldTuyen.Controls.Add(lblTuyen);

        // 9. Ngày đăng ký
        pnlFieldNgayDK.AutoSize = true;
        pnlFieldNgayDK.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNgayDK.Dock = DockStyle.Fill;
        pnlFieldNgayDK.Margin = new Padding(0, 0, 0, 9);

        lblNgayDK.AutoSize = true;
        lblNgayDK.Dock = DockStyle.Top;
        lblNgayDK.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNgayDK.ForeColor = Color.FromArgb(30, 41, 59);
        lblNgayDK.Padding = new Padding(0, 0, 0, 3);
        lblNgayDK.Text = "Ngày đăng ký cấp nước";

        dtpNgayDangKy.CustomFormat = "dd/MM/yyyy";
        dtpNgayDangKy.Dock = DockStyle.Top;
        dtpNgayDangKy.Font = new Font("Segoe UI", 10F);
        dtpNgayDangKy.Format = DateTimePickerFormat.Custom;

        pnlFieldNgayDK.Controls.Add(dtpNgayDangKy);
        pnlFieldNgayDK.Controls.Add(lblNgayDK);

        // 10. Trạng thái
        pnlFieldTrangThai.AutoSize = true;
        pnlFieldTrangThai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldTrangThai.Dock = DockStyle.Fill;
        pnlFieldTrangThai.Margin = new Padding(0, 0, 0, 4);

        lblTrangThaiCaption.AutoSize = true;
        lblTrangThaiCaption.Dock = DockStyle.Top;
        lblTrangThaiCaption.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTrangThaiCaption.ForeColor = Color.FromArgb(30, 41, 59);
        lblTrangThaiCaption.Padding = new Padding(0, 0, 0, 2);
        lblTrangThaiCaption.Text = "Trạng thái cấp nước";

        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.Dock = DockStyle.Top;
        chkTrangThai.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        chkTrangThai.ForeColor = Color.FromArgb(21, 128, 61);
        chkTrangThai.Padding = new Padding(2, 2, 0, 2);
        chkTrangThai.Text = "Đang cấp nước (Hoạt động bình thường)";

        pnlFieldTrangThai.Controls.Add(chkTrangThai);
        pnlFieldTrangThai.Controls.Add(lblTrangThaiCaption);

        tlpForm.Controls.Add(pnlFieldMaKH, 0, 0);
        tlpForm.Controls.Add(pnlFieldHoTen, 0, 1);
        tlpForm.Controls.Add(pnlFieldDiaChi, 0, 2);
        tlpForm.Controls.Add(pnlFieldSDT, 0, 3);
        tlpForm.Controls.Add(pnlFieldCCCD, 0, 4);
        tlpForm.Controls.Add(pnlFieldNhom, 0, 5);
        tlpForm.Controls.Add(pnlFieldSoHo, 0, 6);
        tlpForm.Controls.Add(pnlFieldTuyen, 0, 7);
        tlpForm.Controls.Add(pnlFieldNgayDK, 0, 8);
        tlpForm.Controls.Add(pnlFieldTrangThai, 0, 9);

        // frmKhachHangDialog
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(540, 680);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmKhachHangDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Khách hàng dùng nước";
        Load += frmKhachHangDialog_Load;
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
        pnlFieldMaKH.ResumeLayout(false);
        pnlFieldMaKH.PerformLayout();
        pnlFieldHoTen.ResumeLayout(false);
        pnlFieldHoTen.PerformLayout();
        pnlFieldDiaChi.ResumeLayout(false);
        pnlFieldDiaChi.PerformLayout();
        pnlFieldSDT.ResumeLayout(false);
        pnlFieldSDT.PerformLayout();
        pnlFieldCCCD.ResumeLayout(false);
        pnlFieldCCCD.PerformLayout();
        pnlFieldNhom.ResumeLayout(false);
        pnlFieldNhom.PerformLayout();
        pnlFieldSoHo.ResumeLayout(false);
        pnlFieldSoHo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoHoDungChung).EndInit();
        pnlFieldTuyen.ResumeLayout(false);
        pnlFieldTuyen.PerformLayout();
        pnlFieldNgayDK.ResumeLayout(false);
        pnlFieldNgayDK.PerformLayout();
        pnlFieldTrangThai.ResumeLayout(false);
        pnlFieldTrangThai.PerformLayout();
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
    private Panel pnlFieldMaKH;
    private Label lblMaKH;
    private TextBox txtMaKH;
    private Panel pnlFieldHoTen;
    private Label lblHoTen;
    private TextBox txtHoTen;
    private Panel pnlFieldDiaChi;
    private Label lblDiaChi;
    private TextBox txtDiaChi;
    private Panel pnlFieldSDT;
    private Label lblSDT;
    private TextBox txtSoDienThoai;
    private Panel pnlFieldCCCD;
    private Label lblCCCD;
    private TextBox txtCCCD;
    private Panel pnlFieldNhom;
    private Label lblNhom;
    private ComboBox cboNhomDoiTuong;
    private Panel pnlFieldSoHo;
    private Label lblSoHo;
    private NumericUpDown nudSoHoDungChung;
    private Panel pnlFieldTuyen;
    private Label lblTuyen;
    private ComboBox cboMaTuyen;
    private Panel pnlFieldNgayDK;
    private Label lblNgayDK;
    private DateTimePicker dtpNgayDangKy;
    private Panel pnlFieldTrangThai;
    private Label lblTrangThaiCaption;
    private CheckBox chkTrangThai;
}
