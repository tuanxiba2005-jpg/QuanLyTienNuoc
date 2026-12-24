using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form chính của hệ thống: Thanh Menu Ngang trên đầu phân quyền 6 vai trò + Panel dưới rộng 100% chiều ngang nhúng Form con
/// </summary>
public partial class frmMain : Form
{
    public bool IsLoggingOut { get; private set; }

    private Form? _activeChildForm;
    private Button? _activeMenuButton;
    private Button? _btnMenuThayDongHo;
    private Button? _btnMenuThuTien;
    private readonly List<Button> _navButtons = new();
    private readonly Dictionary<string, Button> _routeButtonMap = new(StringComparer.OrdinalIgnoreCase);

    public frmMain()
    {
        InitializeComponent();
        UiHelper.StyleButton(btnDoiMatKhau, Color.FromArgb(30, 41, 59));
        UiHelper.StyleButton(btnDangXuat, Color.FromArgb(185, 28, 28));
        btnDoiMatKhau.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        btnDangXuat.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        UiGridHelper.DisableMnemonicsRecursive(this);
    }

    private void frmMain_Load(object? sender, EventArgs e)
    {
        var user = UserSession.CurrentUser;
        if (user == null)
        {
            IsLoggingOut = true;
            Close();
            return;
        }

        lblCurrentUser.Text = $"👤 {user.HoTen} ({user.TenDangNhap})";
        lblCurrentRole.Text = $"• {user.TenVaiTro}";
        CapNhatDongHo();

        KhoiTaoMenuPhanQuyen(user.VaiTro);
    }

