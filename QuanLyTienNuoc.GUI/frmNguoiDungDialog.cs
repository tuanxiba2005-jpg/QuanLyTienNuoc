using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại Modal Thêm mới / Cập nhật Người dùng bố cục xếp dọc 1 cột (DPI-safe 100%–175%):
/// - Chế độ Thêm mới: hiện ô Mật khẩu khởi tạo, ẩn hoàn toàn khung Đặt lại mật khẩu
/// - Chế độ Sửa: khóa Tên đăng nhập, hiển thị khung Đặt lại mật khẩu riêng, áp dụng chặt BR-01 cho Admin đang đăng nhập
/// </summary>
public partial class frmNguoiDungDialog : Form
{
    private readonly NguoiDungBLL _nguoiDungBll = new();
    private readonly NguoiDungDTO? _editingUser;

    private sealed record RoleItem(string Value, string Text);

    public frmNguoiDungDialog(NguoiDungDTO? editingUser = null)
    {
        _editingUser = editingUser;
        InitializeComponent();

        UiHelper.StyleButton(btnLuu, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnHuy, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnDatLaiMatKhau, UiHelper.WarningColor);
        UiGridHelper.DisableMnemonicsRecursive(this);

        cboVaiTro.DataSource = new List<RoleItem>
        {
            new(AppConstants.VaiTro.Admin, "Quản trị viên (Admin)"),
            new(AppConstants.VaiTro.KinhDoanh, "Bộ phận Kinh doanh & CSKH"),
            new(AppConstants.VaiTro.NghiepVu, "Bộ phận Nghiệp vụ (ĐH & Chỉ số)"),
            new(AppConstants.VaiTro.GhiChiSo, "Nhân viên ghi chỉ số"),
            new(AppConstants.VaiTro.KeToan, "Kế toán doanh thu & công nợ"),
            new(AppConstants.VaiTro.ThuNgan, "Thu ngân quầy thu")
        };
        cboVaiTro.ValueMember = nameof(RoleItem.Value);
        cboVaiTro.DisplayMember = nameof(RoleItem.Text);
    }

    private void frmNguoiDungDialog_Load(object? sender, EventArgs e)
    {
        if (_editingUser == null)
        {
            // Chế độ THÊM MỚI: ẩn hoàn toàn khu vực Đặt lại mật khẩu
            Text = "Thêm mới Tài khoản Người dùng";
            lblDialogTitle.Text = "THÊM TÀI KHOẢN NGƯỜI DÙNG MỚI";
            lblDialogSub.Text = "Nhập thông tin nhân sự, vai trò và mật khẩu khởi tạo";

            pnlInitPassword.Visible = true;
            grpResetPassword.Visible = false;
            lblGhiChuBR01.Visible = false;

            cboVaiTro.SelectedValue = AppConstants.VaiTro.GhiChiSo;
            chkTrangThai.Checked = true;
            CapNhatChieuCaoHopThoaiTuDong();
            txtTenDangNhap.Focus();
        }
        else
        {
            // Chế độ CẬP NHẬT (SỬA): khóa Tên đăng nhập, ẩn mật khẩu khởi tạo, hiện khung Đặt lại mật khẩu
            Text = $"Cập nhật Tài khoản #{_editingUser.MaND}";
            lblDialogTitle.Text = $"CẬP NHẬT TÀI KHOẢN #{_editingUser.MaND} — {_editingUser.TenDangNhap}";
            lblDialogSub.Text = "Chỉnh sửa thông tin nhân sự, phân quyền hoặc đặt lại mật khẩu";

            txtTenDangNhap.Text = _editingUser.TenDangNhap;
            txtTenDangNhap.ReadOnly = true;
            txtTenDangNhap.BackColor = Color.FromArgb(226, 232, 240);

            pnlInitPassword.Visible = true;
            lblMatKhauKhoiTao.Text = "Mật khẩu hiện tại của tài khoản (Admin tra cứu)";
            txtMatKhauKhoiTao.ReadOnly = true;
            txtMatKhauKhoiTao.BackColor = Color.FromArgb(241, 245, 249);
            txtMatKhauKhoiTao.Text = _nguoiDungBll.LayMatKhauHienThiChoAdmin(_editingUser);
            txtMatKhauKhoiTao.PasswordChar = '●';
            chkHienMatKhau.Text = "👁 Hiển thị mật khẩu hiện tại";
            chkHienMatKhau.Checked = false;
            grpResetPassword.Visible = true;

            txtHoTen.Text = _editingUser.HoTen;
            txtSoDienThoai.Text = _editingUser.SoDienThoai ?? string.Empty;
            txtEmail.Text = _editingUser.Email ?? string.Empty;
            cboVaiTro.SelectedValue = _editingUser.VaiTro;
            chkTrangThai.Checked = _editingUser.TrangThai;

            // BR-01 / UC-02: Nếu đang sửa chính tài khoản Admin đang đăng nhập
            bool laTaiKhoanHienTai = _editingUser.MaND == UserSession.MaND;
            if (laTaiKhoanHienTai)
            {
                chkTrangThai.Enabled = false;
                cboVaiTro.Enabled = false;
                grpResetPassword.Enabled = false;
                btnDatLaiMatKhau.Enabled = false;

                lblGhiChuBR01.MaximumSize = new Size(pnlBody.ClientSize.Width - 44, 0);
                lblGhiChuBR01.Visible = true;
                lblGhiChuBR01.Text = "🔒 Quy tắc BR-01: Không thể tự khóa, hạ quyền hoặc đặt lại mật khẩu của tài khoản đang đăng nhập.";
            }

            CapNhatChieuCaoHopThoaiTuDong();
            txtHoTen.Focus();
        }
    }

