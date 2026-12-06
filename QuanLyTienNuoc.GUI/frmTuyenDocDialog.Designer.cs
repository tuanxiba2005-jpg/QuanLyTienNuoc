namespace QuanLyTienNuoc.GUI;

partial class frmTuyenDocDialog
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
        pnlFieldMaTuyen = new Panel();
        lblMaTuyen = new Label();
        txtMaTuyen = new TextBox();
        pnlFieldTenTuyen = new Panel();
        lblTenTuyen = new Label();
        txtTenTuyen = new TextBox();
        pnlFieldKhuVuc = new Panel();
        lblKhuVuc = new Label();
        txtKhuVuc = new TextBox();
        pnlFieldNV = new Panel();
        lblNVPhuTrach = new Label();
        cboNVPhuTrach = new ComboBox();
        pnlFieldTrangThai = new Panel();
        lblTrangThaiCaption = new Label();
        chkTrangThai = new CheckBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpForm.SuspendLayout();
        pnlFieldMaTuyen.SuspendLayout();
        pnlFieldTenTuyen.SuspendLayout();
        pnlFieldKhuVuc.SuspendLayout();
        pnlFieldNV.SuspendLayout();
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
        lblDialogTitle.Text = "THÊM KHU VỰC CẤP NƯỚC MỚI";

        lblDialogSub.AutoSize = true;
        lblDialogSub.Dock = DockStyle.Top;
        lblDialogSub.Font = new Font("Segoe UI", 9F);
        lblDialogSub.ForeColor = Color.FromArgb(186, 230, 253);
        lblDialogSub.Padding = new Padding(0, 4, 0, 0);
        lblDialogSub.Text = "Khai báo mã khu vực, địa bàn hành chính và phân công nhân viên ghi chỉ số";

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
        btnLuu.MinimumSize = new Size(150, 38);
        btnLuu.Padding = new Padding(16, 0, 16, 0);
        btnLuu.Text = "💾 Lưu khu vực";
        btnLuu.Click += btnLuu_Click;

        flpFooterButtons.Controls.Add(btnHuy);
        flpFooterButtons.Controls.Add(btnLuu);

        // pnlBody
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tlpForm);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Padding = new Padding(20, 16, 20, 14);

        // tlpForm - Xếp dọc 1 cột
        tlpForm.AutoSize = true;
        tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpForm.ColumnCount = 1;
        tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpForm.Dock = DockStyle.Top;
        tlpForm.RowCount = 5;
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // 1. Mã khu vực
        pnlFieldMaTuyen.AutoSize = true;
        pnlFieldMaTuyen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldMaTuyen.Dock = DockStyle.Fill;
        pnlFieldMaTuyen.Margin = new Padding(0, 0, 0, 12);

        lblMaTuyen.AutoSize = true;
        lblMaTuyen.Dock = DockStyle.Top;
        lblMaTuyen.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblMaTuyen.ForeColor = Color.FromArgb(30, 41, 59);
        lblMaTuyen.Padding = new Padding(0, 0, 0, 4);
        lblMaTuyen.Text = "Mã khu vực (*)";

        txtMaTuyen.CharacterCasing = CharacterCasing.Upper;
        txtMaTuyen.Dock = DockStyle.Top;
        txtMaTuyen.Font = new Font("Segoe UI", 10F);
        txtMaTuyen.PlaceholderText = "VD: KV01, KV02, T01...";

        pnlFieldMaTuyen.Controls.Add(txtMaTuyen);
        pnlFieldMaTuyen.Controls.Add(lblMaTuyen);

        // 2. Tên khu vực
        pnlFieldTenTuyen.AutoSize = true;
        pnlFieldTenTuyen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldTenTuyen.Dock = DockStyle.Fill;
        pnlFieldTenTuyen.Margin = new Padding(0, 0, 0, 12);

        lblTenTuyen.AutoSize = true;
        lblTenTuyen.Dock = DockStyle.Top;
        lblTenTuyen.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTenTuyen.ForeColor = Color.FromArgb(30, 41, 59);
        lblTenTuyen.Padding = new Padding(0, 0, 0, 4);
        lblTenTuyen.Text = "Tên khu vực cấp nước (*)";

        txtTenTuyen.Dock = DockStyle.Top;
        txtTenTuyen.Font = new Font("Segoe UI", 10F);
        txtTenTuyen.PlaceholderText = "VD: Khu vực 01 - Phường Hoàn Kiếm";

        pnlFieldTenTuyen.Controls.Add(txtTenTuyen);
        pnlFieldTenTuyen.Controls.Add(lblTenTuyen);

        // 3. Địa bàn hành chính
        pnlFieldKhuVuc.AutoSize = true;
        pnlFieldKhuVuc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldKhuVuc.Dock = DockStyle.Fill;
        pnlFieldKhuVuc.Margin = new Padding(0, 0, 0, 12);

        lblKhuVuc.AutoSize = true;
        lblKhuVuc.Dock = DockStyle.Top;
        lblKhuVuc.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblKhuVuc.ForeColor = Color.FromArgb(30, 41, 59);
        lblKhuVuc.Padding = new Padding(0, 0, 0, 4);
        lblKhuVuc.Text = "Địa bàn hành chính";

        txtKhuVuc.Dock = DockStyle.Top;
        txtKhuVuc.Font = new Font("Segoe UI", 10F);
        txtKhuVuc.PlaceholderText = "VD: Tổ 1–5, Phường Bến Nghé...";

        pnlFieldKhuVuc.Controls.Add(txtKhuVuc);
        pnlFieldKhuVuc.Controls.Add(lblKhuVuc);

        // 4. Nhân viên Ghi chỉ số phụ trách
        pnlFieldNV.AutoSize = true;
        pnlFieldNV.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldNV.Dock = DockStyle.Fill;
        pnlFieldNV.Margin = new Padding(0, 0, 0, 12);

        lblNVPhuTrach.AutoSize = true;
        lblNVPhuTrach.Dock = DockStyle.Top;
        lblNVPhuTrach.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblNVPhuTrach.ForeColor = Color.FromArgb(30, 41, 59);
        lblNVPhuTrach.Padding = new Padding(0, 0, 0, 4);
        lblNVPhuTrach.Text = "Nhân viên Ghi chỉ số phụ trách";

        cboNVPhuTrach.Dock = DockStyle.Top;
        cboNVPhuTrach.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNVPhuTrach.Font = new Font("Segoe UI", 10F);

        pnlFieldNV.Controls.Add(cboNVPhuTrach);
        pnlFieldNV.Controls.Add(lblNVPhuTrach);

        // 5. Trạng thái hoạt động
        pnlFieldTrangThai.AutoSize = true;
        pnlFieldTrangThai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFieldTrangThai.Dock = DockStyle.Fill;
        pnlFieldTrangThai.Margin = new Padding(0, 0, 0, 4);

        lblTrangThaiCaption.AutoSize = true;
        lblTrangThaiCaption.Dock = DockStyle.Top;
        lblTrangThaiCaption.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblTrangThaiCaption.ForeColor = Color.FromArgb(30, 41, 59);
        lblTrangThaiCaption.Padding = new Padding(0, 0, 0, 2);
        lblTrangThaiCaption.Text = "Trạng thái khu vực";

        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.Dock = DockStyle.Top;
        chkTrangThai.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        chkTrangThai.ForeColor = Color.FromArgb(21, 128, 61);
        chkTrangThai.Padding = new Padding(2, 2, 0, 2);
        chkTrangThai.Text = "Đang hoạt động (Cho phép phân công ghi chỉ số)";

        pnlFieldTrangThai.Controls.Add(chkTrangThai);
        pnlFieldTrangThai.Controls.Add(lblTrangThaiCaption);

        tlpForm.Controls.Add(pnlFieldMaTuyen, 0, 0);
        tlpForm.Controls.Add(pnlFieldTenTuyen, 0, 1);
        tlpForm.Controls.Add(pnlFieldKhuVuc, 0, 2);
        tlpForm.Controls.Add(pnlFieldNV, 0, 3);
        tlpForm.Controls.Add(pnlFieldTrangThai, 0, 4);

        // frmTuyenDocDialog
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(510, 480);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmTuyenDocDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Tuyến đọc";
        Load += frmTuyenDocDialog_Load;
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
        pnlFieldMaTuyen.ResumeLayout(false);
        pnlFieldMaTuyen.PerformLayout();
        pnlFieldTenTuyen.ResumeLayout(false);
        pnlFieldTenTuyen.PerformLayout();
        pnlFieldKhuVuc.ResumeLayout(false);
        pnlFieldKhuVuc.PerformLayout();
        pnlFieldNV.ResumeLayout(false);
        pnlFieldNV.PerformLayout();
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
    private Panel pnlFieldMaTuyen;
    private Label lblMaTuyen;
    private TextBox txtMaTuyen;
    private Panel pnlFieldTenTuyen;
    private Label lblTenTuyen;
    private TextBox txtTenTuyen;
    private Panel pnlFieldKhuVuc;
    private Label lblKhuVuc;
    private TextBox txtKhuVuc;
    private Panel pnlFieldNV;
    private Label lblNVPhuTrach;
    private ComboBox cboNVPhuTrach;
    private Panel pnlFieldTrangThai;
    private Label lblTrangThaiCaption;
    private CheckBox chkTrangThai;
}
