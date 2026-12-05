using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại Modal Mở mới / Cập nhật mốc ngày Kỳ ghi chỉ số xếp dọc 1 cột
/// </summary>
public partial class frmKyGhiChiSoDialog : Form
{
    private readonly KyGhiChiSoBLL _kyBll = new();
    private readonly KyGhiChiSoDTO? _editingKy;
    private readonly int _suggestedMonth;
    private readonly int _suggestedYear;
    private bool _isBinding;

    public frmKyGhiChiSoDialog(KyGhiChiSoDTO? editingKy = null, int? suggestedMonth = null, int? suggestedYear = null)
    {
        _editingKy = editingKy;
        _suggestedMonth = suggestedMonth ?? DateTime.Today.Month;
        _suggestedYear = suggestedYear ?? DateTime.Today.Year;
        InitializeComponent();

        UiHelper.StyleButton(btnLuu, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnHuy, UiHelper.NeutralColor);
        UiGridHelper.DisableMnemonicsRecursive(this);
    }

    private void frmKyGhiChiSoDialog_Load(object? sender, EventArgs e)
    {
        _isBinding = true;
        if (_editingKy == null)
        {
            Text = "Mở Kỳ ghi chỉ số mới";
            lblDialogTitle.Text = "MỞ KỲ GHI CHỈ SỐ MỚI";
            lblDialogSub.Text = "Thiết lập tháng/năm, khoảng thời gian ghi số và hạn thanh toán hóa đơn";
            btnLuu.Text = "💾 Mở kỳ ghi số";

            nudThang.Enabled = true;
            nudNam.Enabled = true;
            nudThang.Value = Math.Clamp(_suggestedMonth, 1, 12);
            nudNam.Value = Math.Clamp(_suggestedYear, 2020, 2100);
            CapNhatMocNgayTheoThangNam((int)nudThang.Value, (int)nudNam.Value);

            lblGhiChuTrangThai.Text = "● Trạng thái khởi tạo: Đang mở (Cho phép ghi & duyệt chỉ số)";
            lblGhiChuTrangThai.ForeColor = UiHelper.SuccessColor;
        }
        else
        {
            bool dangMo = _editingKy.TrangThaiKy == AppConstants.TrangThaiKy.DangMo;

            Text = $"Cập nhật Kỳ ghi chỉ số {_editingKy.MaKy}";
            lblDialogTitle.Text = $"KỲ GHI CHỈ SỐ — {_editingKy.MaKy}";
            lblDialogSub.Text = dangMo
                ? "Điều chỉnh ngày bắt đầu, ngày kết thúc hoặc hạn thanh toán cho kỳ đang mở"
                : "Kỳ ghi chỉ số này đã chốt sổ (chỉ xem thông tin)";

            nudThang.Value = Math.Clamp(_editingKy.Thang, 1, 12);
            nudNam.Value = Math.Clamp(_editingKy.Nam, 2020, 2100);
            nudThang.Enabled = false;
            nudNam.Enabled = false;
            txtMaKy.Text = _editingKy.MaKy;

            dtpNgayBatDau.Value = _editingKy.NgayBatDau;
            dtpNgayKetThuc.Value = _editingKy.NgayKetThuc;
            dtpHanThanhToan.Value = _editingKy.HanThanhToan;

            dtpNgayBatDau.Enabled = dangMo;
            dtpNgayKetThuc.Enabled = dangMo;
            dtpHanThanhToan.Enabled = dangMo;

            btnLuu.Text = "💾 Lưu mốc ngày";
            btnLuu.Visible = dangMo;

            lblGhiChuTrangThai.Text = dangMo
                ? $"● Trạng thái hiện tại: {_editingKy.TenTrangThaiKy}"
                : "🔒 Kỳ đã chốt sổ (DaChot) — Không thể chỉnh sửa thông tin kỳ.";
            lblGhiChuTrangThai.ForeColor = dangMo ? UiHelper.SuccessColor : UiHelper.WarningColor;
        }
        _isBinding = false;

        UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
        CenterToParent();
    }

    private void CapNhatMocNgayTheoThangNam(int thang, int nam)
    {
        txtMaKy.Text = $"{nam:D4}-{thang:D2}";
        var dauThang = new DateTime(nam, thang, 1);
        var cuoiThang = dauThang.AddMonths(1).AddDays(-1);
        var hanTT = dauThang.AddMonths(1).AddDays(14);

        dtpNgayBatDau.Value = dauThang;
        dtpNgayKetThuc.Value = cuoiThang;
        dtpHanThanhToan.Value = hanTT;
    }

    private void ThangNam_ValueChanged(object? sender, EventArgs e)
    {
        if (!_isBinding && _editingKy == null)
        {
            CapNhatMocNgayTheoThangNam((int)nudThang.Value, (int)nudNam.Value);
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_editingKy == null)
            {
                string maKy = _kyBll.MoKyMoi(
                    (int)nudThang.Value,
                    (int)nudNam.Value,
                    dtpNgayBatDau.Value,
                    dtpNgayKetThuc.Value,
                    dtpHanThanhToan.Value);
                UiHelper.ShowInfo($"Đã mở kỳ ghi chỉ số mới '{maKy}' thành công!");
            }
            else
            {
                _kyBll.CapNhatKyDangMo(
                    _editingKy.MaKy,
                    dtpNgayBatDau.Value,
                    dtpNgayKetThuc.Value,
                    dtpHanThanhToan.Value);
                UiHelper.ShowInfo($"Đã cập nhật mốc ngày cho kỳ '{_editingKy.MaKy}' thành công!");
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
