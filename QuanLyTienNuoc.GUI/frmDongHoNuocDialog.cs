using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại Modal Gắn mới / Cập nhật Đồng hồ nước xếp dọc 1 cột (giữ nguyên quy tắc 1 đồng hồ DangDung/KH)
/// </summary>
public partial class frmDongHoNuocDialog : Form
{
    private readonly DongHoNuocBLL _dongHoBll = new();
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly DongHoNuocDTO? _editingDH;

    private sealed record SelectItem(string Value, string Text);

    public frmDongHoNuocDialog(DongHoNuocDTO? editingDH = null)
    {
        _editingDH = editingDH;
        InitializeComponent();

        cboSoChuSo.SelectedIndex = 1; // Mặc định 5 chữ số
        UiHelper.StyleButton(btnLuu, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnHuy, UiHelper.NeutralColor);
        UiGridHelper.DisableMnemonicsRecursive(this);
    }

    private void frmDongHoNuocDialog_Load(object? sender, EventArgs e)
    {
        NapDanhSachKhachHang();

        if (_editingDH == null)
        {
            Text = "Gắn mới Đồng hồ nước";
            lblDialogTitle.Text = "GẮN ĐỒNG HỒ NƯỚC MỚI";
            lblDialogSub.Text = "Khai báo số Seri, số chữ số bộ đếm và chỉ số khởi tạo cho khách hàng";
            btnLuu.Text = "💾 Gắn đồng hồ mới";

            cboKhachHang.Enabled = cboKhachHang.Items.Count > 0;
            if (cboKhachHang.Items.Count > 0)
            {
                cboKhachHang.SelectedIndex = 0;
                btnLuu.Enabled = true;
                lblGhiChuTrangThai.Text = "● Chỉ hiển thị khách hàng mới chưa gắn đồng hồ (Trạng thái gắn mới: Đang dùng)";
                lblGhiChuTrangThai.ForeColor = UiHelper.SuccessColor;
            }
            else
            {
                btnLuu.Enabled = false;
                lblGhiChuTrangThai.Text = "⚠ Hiện chưa có hồ sơ khách hàng mới nào đang chờ gắn đồng hồ nước.";
                lblGhiChuTrangThai.ForeColor = UiHelper.WarningColor;
            }

            cboSoChuSo.SelectedItem = "5";
            nudChiSoKhoiTao.Value = 0;
            dtpNgayLapDat.Value = DateTime.Today;

            UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
            CenterToParent();
            txtSoSeri.Focus();
        }
        else
        {
            bool laDaThay = _editingDH.TrangThai == AppConstants.TrangThaiDongHo.DaThay;

            Text = $"Cập nhật Đồng hồ #{_editingDH.MaDongHo} ({_editingDH.SoSeri})";
            lblDialogTitle.Text = $"ĐỒNG HỒ #{_editingDH.MaDongHo} — {_editingDH.SoSeri}";
            lblDialogSub.Text = laDaThay
                ? "Đồng hồ này đã được thay thế (chỉ xem lịch sử kỹ thuật)"
                : "Chỉnh sửa thông tin kỹ thuật đồng hồ nước của khách hàng";

            cboKhachHang.SelectedValue = _editingDH.MaKH;
            cboKhachHang.Enabled = false;

            txtSoSeri.Text = _editingDH.SoSeri;
            txtSoSeri.ReadOnly = laDaThay;
            cboSoChuSo.SelectedItem = _editingDH.SoChuSoBoDem.ToString();
            cboSoChuSo.Enabled = !laDaThay;
            nudChiSoKhoiTao.Value = Math.Clamp(_editingDH.ChiSoKhoiTao, 0, 999999);
            nudChiSoKhoiTao.Enabled = !laDaThay;
            dtpNgayLapDat.Value = _editingDH.NgayLapDat;
            dtpNgayLapDat.Enabled = !laDaThay;

            btnLuu.Text = "💾 Lưu cập nhật";
            btnLuu.Visible = !laDaThay;

            lblGhiChuTrangThai.Text = laDaThay
                ? "🔒 Đồng hồ đã thay thế (DaThay) — Không thể sửa thông số."
                : $"● Trạng thái hiện tại: {_editingDH.TenTrangThai}";
            lblGhiChuTrangThai.ForeColor = _editingDH.TrangThai switch
            {
                AppConstants.TrangThaiDongHo.DangDung => UiHelper.SuccessColor,
                AppConstants.TrangThaiDongHo.Hong => UiHelper.DangerColor,
                _ => UiHelper.NeutralColor
            };

            UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
            CenterToParent();
            txtSoSeri.Focus();
        }
    }

    private void NapDanhSachKhachHang()
    {
        List<SelectItem> khItems;
        if (_editingDH == null)
        {
            List<KhachHangDTO> dsChoGanMoi = _dongHoBll.LayDanhSachKhachHangChoGanDongHoMoi();
            khItems = dsChoGanMoi
                .Select(k => new SelectItem(
                    k.MaKH,
                    $"{k.MaKH} - {k.HoTen} ({k.MaTuyen} • {k.DiaChi}) [Chờ lắp ĐH]"))
                .ToList();

            UiGridHelper.BindSearchableComboBox(
                cboKhachHang,
                khItems,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text));
        }
        else
        {
            List<KhachHangDTO> dsKH = _khachHangBll.LayDanhSach();
            khItems = dsKH
                .Where(k => string.Equals(k.MaKH, _editingDH.MaKH, StringComparison.OrdinalIgnoreCase))
                .Select(k => new SelectItem(k.MaKH, $"{k.MaKH} - {k.HoTen} ({k.MaTuyen})"))
                .ToList();

            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.DataSource = khItems;
            cboKhachHang.ValueMember = nameof(SelectItem.Value);
            cboKhachHang.DisplayMember = nameof(SelectItem.Text);
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        try
        {
            int soChuSo = int.TryParse(cboSoChuSo.SelectedItem?.ToString(), out int s) ? s : 5;
            var dto = new DongHoNuocDTO
            {
                MaDongHo = _editingDH?.MaDongHo ?? 0,
                MaKH = _editingDH?.MaKH ?? (cboKhachHang.SelectedValue?.ToString() ?? string.Empty),
                SoSeri = txtSoSeri.Text.Trim().ToUpperInvariant(),
                SoChuSoBoDem = soChuSo,
                ChiSoKhoiTao = (int)nudChiSoKhoiTao.Value,
                NgayLapDat = dtpNgayLapDat.Value.Date
            };

            if (_editingDH == null)
            {
                _dongHoBll.GanDongHoMoiChoKhachHang(dto);
                UiHelper.ShowInfo($"Đã gắn đồng hồ '{dto.SoSeri}' cho khách hàng '{dto.MaKH}' thành công!");
            }
            else
            {
                _dongHoBll.CapNhatThongTinDongHo(dto);
                UiHelper.ShowInfo($"Đã cập nhật thông tin đồng hồ '{dto.SoSeri}' thành công!");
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