    /// <summary>
    /// Dựng Thanh Menu Ngang động hoàn chỉnh cho 6 vai trò chuẩn Công ty Cấp nước sạch:
    /// Admin, KinhDoanh, NghiepVu, GhiChiSo, KeToan, ThuNgan — giải phóng 100% chiều ngang cho bảng dữ liệu
    /// </summary>
    private void KhoiTaoMenuPhanQuyen(string vaiTro)
    {
        flpMenu.SuspendLayout();
        flpMenu.Controls.Clear();
        _navButtons.Clear();
        _routeButtonMap.Clear();

        Button btnHome = ThemNutMenu("Home", "🏠 Trang chủ", (btn) => HienThiTrangChu(btn));

        switch (vaiTro)
        {
            case AppConstants.VaiTro.Admin:
                ThemVachNganNhom();
                ThemNutMenu("NguoiDung", "👥 Người dùng", (btn) =>
                    MoFormCon(new frmNguoiDung(), btn, "QUẢN LÝ NGƯỜI DÙNG & PHÂN QUYỀN"));
                ThemNutMenu("KhuVuc", "🗺️ Khu vực", (btn) =>
                    MoFormCon(new frmTuyenDoc(), btn, "QUẢN LÝ KHU VỰC CẤP NƯỚC & PHÂN CÔNG GHI SỐ"));
                ThemNutMenu("BangGia", "💧 Bảng giá nước", (btn) =>
                    MoFormCon(new frmBangGia(), btn, "QUẢN LÝ BẢNG GIÁ NƯỚC & BẬC THANG"));

                ThemVachNganNhom();
                ThemNutMenu("BaoCao", "📊 Báo cáo & Thống kê", (btn) =>
                    MoFormCon(new frmBaoCaoThongKe(), btn, "BÁO CÁO TIỀN NƯỚC"));
                ThemNutMenu("DoiSoat", "🏦 Đối soát Sổ quỹ", (btn) =>
                    MoFormCon(new frmDoiSoatThuNgan(), btn, "ĐỐI SOÁT PHIẾU THU & SỔ QUỸ THU NGÂN"));
                ThemNutMenu("CongNoQuaHan", "⏰ Nợ quá hạn", (btn) =>
                    MoFormCon(new frmCongNoQuaHan(), btn, "DANH SÁCH NỢ QUÁ HẠN & NHẮC NỢ"));
                ThemNutMenu("NhatKy", "🛡️ Nhật ký hệ thống", (btn) =>
                    MoFormCon(new frmNhatKyHeThong(), btn, "NHẬT KÝ HỆ THỐNG (AUDIT LOG)"));
                ThemNutMenu("KiemThu", "🧪 Kiểm thử Bậc thang", (btn) =>
                    MoFormCon(new frmKiemThuTinhTien(), btn, "KIỂM THỬ THUẬT TOÁN TINHTIENNUOCBLL"));
                break;

            case AppConstants.VaiTro.KinhDoanh:
                ThemVachNganNhom();
                ThemNutMenu("KhuVuc", "🗺️ Quản lý Khu vực", (btn) =>
                    MoFormCon(new frmTuyenDoc(), btn, "QUẢN LÝ KHU VỰC CẤP NƯỚC & PHÂN CÔNG GHI SỐ"));
                ThemNutMenu("KhachHang", "🏘️ Quản lý Khách hàng", (btn) =>
                    MoFormCon(new frmKhachHang(), btn, "QUẢN LÝ HỒ SƠ KHÁCH HÀNG & HỢP ĐỒNG CẤP NƯỚC"));

                ThemVachNganNhom();
                ThemNutMenu("CongNoQuaHan", "⏰ Khách hàng Nợ quá hạn", (btn) =>
                    MoFormCon(new frmCongNoQuaHan(), btn, "THEO DÕI NỢ QUÁ HẠN & NHẮC NỢ / NGỪNG CẤP NƯỚC"));
                ThemNutMenu("BangGia", "💧 Tra cứu Bảng giá nước", (btn) =>
                    MoFormCon(new frmBangGia(), btn, "TRA CỨU BIỂU GIÁ NƯỚC & THUẾ PHÍ HIỆN HÀNH"));
                ThemNutMenu("BaoCao", "📊 Thống kê Sản lượng", (btn) =>
                    MoFormCon(new frmBaoCaoThongKe(), btn, "THỐNG KÊ SẢN LƯỢNG & DOANH THU THEO NHÓM ĐỐI TƯỢNG"));
                break;

            case AppConstants.VaiTro.NghiepVu:
                ThemVachNganNhom();
                ThemNutMenu("DongHo", "⏱️ Quản lý Đồng hồ nước", (btn) =>
                    MoFormCon(new frmDongHoNuoc(), btn, "QUẢN LÝ ĐỒNG HỒ NƯỚC THEO KHÁCH HÀNG"));
                _btnMenuThayDongHo = ThemNutMenu("ThayDongHo", "🔄 Thay đồng hồ giữa kỳ", (btn) =>
                    MoFormCon(new frmThayDongHo(), btn, "LẬP BIÊN BẢN THAY ĐỒNG HỒ GIỮA KỲ"));

                ThemVachNganNhom();
                ThemNutMenu("KyGhi", "📅 Kỳ ghi chỉ số", (btn) =>
                    MoFormCon(new frmKyGhiChiSo(), btn, "MỞ / CHỐT KỲ GHI CHỈ SỐ HÀNG THÁNG"));
                ThemNutMenu("DuyetChiSo", "⚠️ Duyệt chỉ số bất thường", (btn) =>
                    MoFormCon(new frmDuyetChiSo(), btn, "KIỂM DUYỆT CHỈ SỐ NƯỚC & CẢNH BÁO BẤT THƯỜNG"));
                break;

            case AppConstants.VaiTro.GhiChiSo:
                ThemVachNganNhom();
                ThemNutMenu("InSoGhi", "📋 Khu vực & In sổ ghi", (btn) =>
                    MoFormCon(new frmGhiChiSo(moSanInSo: true), btn, "DANH SÁCH KHU VỰC PHÂN CÔNG & IN SỔ GHI GIẤY"));
                ThemNutMenu("NhapChiSo", "⌨️ Nhập chỉ số nước", (btn) =>
                    MoFormCon(new frmGhiChiSo(moSanInSo: false), btn, "NHẬP NHANH CHỈ SỐ NƯỚC HÀNG THÁNG"));
                break;

            case AppConstants.VaiTro.KeToan:
                ThemVachNganNhom();
                ThemNutMenu("HoaDon", "🧾 Phát hành & Hủy hóa đơn", (btn) =>
                    MoFormCon(new frmTinhTienHoaDon(), btn, "TÍNH TIỀN - PHÁT HÀNH & QUẢN LÝ HÓA ĐƠN"));
                ThemNutMenu("DoiSoat", "🏦 Đối soát Sổ quỹ Thu ngân", (btn) =>
                    MoFormCon(new frmDoiSoatThuNgan(), btn, "ĐỐI SOÁT PHIẾU THU & CHỐT SỔ QUỸ THU NGÂN"));

                ThemVachNganNhom();
                ThemNutMenu("BaoCao", "📊 Báo cáo Doanh thu", (btn) =>
                    MoFormCon(new frmBaoCaoThongKe(), btn, "BÁO CÁO TIỀN NƯỚC"));
                ThemNutMenu("CongNoQuaHan", "⏰ Công nợ quá hạn", (btn) =>
                    MoFormCon(new frmCongNoQuaHan(), btn, "THEO DÕI CÔNG NỢ TỒN ĐỌNG & QUÁ HẠN"));
                ThemNutMenu("BangGia", "💧 Biểu giá & Thuế phí", (btn) =>
                    MoFormCon(new frmBangGia(), btn, "TRA CỨU BIỂU GIÁ NƯỚC, THUẾ VAT & PHÍ BVMT"));
                break;

            case AppConstants.VaiTro.ThuNgan:
                ThemVachNganNhom();
                _btnMenuThuTien = ThemNutMenu("ThuTien", "💰 Tra cứu nợ & Thu tiền", (btn) =>
                    MoFormCon(new frmThuTien(), btn, "TRA CỨU CÔNG NỢ & GẠCH NỢ HÓA ĐƠN"));
                ThemNutMenu("CongNoQuaHan", "⏰ Nợ quá hạn & Nhắc nợ", (btn) =>
                    MoFormCon(new frmCongNoQuaHan(), btn, "DANH SÁCH KHÁCH HÀNG NỢ QUÁ HẠN"));
                break;
        }

        flpMenu.ResumeLayout(true);
        HienThiTrangChu(btnHome);
    }

