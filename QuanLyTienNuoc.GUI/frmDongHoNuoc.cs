using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Đồng hồ nước chuẩn Nhóm A:
/// - Thanh công cụ 2 tầng chống tràn + Bảng rộng 100% chiều ngang
/// - Tích hợp Status Badge, Phân trang, Sắp xếp, Xuất Excel CSV UTF-8 BOM
/// - Gắn mới/Sửa qua frmDongHoNuocDialog và mở nhanh biên bản thay thế qua frmThayDongHoDialog
/// </summary>
public partial class frmDongHoNuoc : Form
{
    private readonly DongHoNuocBLL _dongHoBll = new();
    private readonly KhachHangBLL _khachHangBll = new();
    private List<DongHoNuocDTO> _fullFilteredList = new();
    private string _sortProperty = nameof(DongHoNuocDTO.MaDongHo);
    private bool _sortAscending = false;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmDongHoNuoc()
    {
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvDongHo, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnGanMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnSua, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnBaoHong, UiHelper.DangerColor);
        UiHelper.StyleButton(btnMoThayDongHo, Color.FromArgb(30, 58, 138));
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTimKiem, () => TaiDanhSach(resetPage: true), () => _isBinding);

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvDongHo.AutoGenerateColumns = false;
        dgvDongHo.Columns.Clear();

        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.MaDongHo),
            HeaderText = "Mã ĐH",
            FillWeight = 55
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.SoSeri),
            HeaderText = "Số Seri đồng hồ",
            FillWeight = 110,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 72
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.TenKhachHang),
            HeaderText = "Tên khách hàng",
            FillWeight = 175
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.SoChuSoBoDem),
            HeaderText = "Bộ đếm (số)",
            FillWeight = 72
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.ChiSoKhoiTao),
            HeaderText = "Chỉ số đầu (m³)",
            FillWeight = 85,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.NgayLapDat),
            HeaderText = "Ngày lắp đặt",
            FillWeight = 90,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 105
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvDongHo,
            allowSort: true,
            nameof(DongHoNuocDTO.MaDongHo),
            nameof(DongHoNuocDTO.SoChuSoBoDem),
            nameof(DongHoNuocDTO.ChiSoKhoiTao));
        UiGridHelper.AttachStatusBadgePainting(dgvDongHo, nameof(DongHoNuocDTO.TenTrangThai));
    }

    private void frmDongHoNuoc_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsNghiepVu && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Bộ phận Nghiệp vụ hoặc Quản trị viên mới có quyền Quản lý Đồng hồ nước.");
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
            List<KhachHangDTO> dsKH = _khachHangBll.LayDanhSach();
            var locKH = new List<SelectItem> { new("", "-- Tất cả khách hàng --") };
            locKH.AddRange(dsKH.Select(k => new SelectItem(k.MaKH, $"{k.MaKH} - {k.HoTen}")));
            UiGridHelper.BindSearchableComboBox(
                cboLocKH,
                locKH,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text));

            cboLocTrangThai.DataSource = new List<SelectItem>
            {
                new("", "-- Tất cả --"),
                new(AppConstants.TrangThaiDongHo.DangDung, "Đang dùng"),
                new(AppConstants.TrangThaiDongHo.Hong, "Bị hỏng"),
                new(AppConstants.TrangThaiDongHo.DaThay, "Đã thay thế")
            };
            cboLocTrangThai.ValueMember = nameof(SelectItem.Value);
            cboLocTrangThai.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDanhSach(bool resetPage = false, int? keepSelectedMaDH = null)
    {
        try
        {
            string? maKH = cboLocKH.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKH)) maKH = null;

            string? tt = cboLocTrangThai.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(tt)) tt = null;

            List<DongHoNuocDTO> raw = _dongHoBll.LayDanhSach(txtTimKiem.Text, maKH, tt);
            _fullFilteredList = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);
            HienThiTrangHienTai(resetPage, keepSelectedMaDH);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải danh sách đồng hồ: {ex.Message}");
        }
    }

    private void HienThiTrangHienTai(bool resetPage = false, int? keepSelectedMaDH = null)
    {
        _isBinding = true;
        List<DongHoNuocDTO> pageItems = pagination.ApplyPaging(_fullFilteredList, resetPage);
        dgvDongHo.DataSource = pageItems;
        UiGridHelper.ApplySortGlyphs(dgvDongHo, _sortProperty, _sortAscending);

        if (pageItems.Count > 0)
        {
            int targetIdx = 0;
            if (keepSelectedMaDH.HasValue)
            {
                int found = pageItems.FindIndex(x => x.MaDongHo == keepSelectedMaDH.Value);
                if (found >= 0) targetIdx = found;
            }
            UiGridHelper.SelectRowSafe(dgvDongHo, targetIdx);
        }

        _isBinding = false;
        CapNhatTrangThaiNutHanhDong();
    }

    private void CapNhatTrangThaiNutHanhDong()
    {
        DongHoNuocDTO? dh = UiGridHelper.GetSelectedItem<DongHoNuocDTO>(dgvDongHo);
        if (dh != null)
        {
            bool laDaThay = dh.TrangThai == AppConstants.TrangThaiDongHo.DaThay;
            btnSua.Enabled = !laDaThay;
            btnBaoHong.Enabled = !laDaThay;
            btnMoThayDongHo.Enabled = !laDaThay;

            if (dh.TrangThai == AppConstants.TrangThaiDongHo.Hong)
            {
                btnBaoHong.Text = "↺ Khôi phục Đang dùng";
                btnBaoHong.BackColor = UiHelper.SuccessColor;
            }
            else
            {
                btnBaoHong.Text = "⚠ Báo hỏng";
                btnBaoHong.BackColor = UiHelper.DangerColor;
            }
        }
        else
        {
            btnSua.Enabled = false;
            btnBaoHong.Enabled = false;
            btnBaoHong.Text = "⚠ Báo hỏng";
            btnBaoHong.BackColor = UiHelper.DangerColor;
            btnMoThayDongHo.Enabled = true;
        }

        flpActionsRight.PerformLayout();
        pnlActionRow.PerformLayout();
    }

    private void dgvDongHo_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            CapNhatTrangThaiNutHanhDong();
    }

    private void dgvDongHo_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DongHoNuocDTO? dh = UiGridHelper.GetSelectedItem<DongHoNuocDTO>(dgvDongHo);
        if (dh == null) return;

        using var dlg = new frmDongHoNuocDialog(editingDH: dh);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false, keepSelectedMaDH: dh.MaDongHo);
        }
    }

    private void dgvDongHo_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvDongHo.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        int? curId = UiGridHelper.GetSelectedItem<DongHoNuocDTO>(dgvDongHo)?.MaDongHo;
        _fullFilteredList = UiGridHelper.SortListByProperty(_fullFilteredList, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false, keepSelectedMaDH: curId);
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
        _sortProperty = nameof(DongHoNuocDTO.MaDongHo);
        _sortAscending = false;
        _isBinding = false;
        NapDanhSachComboBox();
        TaiDanhSach(resetPage: true);
    }

    private void btnGanMoi_Click(object? sender, EventArgs e)
    {
        List<KhachHangDTO> dsChoLap = _dongHoBll.LayDanhSachKhachHangChoGanDongHoMoi();
        if (dsChoLap.Count == 0)
        {
            UiHelper.ShowInfo(
                "Hiện tại tất cả khách hàng đang hoạt động trên hệ thống đều đã được gắn đồng hồ nước!\r\n\r\n" +
                "• Chức năng '+ Gắn đồng hồ mới' chỉ hiển thị hồ sơ khách hàng mới do Bộ phận Kinh doanh đăng ký chưa lắp đồng hồ.\r\n" +
                "• Nếu khách hàng cần đổi đồng hồ cũ/hỏng sang đồng hồ mới, vui lòng sử dụng chức năng '🔄 Thay đồng hồ'.");
            return;
        }

        using var dlg = new frmDongHoNuocDialog(editingDH: null);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            NapDanhSachComboBox();
            TaiDanhSach(resetPage: false);
        }
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        DongHoNuocDTO? dh = UiGridHelper.GetSelectedItem<DongHoNuocDTO>(dgvDongHo);
        if (dh == null)
        {
            UiHelper.ShowWarning("Vui lòng chọn một đồng hồ nước trên bảng để chỉnh sửa.");
            return;
        }

        using var dlg = new frmDongHoNuocDialog(editingDH: dh);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false, keepSelectedMaDH: dh.MaDongHo);
        }
    }

    private void btnBaoHong_Click(object? sender, EventArgs e)
    {
        DongHoNuocDTO? dh = UiGridHelper.GetSelectedItem<DongHoNuocDTO>(dgvDongHo);
        if (dh == null) return;

        try
        {
            if (dh.TrangThai == AppConstants.TrangThaiDongHo.DangDung)
            {
                if (!UiHelper.Confirm($"Xác nhận cập nhật đồng hồ '{dh.SoSeri}' (KH: {dh.MaKH} - {dh.TenKhachHang}) sang trạng thái BỊ HỎNG?"))
                    return;

                _dongHoBll.CapNhatTrangThaiHong(dh.MaDongHo);
                UiHelper.ShowInfo(
                    $"Đã đánh dấu đồng hồ '{dh.SoSeri}' là Bị hỏng.\r\n" +
                    "Bạn có thể bấm nút '🔄 Thay đồng hồ' ngay bên cạnh để lập biên bản gắn đồng hồ thay thế.");
            }
            else if (dh.TrangThai == AppConstants.TrangThaiDongHo.Hong)
            {
                if (!UiHelper.Confirm($"Khôi phục đồng hồ '{dh.SoSeri}' trở lại trạng thái Đang dùng?"))
                    return;

                _dongHoBll.KhoiPhucTrangThaiDangDung(dh.MaDongHo);
                UiHelper.ShowInfo($"Đã khôi phục đồng hồ '{dh.SoSeri}' về trạng thái Đang dùng.");
            }

            TaiDanhSach(resetPage: false, keepSelectedMaDH: dh.MaDongHo);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnMoThayDongHo_Click(object? sender, EventArgs e)
    {
        string? maKHChon = UiGridHelper.GetSelectedItem<DongHoNuocDTO>(dgvDongHo)?.MaKH;
        using var dlg = new frmThayDongHoDialog(preselectedMaKH: maKHChon);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            NapDanhSachComboBox();
            TaiDanhSach(resetPage: false);
        }
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredList, dgvDongHo, "DanhSachDongHoNuoc");
    }

    private void frmDongHoNuoc_KeyDown(object? sender, KeyEventArgs e)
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
            btnGanMoi_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
    }
}
