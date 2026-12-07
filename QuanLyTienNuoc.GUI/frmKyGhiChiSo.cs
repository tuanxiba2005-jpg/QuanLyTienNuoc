using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Kỳ ghi chỉ số chuẩn Nhóm A:
/// - Bảng rộng 100% chiều ngang + Status Badge + Phân trang + Sắp xếp + Xuất Excel CSV UTF-8 BOM
/// - Mở kỳ mới / Cập nhật mốc ngày qua hộp thoại Modal frmKyGhiChiSoDialog, giữ nguyên cảnh báo chốt kỳ UC-08
/// </summary>
public partial class frmKyGhiChiSo : Form
{
    private readonly KyGhiChiSoBLL _kyBll = new();
    private List<KyGhiChiSoDTO> _allList = new();
    private List<KyGhiChiSoDTO> _fullFilteredList = new();
    private string _sortProperty = nameof(KyGhiChiSoDTO.MaKy);
    private bool _sortAscending = false;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmKyGhiChiSo()
    {
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvKyGhi, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnMoKyMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnSua, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnChotKy, UiHelper.DangerColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTimKiem, () => ApDungBoLoc(resetPage: true), () => _isBinding);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvKyGhi.AutoGenerateColumns = false;
        dgvKyGhi.Columns.Clear();

        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.MaKy),
            HeaderText = "Mã kỳ",
            FillWeight = 90,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.Thang),
            HeaderText = "Tháng",
            FillWeight = 65
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.Nam),
            HeaderText = "Năm",
            FillWeight = 70
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.NgayBatDau),
            HeaderText = "Ngày bắt đầu kỳ",
            FillWeight = 115,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.NgayKetThuc),
            HeaderText = "Ngày kết thúc kỳ",
            FillWeight = 115,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.HanThanhToan),
            HeaderText = "Hạn thanh toán hóa đơn",
            FillWeight = 120,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.TenTrangThaiKy),
            HeaderText = "Trạng thái sổ",
            FillWeight = 115
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvKyGhi,
            allowSort: true,
            nameof(KyGhiChiSoDTO.Thang),
            nameof(KyGhiChiSoDTO.Nam));
        UiGridHelper.AttachStatusBadgePainting(dgvKyGhi, nameof(KyGhiChiSoDTO.TenTrangThaiKy));
    }

    private void frmKyGhiChiSo_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsNghiepVu && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Bộ phận Nghiệp vụ hoặc Quản trị viên mới có quyền quản lý Kỳ ghi chỉ số.");
            Enabled = false;
            return;
        }

        KhoiTaoBoLoc();
        TaiDanhSach(resetPage: true);
    }

    private void KhoiTaoBoLoc()
    {
        _isBinding = true;
        cboLocTrangThai.DataSource = new List<SelectItem>
        {
            new("", "-- Tất cả --"),
            new(AppConstants.TrangThaiKy.DangMo, "Đang mở"),
            new(AppConstants.TrangThaiKy.DaChot, "Đã chốt")
        };
        cboLocTrangThai.ValueMember = nameof(SelectItem.Value);
        cboLocTrangThai.DisplayMember = nameof(SelectItem.Text);
        _isBinding = false;
    }

    private void CapNhatComboBoxNam()
    {
        string? curNam = cboLocNam.SelectedValue?.ToString();
        _isBinding = true;
        var years = _allList.Select(x => x.Nam).Distinct().OrderByDescending(y => y).ToList();
        var items = new List<SelectItem> { new("", "-- Tất cả năm --") };
        items.AddRange(years.Select(y => new SelectItem(y.ToString(), $"Năm {y}")));
        cboLocNam.DataSource = items;
        cboLocNam.ValueMember = nameof(SelectItem.Value);
        cboLocNam.DisplayMember = nameof(SelectItem.Text);
        if (!string.IsNullOrEmpty(curNam) && items.Any(i => i.Value == curNam))
            cboLocNam.SelectedValue = curNam;
        _isBinding = false;
    }

    private void TaiDanhSach(bool resetPage = false, string? keepSelectedMaKy = null)
    {
        try
        {
            _allList = _kyBll.LayDanhSach();
            CapNhatComboBoxNam();
            ApDungBoLoc(resetPage, keepSelectedMaKy);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải danh sách kỳ ghi số: {ex.Message}");
        }
    }

    private void ApDungBoLoc(bool resetPage = false, string? keepSelectedMaKy = null)
    {
        IEnumerable<KyGhiChiSoDTO> query = _allList;

        string kw = txtTimKiem.Text.Trim();
        if (!string.IsNullOrEmpty(kw))
        {
            string[] tokens = VietnameseSearchHelper.SplitTokens(kw);
            query = query.Where(k => VietnameseSearchHelper.MatchesAllTokens(
                tokens,
                k.MaKy,
                k.Nam.ToString(),
                k.TenTrangThaiKy));
        }

        string? namVal = cboLocNam.SelectedValue?.ToString();
        if (!string.IsNullOrEmpty(namVal) && int.TryParse(namVal, out int nam))
        {
            query = query.Where(k => k.Nam == nam);
        }

        string? ttVal = cboLocTrangThai.SelectedValue?.ToString();
        if (!string.IsNullOrEmpty(ttVal))
        {
            query = query.Where(k => string.Equals(k.TrangThaiKy, ttVal, StringComparison.OrdinalIgnoreCase));
        }

        _fullFilteredList = UiGridHelper.SortListByProperty(query.ToList(), _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage, keepSelectedMaKy);
    }

    private void HienThiTrangHienTai(bool resetPage = false, string? keepSelectedMaKy = null)
    {
        _isBinding = true;
        List<KyGhiChiSoDTO> pageItems = pagination.ApplyPaging(_fullFilteredList, resetPage);
        dgvKyGhi.DataSource = pageItems;
        UiGridHelper.ApplySortGlyphs(dgvKyGhi, _sortProperty, _sortAscending);

        if (pageItems.Count > 0)
        {
            int targetIdx = 0;
            if (!string.IsNullOrWhiteSpace(keepSelectedMaKy))
            {
                int found = pageItems.FindIndex(x => string.Equals(x.MaKy, keepSelectedMaKy, StringComparison.OrdinalIgnoreCase));
                if (found >= 0) targetIdx = found;
            }
            UiGridHelper.SelectRowSafe(dgvKyGhi, targetIdx);
        }

        _isBinding = false;
        CapNhatTrangThaiNutHanhDong();
    }

    private void CapNhatTrangThaiNutHanhDong()
    {
        KyGhiChiSoDTO? ky = UiGridHelper.GetSelectedItem<KyGhiChiSoDTO>(dgvKyGhi);
        if (ky != null)
        {
            bool dangMo = ky.TrangThaiKy == AppConstants.TrangThaiKy.DangMo;
            btnSua.Enabled = dangMo;
            btnChotKy.Enabled = dangMo;
        }
        else
        {
            btnSua.Enabled = false;
            btnChotKy.Enabled = false;
        }
    }

    private void dgvKyGhi_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            CapNhatTrangThaiNutHanhDong();
    }

    private void dgvKyGhi_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        KyGhiChiSoDTO? ky = UiGridHelper.GetSelectedItem<KyGhiChiSoDTO>(dgvKyGhi);
        if (ky == null) return;

        using var dlg = new frmKyGhiChiSoDialog(editingKy: ky);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false, keepSelectedMaKy: ky.MaKy);
        }
    }

    private void dgvKyGhi_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvKyGhi.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        string? curMa = UiGridHelper.GetSelectedItem<KyGhiChiSoDTO>(dgvKyGhi)?.MaKy;
        _fullFilteredList = UiGridHelper.SortListByProperty(_fullFilteredList, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false, keepSelectedMaKy: curMa);
    }

    private void pagination_PageChanged(object? sender, EventArgs e) => HienThiTrangHienTai(resetPage: false);

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            ApDungBoLoc(resetPage: true);
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            ApDungBoLoc(resetPage: true);
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => ApDungBoLoc(resetPage: true);

    private void btnTaiLai_Click(object? sender, EventArgs e)
    {
        _isBinding = true;
        txtTimKiem.Clear();
        if (cboLocNam.Items.Count > 0) cboLocNam.SelectedIndex = 0;
        if (cboLocTrangThai.Items.Count > 0) cboLocTrangThai.SelectedIndex = 0;
        _sortProperty = nameof(KyGhiChiSoDTO.MaKy);
        _sortAscending = false;
        _isBinding = false;
        TaiDanhSach(resetPage: true);
    }

    private void btnMoKyMoi_Click(object? sender, EventArgs e)
    {
        int nextMonth = DateTime.Today.Month;
        int nextYear = DateTime.Today.Year;

        if (_allList.Count > 0)
        {
            var latest = _allList.OrderByDescending(x => x.Nam).ThenByDescending(x => x.Thang).First();
            var nextDate = new DateTime(latest.Nam, latest.Thang, 1).AddMonths(1);
            nextMonth = nextDate.Month;
            nextYear = nextDate.Year;
        }

        using var dlg = new frmKyGhiChiSoDialog(editingKy: null, suggestedMonth: nextMonth, suggestedYear: nextYear);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false);
        }
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        KyGhiChiSoDTO? ky = UiGridHelper.GetSelectedItem<KyGhiChiSoDTO>(dgvKyGhi);
        if (ky == null)
        {
            UiHelper.ShowWarning("Vui lòng chọn một kỳ ghi chỉ số đang mở để chỉnh sửa mốc ngày.");
            return;
        }

        using var dlg = new frmKyGhiChiSoDialog(editingKy: ky);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false, keepSelectedMaKy: ky.MaKy);
        }
    }

    private void btnChotKy_Click(object? sender, EventArgs e)
    {
        KyGhiChiSoDTO? ky = UiGridHelper.GetSelectedItem<KyGhiChiSoDTO>(dgvKyGhi);
        if (ky == null || ky.TrangThaiKy != AppConstants.TrangThaiKy.DangMo)
            return;

        try
        {
            // UC-08: Kiểm tra và cảnh báo nếu còn ChiSoNuoc ở trạng thái ChoDuyet hoặc đã duyệt nhưng chưa có hóa đơn hiệu lực
            var (soChoDuyet, soChuaLapHD) = _kyBll.KiemTraCanhBaoTruocKhiChotKy(ky.MaKy);
            if (soChoDuyet > 0 || soChuaLapHD > 0)
            {
                DialogResult ans = MessageBox.Show(
                    $"⚠ CẢNH BÁO TỒN ĐỌNG TRƯỚC KHI CHỐT KỲ '{ky.MaKy}' (UC-08):\r\n\r\n" +
                    $"• Số bản ghi chỉ số đang Chờ duyệt (ChoDuyet): {soChoDuyet}\r\n" +
                    $"• Số bản ghi Đã duyệt nhưng chưa có Hóa đơn hiệu lực: {soChuaLapHD}\r\n\r\n" +
                    "Sau khi chốt kỳ (DaChot), nhân viên ghi số sẽ không thể nhập/sửa chỉ số kỳ này nữa.\r\n" +
                    "Bạn có chắc chắn vẫn muốn tiếp tục CHỐT SỔ kỳ này không?",
                    "Cảnh báo trước khi chốt kỳ",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (ans != DialogResult.Yes)
                    return;
            }
            else
            {
                if (!UiHelper.Confirm(
                        $"Bạn có chắc chắn muốn CHỐT SỔ kỳ '{ky.MaKy}' (DaChot)?\r\n" +
                        "(Toàn bộ chỉ số trong kỳ đã được duyệt và phát hành hóa đơn đầy đủ)"))
                {
                    return;
                }
            }

            _kyBll.ChotKyGhiChiSo(ky.MaKy, daXacNhanCanhBao: true);
            UiHelper.ShowInfo($"Đã chốt sổ kỳ '{ky.MaKy}' thành công!");
            TaiDanhSach(resetPage: false, keepSelectedMaKy: ky.MaKy);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredList, dgvKyGhi, "DanhSachKyGhiChiSo");
    }

    private void frmKyGhiChiSo_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDanhSach(resetPage: false);
        }
        else if (e.Control && e.KeyCode == Keys.N)
        {
            e.SuppressKeyPress = true;
            btnMoKyMoi_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
    }
}