    /// <summary>
    /// Tính toán chiều cao hộp thoại tự động theo kích thước thật đã scale DPI của tlpForm,
    /// đảm bảo không bao giờ che khuất trường nhập liệu ở mọi độ phân giải 100% - 175%
    /// </summary>
    private void CapNhatChieuCaoHopThoaiTuDong()
    {
        pnlHeader.PerformLayout();
        flpFooterButtons.PerformLayout();
        pnlFooter.PerformLayout();
        tlpForm.PerformLayout();
        pnlBody.PerformLayout();

        int desiredBodyHeight = tlpForm.PreferredSize.Height + pnlBody.Padding.Vertical + 8;
        int totalClientHeight = pnlHeader.Height + desiredBodyHeight + pnlFooter.Height;

        Rectangle workingArea = Screen.FromControl(this).WorkingArea;
        int maxClientHeight = workingArea.Height - 80;

        ClientSize = new Size(ClientSize.Width, Math.Min(totalClientHeight, maxClientHeight));
        CenterToParent();
    }

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        txtMatKhauKhoiTao.PasswordChar = chkHienMatKhau.Checked ? '\0' : '●';
    }

    private void ResetOption_CheckedChanged(object? sender, EventArgs e)
    {
        txtMatKhauReset.Enabled = rdoResetTuyChon.Checked;
        if (rdoResetTuyChon.Checked)
            txtMatKhauReset.Focus();
    }

    private void btnDatLaiMatKhau_Click(object? sender, EventArgs e)
    {
        if (_editingUser == null) return;

        if (_editingUser.MaND == UserSession.MaND)
        {
            UiHelper.ShowWarning("Không thể đặt lại mật khẩu của chính tài khoản đang đăng nhập tại đây.");
            return;
        }

        string matKhauMoi = rdoResetMacDinh.Checked ? "123456" : txtMatKhauReset.Text;
        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
        {
            UiHelper.ShowWarning("Mật khẩu mới phải có ít nhất 6 ký tự.");
            txtMatKhauReset.Focus();
            return;
        }

        string moTaMK = rdoResetMacDinh.Checked ? "mặc định '123456'" : "mật khẩu mới vừa nhập";
        if (!UiHelper.Confirm($"Xác nhận đặt lại mật khẩu cho tài khoản '{_editingUser.TenDangNhap}' ({_editingUser.HoTen}) về {moTaMK}?"))
            return;

        try
        {
            _nguoiDungBll.DatLaiMatKhau(_editingUser.MaND, matKhauMoi);
            _editingUser.MatKhauHash = SecurityHelper.HashPasswordSHA256(matKhauMoi);
            _editingUser.MatKhauGoc = matKhauMoi;
            txtMatKhauKhoiTao.Text = matKhauMoi;
            txtMatKhauReset.Clear();
            UiHelper.ShowInfo($"Đã đặt lại mật khẩu cho tài khoản '{_editingUser.TenDangNhap}' thành công!");
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        try
        {
            var dto = new NguoiDungDTO
            {
                MaND = _editingUser?.MaND ?? 0,
                TenDangNhap = txtTenDangNhap.Text,
                HoTen = txtHoTen.Text,
                SoDienThoai = txtSoDienThoai.Text,
                Email = txtEmail.Text,
                VaiTro = cboVaiTro.SelectedValue?.ToString() ?? AppConstants.VaiTro.GhiChiSo,
                TrangThai = chkTrangThai.Checked
            };

            if (_editingUser == null)
            {
                _nguoiDungBll.ThemNguoiDung(dto, txtMatKhauKhoiTao.Text);
                UiHelper.ShowInfo($"Đã thêm mới tài khoản '{dto.TenDangNhap}' thành công!");
            }
            else
            {
                _nguoiDungBll.CapNhatNguoiDung(dto);
                UiHelper.ShowInfo($"Đã cập nhật thông tin tài khoản '{dto.TenDangNhap}' thành công!");
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