    private void ThemVachNganNhom()
    {
        var sep = new Panel
        {
            Width = 1,
            Height = 22,
            BackColor = Color.FromArgb(51, 65, 85),
            Margin = new Padding(4, 8, 8, 4)
        };
        flpMenu.Controls.Add(sep);
    }

    private Button ThemNutMenu(string routeKey, string text, Action<Button> onClick)
    {
        var btn = new Button
        {
            Text = text,
            UseMnemonic = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(0, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(11, 0, 11, 0),
            Margin = new Padding(0, 2, 6, 2),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
        btn.Click += (_, _) => onClick(btn);

        _navButtons.Add(btn);
        _routeButtonMap[routeKey] = btn;
        flpMenu.Controls.Add(btn);
        return btn;
    }

    private void DanhDauNutDangChon(Button? selectedBtn)
    {
        _activeMenuButton = selectedBtn;
        foreach (var btn in _navButtons)
        {
            bool active = ReferenceEquals(btn, selectedBtn);
            btn.BackColor = active ? UiHelper.SidebarActive : Color.FromArgb(30, 41, 59);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI Semibold", 9.25F, active ? FontStyle.Bold : FontStyle.Regular);
        }

        btnDoiMatKhau.BackColor = ReferenceEquals(selectedBtn, btnDoiMatKhau)
            ? UiHelper.SidebarActive
            : Color.FromArgb(30, 41, 59);
    }

    /// <summary>
    /// Nhúng Form con vào vùng nội dung rộng 100% chiều ngang chuẩn TopLevel = false; Dock = DockStyle.Fill
    /// </summary>
    public void MoFormCon(Form childForm, Button? menuButton, string tieuDeTrang)
    {
        if (_activeChildForm != null)
        {
            _activeChildForm.Close();
            _activeChildForm.Dispose();
            _activeChildForm = null;
        }

        pnlContent.Controls.Clear();
        DanhDauNutDangChon(menuButton);
        lblPageTitle.Text = tieuDeTrang;

        _activeChildForm = childForm;
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;
        UiGridHelper.DisableMnemonicsRecursive(childForm);

        pnlContent.Controls.Add(childForm);
        pnlContent.Tag = childForm;
        childForm.Show();
    }

    public void DieuHuongTuDashboard(string routeKey)
    {
        if (_routeButtonMap.TryGetValue(routeKey, out Button? btn))
        {
            btn.PerformClick();
        }
    }

    public void MoFormThayDongHo(string? maKH = null)
    {
        MoFormCon(new frmThayDongHo(maKH), _btnMenuThayDongHo, "LẬP BIÊN BẢN THAY ĐỒNG HỒ GIỮA KỲ");
    }

    /// <summary>
    /// UC-14: Điều hướng nhanh từ frmCongNoQuaHan sang frmThuTien nạp sẵn mã hóa đơn cần thu
    /// </summary>
    public void MoFormThuTien(string? maHoaDon = null)
    {
        MoFormCon(new frmThuTien(maHoaDon), _btnMenuThuTien, "TRA CỨU CÔNG NỢ & GẠCH NỢ HÓA ĐƠN");
    }

    private void HienThiTrangChu(Button btnHome)
    {
        MoFormCon(new frmDashboard(), btnHome, "BẢNG ĐIỀU HÀNH TRỰC TUYẾN");
    }

    private void btnDoiMatKhau_Click(object? sender, EventArgs e)
    {
        MoFormCon(new frmDoiMatKhau(), btnDoiMatKhau, "ĐỔI MẬT KHẨU CÁ NHÂN");
    }

    private void btnDangXuat_Click(object? sender, EventArgs e)
    {
        if (!UiHelper.Confirm("Bạn có muốn đăng xuất khỏi phiên làm việc hiện tại?"))
            return;

        UserSession.Clear();
        IsLoggingOut = true;
        Close();
    }

    private void tmrClock_Tick(object? sender, EventArgs e) => CapNhatDongHo();

    private void CapNhatDongHo()
    {
        lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
    }

    private void frmMain_FormClosed(object? sender, FormClosedEventArgs e)
    {
        if (_activeChildForm != null)
        {
            _activeChildForm.Dispose();
            _activeChildForm = null;
        }
    }
}
