using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Khách hàng dùng nước chuẩn Nhóm A:
/// - Thanh công cụ 2 tầng chống tràn ở mọi độ phân giải DPI
/// - Bảng 9 cột rộng 100% chiều ngang + Status Badge + Phân trang + Sắp xếp + Xuất Excel CSV UTF-8 BOM
/// - Hộp thoại Modal frmKhachHangDialog xếp dọc, giữ nguyên cảnh báo công nợ UC-06 và quy tắc Số hộ dùng chung
/// </summary>
public partial class frmKhachHang : Form
{
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly TuyenDocBLL _tuyenDocBll = new();
    private List<KhachHangDTO> _fullFilteredList = new();
    private string _sortProperty = nameof(KhachHangDTO.MaKH);
    private bool _sortAscending = true;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmKhachHang()
    {
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvKhachHang, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnThemMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnSua, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnLichSuKH, Color.FromArgb(2, 132, 199));
        UiHelper.StyleButton(btnKhoaMo, UiHelper.WarningColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTimKiem, () => TaiDanhSach(resetPage: true), () => _isBinding);

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvKhachHang.AutoGenerateColumns = false;
        dgvKhachHang.Columns.Clear();

        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 62,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.HoTen),
            HeaderText = "Họ tên / Đơn vị",
            FillWeight = 140
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.DiaChi),
            HeaderText = "Địa chỉ lắp đặt",
            FillWeight = 165
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.SoDienThoai),
            HeaderText = "Điện thoại",
            FillWeight = 85
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.TenNhomDoiTuong),
            HeaderText = "Nhóm đối tượng",
            FillWeight = 115
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.SoHoDungChung),
            HeaderText = "Số hộ",
            FillWeight = 52
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.MaTuyen),
            HeaderText = "Khu vực",
            FillWeight = 62
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.SoSeriDongHoDangDung),
            HeaderText = "Đồng hồ đang dùng",
            FillWeight = 95
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 100
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvKhachHang,
            allowSort: true,
            nameof(KhachHangDTO.SoHoDungChung));
        UiGridHelper.AttachStatusBadgePainting(dgvKhachHang, nameof(KhachHangDTO.TenTrangThai));
    }

    private void frmKhachHang_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKinhDoanh && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Bộ phận Kinh doanh hoặc Quản trị viên mới có quyền Quản lý Khách hàng.");
            Enabled = false;
            return;
        }

        NapDanhSachComboBox();
        TaiDanhSach(resetPage: true);
    }

    private void NapDanhSachComboBox()
    {
        _isBinding = true;
        try
        {
            var locNhom = new List<SelectItem>
            {
                new("", "-- Tất cả nhóm --"),
                new(AppConstants.NhomDoiTuong.SinhHoat, "Sinh hoạt hộ dân"),
                new(AppConstants.NhomDoiTuong.HanhChinh, "Hành chính sự nghiệp"),
                new(AppConstants.NhomDoiTuong.SanXuat, "Sản xuất vật chất"),
                new(AppConstants.NhomDoiTuong.KinhDoanh, "Kinh doanh dịch vụ")
            };
            cboLocNhom.DataSource = locNhom;
            cboLocNhom.ValueMember = nameof(SelectItem.Value);
            cboLocNhom.DisplayMember = nameof(SelectItem.Text);

            List<TuyenDocDTO> dsTuyen = _tuyenDocBll.LayDanhSach();
            var locTuyen = new List<SelectItem> { new("", "-- Tất cả khu vực --") };
            locTuyen.AddRange(dsTuyen.Select(t => new SelectItem(t.MaTuyen, $"{t.MaTuyen} - {t.TenTuyen}")));
            UiGridHelper.BindSearchableComboBox(
                cboLocTuyen,
                locTuyen,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text));

            cboLocTrangThai.DataSource = new List<SelectItem>
            {
                new("", "-- Tất cả --"),
                new("1", "Đang cấp nước"),
                new("0", "Đã khóa")
            };
            cboLocTrangThai.ValueMember = nameof(SelectItem.Value);
            cboLocTrangThai.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDanhSach(bool resetPage = false, string? keepSelectedMaKH = null)
    {
        try
        {
            string? maTuyen = cboLocTuyen.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maTuyen)) maTuyen = null;

            string? nhom = cboLocNhom.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(nhom)) nhom = null;

            string? st = cboLocTrangThai.SelectedValue?.ToString();
            bool? trangThai = st switch
            {
                "1" => true,
                "0" => false,
                _ => null
            };

            List<KhachHangDTO> raw = _khachHangBll.LayDanhSach(txtTimKiem.Text, maTuyen, nhom, trangThai);
            _fullFilteredList = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);
            HienThiTrangHienTai(resetPage, keepSelectedMaKH);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải danh sách khách hàng: {ex.Message}");
        }
    }

    private void HienThiTrangHienTai(bool resetPage = false, string? keepSelectedMaKH = null)
    {
        _isBinding = true;
        List<KhachHangDTO> pageItems = pagination.ApplyPaging(_fullFilteredList, resetPage);
        dgvKhachHang.DataSource = pageItems;
        UiGridHelper.ApplySortGlyphs(dgvKhachHang, _sortProperty, _sortAscending);

        if (pageItems.Count > 0)
        {
            int targetIdx = 0;
            if (!string.IsNullOrWhiteSpace(keepSelectedMaKH))
            {
                int found = pageItems.FindIndex(x => string.Equals(x.MaKH, keepSelectedMaKH, StringComparison.OrdinalIgnoreCase));
                if (found >= 0) targetIdx = found;
            }
            UiGridHelper.SelectRowSafe(dgvKhachHang, targetIdx);
        }

        _isBinding = false;
        CapNhatTrangThaiNutHanhDong();
    }

    private void CapNhatTrangThaiNutHanhDong()
    {
        KhachHangDTO? kh = UiGridHelper.GetSelectedItem<KhachHangDTO>(dgvKhachHang);
        if (kh != null)
        {
            btnSua.Enabled = true;
            btnLichSuKH.Enabled = true;
            btnKhoaMo.Enabled = true;
            btnKhoaMo.Text = kh.TrangThai ? "🔒 Ngừng cấp nước" : "🔓 Mở cấp nước lại";
        }
        else
        {
            btnSua.Enabled = false;
            btnLichSuKH.Enabled = false;
            btnKhoaMo.Enabled = false;
            btnKhoaMo.Text = "🔒 Ngừng cấp nước";
        }
        flpActionsRight.PerformLayout();
        pnlActionRow.PerformLayout();
    }

    private void dgvKhachHang_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            CapNhatTrangThaiNutHanhDong();
    }

    private void dgvKhachHang_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            MoHopThoaiSua();
    }

    private void dgvKhachHang_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvKhachHang.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        string? curMa = UiGridHelper.GetSelectedItem<KhachHangDTO>(dgvKhachHang)?.MaKH;
        _fullFilteredList = UiGridHelper.SortListByProperty(_fullFilteredList, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false, keepSelectedMaKH: curMa);
    }

    private void pagination_PageChanged(object? sender, EventArgs e) => HienThiTrangHienTai(resetPage: false);

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && !UiGridHelper.ShouldIgnoreComboChange(sender) && IsHandleCreated)
            TaiDanhSach(resetPage: true);
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiDanhSach(resetPage: true);
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSach(resetPage: true);

    private void btnTaiLai_Click(object? sender, EventArgs e)
    {
        _isBinding = true;
        txtTimKiem.Clear();
        _sortProperty = nameof(KhachHangDTO.MaKH);
        _sortAscending = true;
        _isBinding = false;
        NapDanhSachComboBox();
        TaiDanhSach(resetPage: true);
    }

    private void btnThemMoi_Click(object? sender, EventArgs e)
    {
        using var dlg = new frmKhachHangDialog(editingKH: null);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false);
        }
    }

    private void btnSua_Click(object? sender, EventArgs e) => MoHopThoaiSua();

    private void btnLichSuKH_Click(object? sender, EventArgs e)
    {
        KhachHangDTO? kh = UiGridHelper.GetSelectedItem<KhachHangDTO>(dgvKhachHang);
        if (kh == null)
        {
            UiHelper.ShowWarning("Vui lòng chọn một khách hàng trên bảng để tra cứu hồ sơ & lịch sử tiêu thụ.");
            return;
        }

        using var dlg = new frmLichSuKhachHangDialog(kh);
        dlg.ShowDialog(this);
    }

    private void MoHopThoaiSua()
    {
        KhachHangDTO? kh = UiGridHelper.GetSelectedItem<KhachHangDTO>(dgvKhachHang);
        if (kh == null)
        {
            UiHelper.ShowWarning("Vui lòng chọn một khách hàng trên bảng để sửa hồ sơ.");
            return;
        }

        using var dlg = new frmKhachHangDialog(editingKH: kh);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false, keepSelectedMaKH: kh.MaKH);
        }
    }

    private void btnKhoaMo_Click(object? sender, EventArgs e)
    {
        KhachHangDTO? kh = UiGridHelper.GetSelectedItem<KhachHangDTO>(dgvKhachHang);
        if (kh == null) return;

        bool moi = !kh.TrangThai;

        // UC-06: Khi chuyển sang Ngừng cấp nước (TrangThai = 0) kiểm tra công nợ ChuaThu
        if (!moi)
        {
            if (!XacNhanNgungCapNuocKhiConNo(kh.MaKH, kh.HoTen))
                return;
        }
        else
        {
            if (!UiHelper.Confirm($"Bạn có chắc chắn muốn MỞ CẤP NƯỚC LẠI đối với khách hàng '{kh.MaKH} - {kh.HoTen}'?"))
                return;
        }

        try
        {
            _khachHangBll.DoiTrangThaiKhoa(kh.MaKH, moi);
            UiHelper.ShowInfo($"Đã cập nhật trạng thái khách hàng '{kh.MaKH}'.");
            TaiDanhSach(resetPage: false, keepSelectedMaKH: kh.MaKH);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private bool XacNhanNgungCapNuocKhiConNo(string maKH, string hoTen)
    {
        var (soHDChuaThu, tongNo) = _khachHangBll.KiemTraCongNoChuaThu(maKH);
        if (soHDChuaThu > 0)
        {
            return MessageBox.Show(
                $"⚠ CẢNH BÁO CÔNG NỢ CHƯA THU (UC-06):\r\n\r\n" +
                $"Khách hàng '{maKH} - {hoTen}' hiện vẫn còn {soHDChuaThu} hóa đơn CHƯA THU với tổng số tiền nợ là {tongNo:N0} VNĐ!\r\n\r\n" +
                "Bạn có chắc chắn vẫn muốn chuyển khách hàng này sang trạng thái Ngừng cấp nước (Khóa) không?",
                "Cảnh báo khách hàng còn hóa đơn chưa thu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        return UiHelper.Confirm($"Bạn có chắc chắn muốn KHÓA NGỪNG CẤP NƯỚC đối với khách hàng '{maKH} - {hoTen}'?");
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredList, dgvKhachHang, "DanhSachKhachHang");
    }

    private void frmKhachHang_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDanhSach(resetPage: false);
        }
        else if ((e.Control && e.KeyCode == Keys.F) || e.KeyCode == Keys.F3)
        {
            e.SuppressKeyPress = true;
            txtTimKiem.Focus();
            txtTimKiem.SelectAll();
        }
        else if (e.Control && e.KeyCode == Keys.N)
        {
            e.SuppressKeyPress = true;
            btnThemMoi_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
    }
}
