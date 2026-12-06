namespace QuanLyTienNuoc.GUI;

partial class frmNguoiDungDialog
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
        pnlBody = new Panel();
        tlpForm = new TableLayoutPanel();
        pnlFieldUser = new Panel();
        lblTenDangNhap = new Label();
        txtTenDangNhap = new TextBox();
        pnlInitPassword = new Panel();
        lblMatKhauKhoiTao = new Label();
        txtMatKhauKhoiTao = new TextBox();
        chkHienMatKhau = new CheckBox();
        pnlFieldHoTen = new Panel();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        pnlFieldSDT = new Panel();
        lblSDT = new Label();
        txtSoDienThoai = new TextBox();
        pnlFieldEmail = new Panel();
        lblEmail = new Label();
        txtEmail = new TextBox();
        pnlFieldVaiTro = new Panel();
        lblVaiTro = new Label();
        cboVaiTro = new ComboBox();
        pnlFieldTrangThai = new Panel();
        lblTrangThaiCaption = new Label();
        chkTrangThai = new CheckBox();
        lblGhiChuBR01 = new Label();
        grpResetPassword = new GroupBox();
        tlpResetInner = new TableLayoutPanel();
        rdoResetMacDinh = new RadioButton();
        rdoResetTuyChon = new RadioButton();
        txtMatKhauReset = new TextBox();
        flpResetBtnWrap = new FlowLayoutPanel();
        btnDatLaiMatKhau = new Button();
        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnHuy = new Button();
        btnLuu = new Button();
        pnlHeader.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldUser.SuspendLayout();
        pnlInitPassword.SuspendLayout();
        pnlFieldHoTen.SuspendLayout();
        pnlFieldSDT.SuspendLayout();
        pnlFieldEmail.SuspendLayout();
        pnlFieldVaiTro.SuspendLayout();
        pnlFieldTrangThai.SuspendLayout();
        grpResetPassword.SuspendLayout();
        tlpResetInner.SuspendLayout();
        flpResetBtnWrap.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        SuspendLayout();

        // pnlHeader (tự co giãn theo chữ ở mọi mức DPI)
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
        lblDialogTitle.Text = "THÊM TÀI KHOẢN NGƯỜI DÙNG MỚI";
        lblDialogTitle.UseMnemonic = false;

        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Text = "Nhập thông tin nhân sự, vai trò và mật khẩu khởi tạo";
        lblDialogSub.UseMnemonic = false;

        // pnlFooter (dùng FlowLayoutPanel RightToLeft tự co giãn chống đè nút ở mọi mức DPI)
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
        btnHuy.MinimumSize = new Size(96, 38);
        btnHuy.Padding = new Padding(14, 0, 14, 0);
        btnHuy.Margin = new Padding(0);
        btnHuy.Text = "Đóng";
        btnHuy.Click += btnHuy_Click;

        btnLuu.AutoSize = true;
        btnLuu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLuu.MinimumSize = new Size(150, 38);
        btnLuu.Padding = new Padding(16, 0, 16, 0);
        btnLuu.Margin = new Padding(0, 0, 10, 0);
        btnLuu.Text = "💾 Lưu thông tin";
        btnLuu.Click += btnLuu_Click;

        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLuu);

        // pnlBody
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tlpForm);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Padding = new Padding(20, 14, 20, 14);

        // tlpForm - Xếp dọc 100% theo 1 cột duy nhất
        tlpForm.AutoSize = true;
        tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpForm.ColumnCount = 1;
        tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpForm.Dock = DockStyle.Top;
        tlpForm.RowCount = 8;
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // 1. Tên đăng nhập
        pnlFieldUser.AutoSize = true;
        pnlFieldUser.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldUser.Dock = DockStyle.Fill;
        pnlFieldUser.Margin = new Padding(0, 0, 0, 10);

        lblTenDangNhap.AutoSize = true;
        lblTenDangNhap.Dock = DockStyle.Top;
        lblTenDangNhap.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTenDangNhap.ForeColor = Color.FromArgb(30, 41, 59);
        lblTenDangNhap.Padding = new Padding(0, 0, 0, 4);
        lblTenDangNhap.Text = "Tên đăng nhập (*)";

        txtTenDangNhap.Dock = DockStyle.Top;
        txtTenDangNhap.Font = new Font("Segoe UI", 10F);
        txtTenDangNhap.PlaceholderText = "VD: ghiso3, ketoan2 (3–50 ký tự không dấu)";

        pnlFieldUser.Controls.Add(txtTenDangNhap);
        pnlFieldUser.Controls.Add(lblTenDangNhap);

        // 2. Mật khẩu khởi tạo (chỉ hiện khi Thêm mới)
        pnlInitPassword.AutoSize = true;
        pnlInitPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlInitPassword.Dock = DockStyle.Fill;
        pnlInitPassword.Margin = new Padding(0, 0, 0, 10);

        lblMatKhauKhoiTao.AutoSize = true;
        lblMatKhauKhoiTao.Dock = DockStyle.Top;
        lblMatKhauKhoiTao.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblMatKhauKhoiTao.ForeColor = Color.FromArgb(30, 41, 59);
        lblMatKhauKhoiTao.Padding = new Padding(0, 0, 0, 4);
        lblMatKhauKhoiTao.Text = "Mật khẩu khởi tạo (*) (tối thiểu 6 ký tự)";

        txtMatKhauKhoiTao.Dock = DockStyle.Top;
        txtMatKhauKhoiTao.Font = new Font("Segoe UI", 10F);
        txtMatKhauKhoiTao.PasswordChar = '●';
        txtMatKhauKhoiTao.Text = "123456";

        chkHienMatKhau.AutoSize = true;
        chkHienMatKhau.Dock = DockStyle.Top;
        chkHienMatKhau.Font = new Font("Segoe UI", 9F);
        chkHienMatKhau.ForeColor = Color.FromArgb(71, 85, 105);
        chkHienMatKhau.Padding = new Padding(0, 4, 0, 0);
        chkHienMatKhau.Text = "Hiển thị mật khẩu khởi tạo";
        chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

        pnlInitPassword.Controls.Add(chkHienMatKhau);
        pnlInitPassword.Controls.Add(txtMatKhauKhoiTao);
        pnlInitPassword.Controls.Add(lblMatKhauKhoiTao);

        // 3. Họ và tên nhân viên
        pnlFieldHoTen.AutoSize = true;
        pnlFieldHoTen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldHoTen.Dock = DockStyle.Fill;
        pnlFieldHoTen.Margin = new Padding(0, 0, 0, 10);

        lblHoTen.AutoSize = true;
        lblHoTen.Dock = DockStyle.Top;
        lblHoTen.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblHoTen.ForeColor = Color.FromArgb(30, 41, 59);
        lblHoTen.Padding = new Padding(0, 0, 0, 4);
        lblHoTen.Text = "Họ và tên nhân viên (*)";

        txtHoTen.Dock = DockStyle.Top;
        txtHoTen.Font = new Font("Segoe UI", 10F);
        txtHoTen.PlaceholderText = "Nhập đầy đủ họ và tên tiếng Việt";

        pnlFieldHoTen.Controls.Add(txtHoTen);
        pnlFieldHoTen.Controls.Add(lblHoTen);

        // 4. Số điện thoại (xếp dọc riêng 1 dòng)
        pnlFieldSDT.AutoSize = true;
        pnlFieldSDT.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldSDT.Dock = DockStyle.Fill;
        pnlFieldSDT.Margin = new Padding(0, 0, 0, 10);

        lblSDT.AutoSize = true;
        lblSDT.Dock = DockStyle.Top;
        lblSDT.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblSDT.ForeColor = Color.FromArgb(30, 41, 59);
        lblSDT.Padding = new Padding(0, 0, 0, 4);
        lblSDT.Text = "Số điện thoại";

        txtSoDienThoai.Dock = DockStyle.Top;
        txtSoDienThoai.Font = new Font("Segoe UI", 10F);
        txtSoDienThoai.PlaceholderText = "VD: 0901234567";

        pnlFieldSDT.Controls.Add(txtSoDienThoai);
        pnlFieldSDT.Controls.Add(lblSDT);

        // 5. Email công vụ (xếp dọc riêng 1 dòng)
        pnlFieldEmail.AutoSize = true;
        pnlFieldEmail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldEmail.Dock = DockStyle.Fill;
        pnlFieldEmail.Margin = new Padding(0, 0, 0, 10);

        lblEmail.AutoSize = true;
        lblEmail.Dock = DockStyle.Top;
        lblEmail.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(30, 41, 59);
        lblEmail.Padding = new Padding(0, 0, 0, 4);
        lblEmail.Text = "Email công vụ";

        txtEmail.Dock = DockStyle.Top;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.PlaceholderText = "VD: nhanvien@capnuoc.vn";

        pnlFieldEmail.Controls.Add(txtEmail);
        pnlFieldEmail.Controls.Add(lblEmail);

        // 6. Vai trò phân quyền (xếp dọc riêng 1 dòng)
        pnlFieldVaiTro.AutoSize = true;
        pnlFieldVaiTro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldVaiTro.Dock = DockStyle.Fill;
        pnlFieldVaiTro.Margin = new Padding(0, 0, 0, 10);

        lblVaiTro.AutoSize = true;
        lblVaiTro.Dock = DockStyle.Top;
        lblVaiTro.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblVaiTro.ForeColor = Color.FromArgb(30, 41, 59);
        lblVaiTro.Padding = new Padding(0, 0, 0, 4);
        lblVaiTro.Text = "Vai trò phân quyền (*)";

        cboVaiTro.Dock = DockStyle.Top;
        cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVaiTro.Font = new Font("Segoe UI", 10F);

        pnlFieldVaiTro.Controls.Add(cboVaiTro);
        pnlFieldVaiTro.Controls.Add(lblVaiTro);

        // 7. Trạng thái hoạt động (xếp dọc riêng 1 dòng)
        pnlFieldTrangThai.AutoSize = true;
        pnlFieldTrangThai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldTrangThai.Dock = DockStyle.Fill;
        pnlFieldTrangThai.Margin = new Padding(0, 0, 0, 8);

        lblTrangThaiCaption.AutoSize = true;
        lblTrangThaiCaption.Dock = DockStyle.Top;
        lblTrangThaiCaption.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTrangThaiCaption.ForeColor = Color.FromArgb(30, 41, 59);
        lblTrangThaiCaption.Padding = new Padding(0, 0, 0, 2);
        lblTrangThaiCaption.Text = "Trạng thái tài khoản";

        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.Dock = DockStyle.Top;
        chkTrangThai.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        chkTrangThai.ForeColor = Color.FromArgb(21, 128, 61);
        chkTrangThai.Padding = new Padding(2, 2, 0, 2);
        chkTrangThai.Text = "Đang hoạt động (Cho phép đăng nhập hệ thống)";

        lblGhiChuBR01.AutoSize = true;
        lblGhiChuBR01.Dock = DockStyle.Top;
        lblGhiChuBR01.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
        lblGhiChuBR01.ForeColor = Color.FromArgb(180, 83, 9);
        lblGhiChuBR01.MaximumSize = new Size(460, 0);
        lblGhiChuBR01.Padding = new Padding(0, 4, 0, 0);
        lblGhiChuBR01.Visible = false;

        pnlFieldTrangThai.Controls.Add(lblGhiChuBR01);
        pnlFieldTrangThai.Controls.Add(chkTrangThai);
        pnlFieldTrangThai.Controls.Add(lblTrangThaiCaption);

        // 8. Khung Đặt lại mật khẩu (chỉ hiện ở chế độ Sửa, bên trong cũng xếp dọc hoàn toàn)
        grpResetPassword.AutoSize = true;
        grpResetPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpResetPassword.BackColor = Color.White;
        grpResetPassword.Controls.Add(tlpResetInner);
        grpResetPassword.Dock = DockStyle.Fill;
        grpResetPassword.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        grpResetPassword.ForeColor = Color.FromArgb(30, 58, 138);
        grpResetPassword.Margin = new Padding(0, 4, 0, 4);
        grpResetPassword.Padding = new Padding(12, 8, 12, 10);
        grpResetPassword.Text = "🔑 Đặt lại mật khẩu đăng nhập";

        tlpResetInner.AutoSize = true;
        tlpResetInner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpResetInner.ColumnCount = 1;
        tlpResetInner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpResetInner.Dock = DockStyle.Top;
        tlpResetInner.RowCount = 4;
        tlpResetInner.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpResetInner.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpResetInner.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpResetInner.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        rdoResetMacDinh.AutoSize = true;
        rdoResetMacDinh.Checked = true;
        rdoResetMacDinh.Font = new Font("Segoe UI", 9.25F);
        rdoResetMacDinh.ForeColor = Color.FromArgb(30, 41, 59);
        rdoResetMacDinh.Margin = new Padding(2, 4, 0, 4);
        rdoResetMacDinh.Text = "Đặt về mật khẩu mặc định (123456)";
        rdoResetMacDinh.CheckedChanged += ResetOption_CheckedChanged;

        rdoResetTuyChon.AutoSize = true;
        rdoResetTuyChon.Font = new Font("Segoe UI", 9.25F);
        rdoResetTuyChon.ForeColor = Color.FromArgb(30, 41, 59);
        rdoResetTuyChon.Margin = new Padding(2, 2, 0, 4);
        rdoResetTuyChon.Text = "Nhập mật khẩu mới tùy chọn (tối thiểu 6 ký tự):";
        rdoResetTuyChon.CheckedChanged += ResetOption_CheckedChanged;

        txtMatKhauReset.Dock = DockStyle.Fill;
        txtMatKhauReset.Enabled = false;
        txtMatKhauReset.Font = new Font("Segoe UI", 9.75F);
        txtMatKhauReset.Margin = new Padding(2, 0, 2, 8);
        txtMatKhauReset.PlaceholderText = "Nhập mật khẩu mới tại đây...";

        flpResetBtnWrap.AutoSize = true;
        flpResetBtnWrap.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpResetBtnWrap.Dock = DockStyle.Fill;
        flpResetBtnWrap.FlowDirection = FlowDirection.RightToLeft;
        flpResetBtnWrap.Margin = new Padding(0);
        flpResetBtnWrap.WrapContents = false;

        btnDatLaiMatKhau.AutoSize = true;
        btnDatLaiMatKhau.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDatLaiMatKhau.MinimumSize = new Size(160, 34);
        btnDatLaiMatKhau.Padding = new Padding(14, 0, 14, 0);
        btnDatLaiMatKhau.Margin = new Padding(0);
        btnDatLaiMatKhau.Text = "🔑 Thực hiện đặt lại mật khẩu";
        btnDatLaiMatKhau.Click += btnDatLaiMatKhau_Click;

        flpResetBtnWrap.Controls.Add(btnDatLaiMatKhau);

        tlpResetInner.Controls.Add(rdoResetMacDinh, 0, 0);
        tlpResetInner.Controls.Add(rdoResetTuyChon, 0, 1);
        tlpResetInner.Controls.Add(txtMatKhauReset, 0, 2);
        tlpResetInner.Controls.Add(flpResetBtnWrap, 0, 3);

        // Đưa 8 khối theo thứ tự dọc từ trên xuống dưới vào tlpForm
        tlpForm.Controls.Add(pnlFieldUser, 0, 0);
        tlpForm.Controls.Add(pnlInitPassword, 0, 1);
        tlpForm.Controls.Add(pnlFieldHoTen, 0, 2);
        tlpForm.Controls.Add(pnlFieldSDT, 0, 3);
        tlpForm.Controls.Add(pnlFieldEmail, 0, 4);
        tlpForm.Controls.Add(pnlFieldVaiTro, 0, 5);
        tlpForm.Controls.Add(pnlFieldTrangThai, 0, 6);
        tlpForm.Controls.Add(grpResetPassword, 0, 7);

        // frmNguoiDungDialog
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(520, 620);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmNguoiDungDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Tài khoản Người dùng";
        Load += frmNguoiDungDialog_Load;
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
        pnlFieldUser.ResumeLayout(false);
        pnlFieldUser.PerformLayout();
        pnlInitPassword.ResumeLayout(false);
        pnlInitPassword.PerformLayout();
        pnlFieldHoTen.ResumeLayout(false);
        pnlFieldHoTen.PerformLayout();
        pnlFieldSDT.ResumeLayout(false);
        pnlFieldSDT.PerformLayout();
        pnlFieldEmail.ResumeLayout(false);
        pnlFieldEmail.PerformLayout();
        pnlFieldVaiTro.ResumeLayout(false);
        pnlFieldVaiTro.PerformLayout();
        pnlFieldTrangThai.ResumeLayout(false);
        pnlFieldTrangThai.PerformLayout();
        grpResetPassword.ResumeLayout(false);
        grpResetPassword.PerformLayout();
        tlpResetInner.ResumeLayout(false);
        tlpResetInner.PerformLayout();
        flpResetBtnWrap.ResumeLayout(false);
        flpResetBtnWrap.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblDialogSub;
    private Panel pnlBody;
    private TableLayoutPanel tlpForm;
    private Panel pnlFieldUser;
    private Label lblTenDangNhap;
    private TextBox txtTenDangNhap;
    private Panel pnlInitPassword;
    private Label lblMatKhauKhoiTao;
    private TextBox txtMatKhauKhoiTao;
    private CheckBox chkHienMatKhau;
    private Panel pnlFieldHoTen;
    private Label lblHoTen;
    private TextBox txtHoTen;
    private Panel pnlFieldSDT;
    private Label lblSDT;
    private TextBox txtSoDienThoai;
    private Panel pnlFieldEmail;
    private Label lblEmail;
    private TextBox txtEmail;
    private Panel pnlFieldVaiTro;
    private Label lblVaiTro;
    private ComboBox cboVaiTro;
    private Panel pnlFieldTrangThai;
    private Label lblTrangThaiCaption;
    private CheckBox chkTrangThai;
    private Label lblGhiChuBR01;
    private GroupBox grpResetPassword;
    private TableLayoutPanel tlpResetInner;
    private RadioButton rdoResetMacDinh;
    private RadioButton rdoResetTuyChon;
    private TextBox txtMatKhauReset;
    private FlowLayoutPanel flpResetBtnWrap;
    private Button btnDatLaiMatKhau;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnHuy;
    private Button btnLuu;
}
