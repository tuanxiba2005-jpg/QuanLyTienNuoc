using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại Modal Thêm mới / Cập nhật Tuyến đọc xếp dọc 1 cột (giữ nguyên ràng buộc UC-03 khi ngừng hoạt động)
/// </summary>
public partial class frmTuyenDocDialog : Form
{
    private readonly TuyenDocBLL _tuyenDocBll = new();
    private readonly TuyenDocDTO? _editingTuyen;

    private sealed record NhanVienItem(int MaND, string DisplayText);

    public frmTuyenDocDialog(TuyenDocDTO? editingTuyen = null)
    {
        _editingTuyen = editingTuyen;
        InitializeComponent();

        UiHelper.StyleButton(btnLuu, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnHuy, UiHelper.NeutralColor);
        UiGridHelper.DisableMnemonicsRecursive(this);
    }

    private void frmTuyenDocDialog_Load(object? sender, EventArgs e)
    {
        NapDanhSachNhanVien();

        if (_editingTuyen == null)
        {
            Text = "Thêm mới Khu vực cấp nước";
            lblDialogTitle.Text = "THÊM KHU VỰC CẤP NƯỚC MỚI";
            lblDialogSub.Text = "Khai báo mã khu vực, địa bàn hành chính và phân công nhân viên ghi chỉ số";

            cboNVPhuTrach.SelectedIndex = 0;
            chkTrangThai.Checked = true;
            UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
            CenterToParent();
            txtMaTuyen.Focus();
        }
        else
        {
            Text = $"Cập nhật Khu vực {_editingTuyen.MaTuyen}";
            lblDialogTitle.Text = $"CẬP NHẬT KHU VỰC — {_editingTuyen.MaTuyen}";
            lblDialogSub.Text = "Chỉnh sửa thông tin địa bàn hoặc đổi nhân viên phụ trách ghi chỉ số";

            txtMaTuyen.Text = _editingTuyen.MaTuyen;
            txtMaTuyen.ReadOnly = true;
            txtMaTuyen.BackColor = Color.FromArgb(226, 232, 240);

            txtTenTuyen.Text = _editingTuyen.TenTuyen;
            txtKhuVuc.Text = _editingTuyen.KhuVuc ?? string.Empty;
            cboNVPhuTrach.SelectedValue = _editingTuyen.MaNVPhuTrach ?? 0;
            if (cboNVPhuTrach.SelectedIndex < 0)
                cboNVPhuTrach.SelectedIndex = 0;

            chkTrangThai.Checked = _editingTuyen.TrangThai;

            UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
            CenterToParent();
            txtTenTuyen.Focus();
        }
    }

    private void NapDanhSachNhanVien()
    {
        List<NguoiDungDTO> dsGhiSo = _tuyenDocBll.LayDanhSachNhanVienGhiChiSo(chiLayDangHoatDong: false);
        var nvItems = new List<NhanVienItem> { new(0, "-- Chưa phân công --") };

        foreach (var nv in dsGhiSo)
        {
            if (nv.TrangThai || (_editingTuyen?.MaNVPhuTrach == nv.MaND))
            {
                string suffix = nv.TrangThai ? string.Empty : " [Đã khóa]";
                nvItems.Add(new NhanVienItem(nv.MaND, $"{nv.HoTen} ({nv.TenDangNhap}){suffix}"));
            }
        }

        UiGridHelper.BindSearchableComboBox(
            cboNVPhuTrach,
            nvItems,
            nameof(NhanVienItem.MaND),
            nameof(NhanVienItem.DisplayText),
            _editingTuyen?.MaNVPhuTrach ?? 0);
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        try
        {
            int? maNV = cboNVPhuTrach.SelectedValue is int id && id > 0 ? id : null;
            var dto = new TuyenDocDTO
            {
                MaTuyen = _editingTuyen?.MaTuyen ?? txtMaTuyen.Text.Trim().ToUpperInvariant(),
                TenTuyen = txtTenTuyen.Text,
                KhuVuc = txtKhuVuc.Text,
                MaNVPhuTrach = maNV,
                TrangThai = chkTrangThai.Checked
            };

            if (_editingTuyen == null)
            {
                _tuyenDocBll.ThemTuyenDoc(dto);
                UiHelper.ShowInfo($"Đã thêm mới khu vực '{dto.MaTuyen} - {dto.TenTuyen}' thành công!");
            }
            else
            {
                // UC-03 được kiểm tra chặt trong TuyenDocBLL.CapNhatTuyenDoc khi chuyển sang Ngừng hoạt động
                _tuyenDocBll.CapNhatTuyenDoc(dto);
                UiHelper.ShowInfo($"Đã cập nhật khu vực '{dto.MaTuyen}' thành công!");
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
