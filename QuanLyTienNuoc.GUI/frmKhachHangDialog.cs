using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại Modal Thêm mới / Cập nhật Khách hàng xếp dọc 1 cột:
/// - Giữ quy tắc chỉ bật Số hộ dùng chung khi chọn nhóm SinhHoat
/// - Giữ cảnh báo công nợ chưa thu UC-06 khi chuyển sang Ngừng cấp nước (TrangThai = false)
/// </summary>
public partial class frmKhachHangDialog : Form
{
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly TuyenDocBLL _tuyenDocBll = new();
    private readonly KhachHangDTO? _editingKH;

    private sealed record SelectItem(string Value, string Text);

    public frmKhachHangDialog(KhachHangDTO? editingKH = null)
    {
        _editingKH = editingKH;
        InitializeComponent();

        UiHelper.StyleButton(btnLuu, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnHuy, UiHelper.NeutralColor);
        UiGridHelper.DisableMnemonicsRecursive(this);
    }

    private void frmKhachHangDialog_Load(object? sender, EventArgs e)
    {
        NapDanhMuc();

        if (_editingKH == null)
        {
            Text = "Thêm mới Khách hàng dùng nước";
            lblDialogTitle.Text = "THÊM HỒ SƠ KHÁCH HÀNG MỚI";
            lblDialogSub.Text = "Khai báo thông tin hộ dùng nước, nhóm đối tượng áp giá và tuyến đọc";

            try
            {
                txtMaKH.Text = _khachHangBll.GoiYMaKhachHangMoi();
            }
            catch
            {
                txtMaKH.Clear();
            }

            cboNhomDoiTuong.SelectedValue = AppConstants.NhomDoiTuong.SinhHoat;
            nudSoHoDungChung.Value = 1;
            CapNhatTrangThaiO_SoHoDungChung();

            if (cboMaTuyen.Items.Count > 0) cboMaTuyen.SelectedIndex = 0;
            dtpNgayDangKy.Value = DateTime.Today;
            chkTrangThai.Checked = true;

            UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
            CenterToParent();
            txtHoTen.Focus();
        }
        else
        {
            Text = $"Cập nhật Khách hàng {_editingKH.MaKH}";
            lblDialogTitle.Text = $"CẬP NHẬT KHÁCH HÀNG — {_editingKH.MaKH}";
            lblDialogSub.Text = "Chỉnh sửa thông tin liên hệ, nhóm đối tượng, số hộ dùng chung hoặc tuyến đọc";

            txtMaKH.Text = _editingKH.MaKH;
            txtMaKH.ReadOnly = true;
            txtMaKH.BackColor = Color.FromArgb(226, 232, 240);

            txtHoTen.Text = _editingKH.HoTen;
            txtDiaChi.Text = _editingKH.DiaChi;
            txtSoDienThoai.Text = _editingKH.SoDienThoai ?? string.Empty;
            txtCCCD.Text = _editingKH.CCCD_MST ?? string.Empty;

            cboNhomDoiTuong.SelectedValue = _editingKH.NhomDoiTuong;
            CapNhatTrangThaiO_SoHoDungChung();
            nudSoHoDungChung.Value = Math.Clamp(_editingKH.SoHoDungChung, 1, 100);

            cboMaTuyen.SelectedValue = _editingKH.MaTuyen;
            dtpNgayDangKy.Value = _editingKH.NgayDangKy;
            chkTrangThai.Checked = _editingKH.TrangThai;

            UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
            CenterToParent();
            txtHoTen.Focus();
        }
    }

