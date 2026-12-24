using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại Modal Lập biên bản Thay đồng hồ giữa kỳ xếp dọc 1 cột (giao dịch SqlTransaction trong ThayDongHoBLL)
/// </summary>
public partial class frmThayDongHoDialog : Form
{
    private readonly ThayDongHoBLL _thayDongHoBll = new();
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly string? _preselectedMaKH;
    private int _currentMaDongHoCu;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmThayDongHoDialog(string? preselectedMaKH = null)
    {
        _preselectedMaKH = preselectedMaKH;
        InitializeComponent();

        cboSoChuSoMoi.SelectedIndex = 1; // Mặc định 5 chữ số
        dtpNgayThay.Value = DateTime.Today;

        UiHelper.StyleButton(btnLapBienBan, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnHuy, UiHelper.NeutralColor);
        UiGridHelper.DisableMnemonicsRecursive(this);
    }

    private void frmThayDongHoDialog_Load(object? sender, EventArgs e)
    {
        NapDanhMuc();

        if (!string.IsNullOrWhiteSpace(_preselectedMaKH))
        {
            cboKhachHang.SelectedValue = _preselectedMaKH;
        }

        NapThongTinDongHoCuTheoKH();

        UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
        CenterToParent();
        txtSoSeriMoi.Focus();
    }

    private void NapDanhMuc()
    {
        _isBinding = true;
        try
        {
            var dsKyMo = _thayDongHoBll.LayDanhSachKyGhiChiSo(chiLayKyDangMo: true)
                .Select(k => new SelectItem(k.MaKy, $"{k.MaKy} (Đang mở)"))
                .ToList();
            UiGridHelper.BindSearchableComboBox(
                cboKyGhiChiSo,
                dsKyMo,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text));

            var dsKH = _thayDongHoBll.LayDanhSachKhachHangCoDongHoDeThay()
                .Select(x => new SelectItem(
                    x.KhachHang.MaKH,
                    $"{x.KhachHang.MaKH} - {x.KhachHang.HoTen} ({x.KhachHang.MaTuyen} • ĐH: {x.DongHoHienTai.SoSeri} - {x.DongHoHienTai.TenTrangThai})"))
                .ToList();
            UiGridHelper.BindSearchableComboBox(
                cboKhachHang,
                dsKH,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text),
                _preselectedMaKH);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void NapThongTinDongHoCuTheoKH()
    {
        string? maKH = cboKhachHang.SelectedValue?.ToString();
        if (string.IsNullOrWhiteSpace(maKH))
        {
            _currentMaDongHoCu = 0;
            txtDongHoCuInfo.Text = "Chưa chọn khách hàng";
            btnLapBienBan.Enabled = false;
            return;
        }

        try
        {
            var (dhCu, chiSoGanNhat) = _thayDongHoBll.LayDongHoHienTaiVaChiSo(maKH);
            if (dhCu == null)
            {
                _currentMaDongHoCu = 0;
                txtDongHoCuInfo.Text = "Khách hàng chưa có đồng hồ cũ (Hãy gắn mới ở trang Đồng hồ nước)";
                txtDongHoCuInfo.ForeColor = UiHelper.DangerColor;
                btnLapBienBan.Enabled = false;
            }
            else
            {
                _currentMaDongHoCu = dhCu.MaDongHo;
                txtDongHoCuInfo.Text = $"{dhCu.SoSeri} ({dhCu.SoChuSoBoDem} số - {dhCu.TenTrangThai}) | CS gần nhất: {chiSoGanNhat:N0}";
                txtDongHoCuInfo.ForeColor = Color.FromArgb(30, 58, 138);
                nudChiSoChotCu.Value = Math.Clamp(chiSoGanNhat, 0, 999999);
                btnLapBienBan.Enabled = cboKyGhiChiSo.Items.Count > 0;
            }
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể đọc thông tin đồng hồ cũ: {ex.Message}");
        }
    }

    private void cboKhachHang_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding && !UiGridHelper.ShouldIgnoreComboChange(sender))
            NapThongTinDongHoCuTheoKH();
    }

    private void btnLapBienBan_Click(object? sender, EventArgs e)
    {
        string maKH = cboKhachHang.SelectedValue?.ToString() ?? string.Empty;
        string maKy = cboKyGhiChiSo.SelectedValue?.ToString() ?? string.Empty;
        int soChuSoMoi = int.TryParse(cboSoChuSoMoi.SelectedItem?.ToString(), out int s) ? s : 5;

        if (!UiHelper.Confirm(
                $"Xác nhận lập biên bản thay đồng hồ cho khách hàng '{maKH}' trong kỳ '{maKy}'?\r\n\r\n" +
                $"• Chốt đồng hồ cũ ở chỉ số: {(int)nudChiSoChotCu.Value:N0} m³\r\n" +
                $"• Gắn đồng hồ mới Seri '{txtSoSeriMoi.Text.Trim().ToUpperInvariant()}' với chỉ số đầu: {(int)nudChiSoDauMoi.Value:N0} m³"))
        {
            return;
        }

        try
        {
            int maThay = _thayDongHoBll.LapBienBanThayDongHo(
                maKH,
                maKy,
                _currentMaDongHoCu,
                (int)nudChiSoChotCu.Value,
                txtSoSeriMoi.Text,
                soChuSoMoi,
                (int)nudChiSoDauMoi.Value,
                dtpNgayThay.Value.Date,
                txtLyDo.Text);

            UiHelper.ShowInfo(
                $"Đã lập biên bản thay đồng hồ #{maThay} thành công!\r\n" +
                "Hệ thống đã tự động chuyển đồng hồ cũ sang 'Đã thay', kích hoạt đồng hồ mới 'Đang dùng' và ghi Nhật ký hệ thống.",
                "Giao dịch thành công");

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

    private void dtpNgayThay_ValueChanged(object sender, EventArgs e)
    {
        if(dtpNgayThay.Value.Date > DateTime.Today)
        {
            UiHelper.ShowWarning("Ngày thay đồng hồ không được lớn hơn ngày hiện tại.");
            dtpNgayThay.Value = DateTime.Today;
        }
    }
}
