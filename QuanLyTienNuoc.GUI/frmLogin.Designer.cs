namespace QuanLyTienNuoc.GUI;

partial class frmLogin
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
        pnlTopAccent = new Panel();
        pnlMain = new Panel();
        lblLoginTitle = new Label();
        lblLoginSub = new Label();
        lblUser = new Label();
        txtTenDangNhap = new TextBox();
        lblPass = new Label();
        txtMatKhau = new TextBox();
        chkHienMatKhau = new CheckBox();
        btnDangNhap = new Button();
        btnThoat = new Button();
        pnlMain.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTopAccent
        // 
        pnlTopAccent.BackColor = Color.FromArgb(2, 132, 199);
        pnlTopAccent.Dock = DockStyle.Top;
        pnlTopAccent.Location = new Point(0, 0);
        pnlTopAccent.Name = "pnlTopAccent";
        pnlTopAccent.Size = new Size(420, 5);
        pnlTopAccent.TabIndex = 0;
        // 
        // pnlMain
        // 
        pnlMain.BackColor = Color.White;
        pnlMain.Controls.Add(btnThoat);
        pnlMain.Controls.Add(btnDangNhap);
        pnlMain.Controls.Add(chkHienMatKhau);
        pnlMain.Controls.Add(txtMatKhau);
        pnlMain.Controls.Add(lblPass);
        pnlMain.Controls.Add(txtTenDangNhap);
        pnlMain.Controls.Add(lblUser);
        pnlMain.Controls.Add(lblLoginSub);
        pnlMain.Controls.Add(lblLoginTitle);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(0, 5);
        pnlMain.Name = "pnlMain";
        pnlMain.Size = new Size(420, 400);
        pnlMain.TabIndex = 1;
        // 
        // lblLoginTitle
        // 
        lblLoginTitle.AutoSize = true;
        lblLoginTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLoginTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblLoginTitle.Location = new Point(45, 28);
        lblLoginTitle.Name = "lblLoginTitle";
        lblLoginTitle.Size = new Size(245, 30);
        lblLoginTitle.TabIndex = 0;
        lblLoginTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
        // 
        // lblLoginSub
        // 
        lblLoginSub.AutoSize = true;
        lblLoginSub.Font = new Font("Segoe UI", 9.5F);
        lblLoginSub.ForeColor = Color.FromArgb(100, 116, 139);
        lblLoginSub.Location = new Point(47, 64);
        lblLoginSub.Name = "lblLoginSub";
        lblLoginSub.Size = new Size(238, 17);
        lblLoginSub.TabIndex = 1;
        lblLoginSub.Text = "Phần mềm Quản lý Tính tiền nước sạch";
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblUser.ForeColor = Color.FromArgb(51, 65, 85);
        lblUser.Location = new Point(45, 106);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(96, 17);
        lblUser.TabIndex = 2;
        lblUser.Text = "Tên đăng nhập";
        // 
        // txtTenDangNhap
        // 
        txtTenDangNhap.Font = new Font("Segoe UI", 11F);
        txtTenDangNhap.Location = new Point(45, 130);
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.PlaceholderText = "Nhập tên đăng nhập";
        txtTenDangNhap.Size = new Size(330, 27);
        txtTenDangNhap.TabIndex = 3;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblPass.ForeColor = Color.FromArgb(51, 65, 85);
        lblPass.Location = new Point(45, 174);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(64, 17);
        lblPass.TabIndex = 4;
        lblPass.Text = "Mật khẩu";
        // 
        // txtMatKhau
        // 
        txtMatKhau.Font = new Font("Segoe UI", 11F);
        txtMatKhau.Location = new Point(45, 198);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.PasswordChar = '●';
        txtMatKhau.PlaceholderText = "Nhập mật khẩu";
        txtMatKhau.Size = new Size(330, 27);
        txtMatKhau.TabIndex = 5;
        // 
        // chkHienMatKhau
        // 
        chkHienMatKhau.AutoSize = true;
        chkHienMatKhau.Font = new Font("Segoe UI", 9F);
        chkHienMatKhau.ForeColor = Color.FromArgb(71, 85, 105);
        chkHienMatKhau.Location = new Point(45, 234);
        chkHienMatKhau.Name = "chkHienMatKhau";
        chkHienMatKhau.Size = new Size(122, 19);
        chkHienMatKhau.TabIndex = 6;
        chkHienMatKhau.Text = "Hiển thị mật khẩu";
        chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
        // 
        // btnDangNhap
        // 
        btnDangNhap.Location = new Point(45, 272);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.Size = new Size(330, 42);
        btnDangNhap.TabIndex = 7;
        btnDangNhap.Text = "ĐĂNG NHẬP";
        btnDangNhap.Click += btnDangNhap_Click;
        // 
        // btnThoat
        // 
        btnThoat.Location = new Point(45, 326);
        btnThoat.Name = "btnThoat";
        btnThoat.Size = new Size(330, 36);
        btnThoat.TabIndex = 8;
        btnThoat.Text = "Thoát";
        btnThoat.Click += btnThoat_Click;
        // 
        // frmLogin
        // 
        AcceptButton = btnDangNhap;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnThoat;
        ClientSize = new Size(420, 405);
        Controls.Add(pnlMain);
        Controls.Add(pnlTopAccent);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "frmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - Phần mềm Quản lý Tính tiền nước sạch";
        Load += frmLogin_Load;
        pnlMain.ResumeLayout(false);
        pnlMain.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlTopAccent = null!;
    private Panel pnlMain = null!;
    private Label lblLoginTitle = null!;
    private Label lblLoginSub = null!;
    private Label lblUser = null!;
    private TextBox txtTenDangNhap = null!;
    private Label lblPass = null!;
    private TextBox txtMatKhau = null!;
    private CheckBox chkHienMatKhau = null!;
    private Button btnDangNhap = null!;
    private Button btnThoat = null!;
}