    private void NapDanhMuc()
    {
        cboNhomDoiTuong.DataSource = new List<SelectItem>
        {
            new(AppConstants.NhomDoiTuong.SinhHoat, "Sinh hoạt hộ dân"),
            new(AppConstants.NhomDoiTuong.HanhChinh, "Hành chính sự nghiệp"),
            new(AppConstants.NhomDoiTuong.SanXuat, "Sản xuất vật chất"),
            new(AppConstants.NhomDoiTuong.KinhDoanh, "Kinh doanh dịch vụ")
        };
        cboNhomDoiTuong.ValueMember = nameof(SelectItem.Value);
        cboNhomDoiTuong.DisplayMember = nameof(SelectItem.Text);

        List<TuyenDocDTO> dsTuyen = _tuyenDocBll.LayDanhSach();
        var tuyenItems = dsTuyen
            .Where(t => t.TrangThai || string.Equals(t.MaTuyen, _editingKH?.MaTuyen, StringComparison.OrdinalIgnoreCase))
            .Select(t => new SelectItem(t.MaTuyen, $"{t.MaTuyen} - {t.TenTuyen}{(t.TrangThai ? "" : " [Ngừng HĐ]")}"))
            .ToList();
        UiGridHelper.BindSearchableComboBox(
            cboMaTuyen,
            tuyenItems,
            nameof(SelectItem.Value),
            nameof(SelectItem.Text),
            _editingKH?.MaTuyen);
    }

    private void CapNhatTrangThaiO_SoHoDungChung()
    {
        string nhom = cboNhomDoiTuong.SelectedValue?.ToString() ?? AppConstants.NhomDoiTuong.SinhHoat;
        bool laSinhHoat = string.Equals(nhom, AppConstants.NhomDoiTuong.SinhHoat, StringComparison.OrdinalIgnoreCase);

        if (!laSinhHoat)
        {
            nudSoHoDungChung.Value = 1;
            nudSoHoDungChung.Enabled = false;
        }
        else
        {
            nudSoHoDungChung.Enabled = true;
        }
    }

    private void cboNhomDoiTuong_SelectedIndexChanged(object? sender, EventArgs e)
    {
        CapNhatTrangThaiO_SoHoDungChung();
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        try
        {
            var kh = new KhachHangDTO
            {
                MaKH = _editingKH?.MaKH ?? txtMaKH.Text.Trim().ToUpperInvariant(),
                HoTen = txtHoTen.Text,
                DiaChi = txtDiaChi.Text,
                SoDienThoai = txtSoDienThoai.Text,
                CCCD_MST = txtCCCD.Text,
                NhomDoiTuong = cboNhomDoiTuong.SelectedValue?.ToString() ?? AppConstants.NhomDoiTuong.SinhHoat,
                SoHoDungChung = (int)nudSoHoDungChung.Value,
                MaTuyen = cboMaTuyen.SelectedValue?.ToString() ?? string.Empty,
                NgayDangKy = dtpNgayDangKy.Value.Date,
                TrangThai = chkTrangThai.Checked
            };

            if (_editingKH == null)
            {
                _khachHangBll.ThemKhachHang(kh);
                UiHelper.ShowInfo(
                    $"Đã đăng ký khách hàng mới '{kh.MaKH} - {kh.HoTen}' thành công!\r\n" +
                    "Tiếp theo, hồ sơ được chuyển sang Bộ phận Nghiệp vụ để lắp đặt & gắn đồng hồ nước.");
            }
            else
            {
                // UC-06: Khi chuyển KhachHang.TrangThai = 0 (Ngừng cấp nước), kiểm tra nếu còn hóa đơn ChuaThu
                if (_editingKH.TrangThai && !kh.TrangThai)
                {
                    var (soHDChuaThu, tongNo) = _khachHangBll.KiemTraCongNoChuaThu(kh.MaKH);
                    if (soHDChuaThu > 0)
                    {
                        DialogResult ans = MessageBox.Show(
                            $"⚠ CẢNH BÁO CÔNG NỢ CHƯA THU (UC-06):\r\n\r\n" +
                            $"Khách hàng '{kh.MaKH} - {kh.HoTen}' hiện vẫn còn {soHDChuaThu} hóa đơn CHƯA THU với tổng số tiền nợ là {tongNo:N0} VNĐ!\r\n\r\n" +
                            "Bạn có chắc chắn vẫn muốn chuyển khách hàng này sang trạng thái Ngừng cấp nước (Khóa) không?",
                            "Cảnh báo khách hàng còn hóa đơn chưa thu",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (ans != DialogResult.Yes)
                            return;
                    }
                }

                _khachHangBll.CapNhatKhachHang(kh);
                UiHelper.ShowInfo($"Đã lưu cập nhật hồ sơ khách hàng '{kh.MaKH}' thành công!");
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
