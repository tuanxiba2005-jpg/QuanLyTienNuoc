using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Lịch sử &amp; Biên bản Thay đồng hồ giữa kỳ chuẩn Nhóm A:
/// - Bảng 11 cột rộng 100% chiều ngang hiển thị trọn vẹn Seri cũ/mới, chỉ số chốt/đầu và lý do thay
/// - Tích hợp Phân trang, Sắp xếp cột và Xuất Excel CSV UTF-8 BOM
/// - Lập biên bản mới qua hộp thoại Modal frmThayDongHoDialog xếp dọc 1 cột
/// </summary>
public partial class frmThayDongHo : Form
{
    private readonly ThayDongHoBLL _thayDongHoBll = new();
    private string? _preselectedMaKH;
    private List<LichSuThayDongHoDTO> _fullFilteredList = new();
    private string _sortProperty = nameof(LichSuThayDongHoDTO.MaThay);
    private bool _sortAscending = false;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmThayDongHo(string? preselectedMaKH = null)
    {
        _preselectedMaKH = preselectedMaKH;
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvLichSu, readOnly: true);
        UiHelper.StyleButton(btnTimLichSu, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnLapBienBanMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTimLichSu, () => TaiLichSuThayDongHo(resetPage: true), () => _isBinding);

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvLichSu.AutoGenerateColumns = false;
        dgvLichSu.Columns.Clear();

        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.MaThay),
            HeaderText = "Mã BB",
            FillWeight = 52
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.MaKy),
            HeaderText = "Kỳ",
            FillWeight = 62
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 65,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.TenKhachHang),
            HeaderText = "Tên khách hàng",
            FillWeight = 135
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.SoSeriCu),
            HeaderText = "Seri ĐH cũ",
            FillWeight = 90
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.ChiSoChotCu),
            HeaderText = "CS chốt cũ",
            FillWeight = 72,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.SoSeriMoi),
            HeaderText = "Seri ĐH mới",
            FillWeight = 90,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 128, 61)
            }
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.ChiSoDauMoi),
            HeaderText = "CS đầu mới",
            FillWeight = 72,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.NgayThay),
            HeaderText = "Ngày thay",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.TenNVThucHien),
            HeaderText = "NV lập phiếu",
            FillWeight = 105
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.LyDo),
            HeaderText = "Lý do thay đồng hồ",
            FillWeight = 165
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvLichSu,
            allowSort: true,
            nameof(LichSuThayDongHoDTO.MaThay),
            nameof(LichSuThayDongHoDTO.ChiSoChotCu),
            nameof(LichSuThayDongHoDTO.ChiSoDauMoi));
    }

    private void frmThayDongHo_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsNghiepVu && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Bộ phận Nghiệp vụ hoặc Quản trị viên mới có quyền lập biên bản Thay đồng hồ.");
            Enabled = false;
            return;
        }

        NapDanhMuc();
        TaiLichSuThayDongHo(resetPage: true);
    }

    private void frmThayDongHo_Shown(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_preselectedMaKH) && Enabled)
        {
            string maKH = _preselectedMaKH;
            _preselectedMaKH = null;
            MoHopThoaiLapBienBan(maKH);
        }
    }

    private void NapDanhMuc()
    {
        _isBinding = true;
        try
        {
            var dsTatCaKy = new List<SelectItem> { new("", "-- Tất cả kỳ --") };
            dsTatCaKy.AddRange(_thayDongHoBll.LayDanhSachKyGhiChiSo(chiLayKyDangMo: false)
                .Select(k => new SelectItem(k.MaKy, k.MaKy)));
            UiGridHelper.BindSearchableComboBox(
                cboLocKy,
                dsTatCaKy,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text));
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiLichSuThayDongHo(bool resetPage = false)
    {
        try
        {
            string? maKy = cboLocKy.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKy)) maKy = null;

            List<LichSuThayDongHoDTO> raw = _thayDongHoBll.LayDanhSachLichSu(txtTimLichSu.Text, maKy);
            _fullFilteredList = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);
            HienThiTrangHienTai(resetPage);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải lịch sử thay đồng hồ: {ex.Message}");
        }
    }

    private void HienThiTrangHienTai(bool resetPage = false)
    {
        _isBinding = true;
        List<LichSuThayDongHoDTO> pageItems = pagination.ApplyPaging(_fullFilteredList, resetPage);
        dgvLichSu.DataSource = pageItems;
        UiGridHelper.ApplySortGlyphs(dgvLichSu, _sortProperty, _sortAscending);
        if (pageItems.Count > 0)
            UiGridHelper.SelectRowSafe(dgvLichSu, 0);
        _isBinding = false;
    }

    private void dgvLichSu_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvLichSu.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        _fullFilteredList = UiGridHelper.SortListByProperty(_fullFilteredList, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false);
    }

    private void pagination_PageChanged(object? sender, EventArgs e) => HienThiTrangHienTai(resetPage: false);

    private void cboLocKy_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding && !UiGridHelper.ShouldIgnoreComboChange(sender) && IsHandleCreated)
            TaiLichSuThayDongHo(resetPage: true);
    }

    private void txtTimLichSu_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiLichSuThayDongHo(resetPage: true);
        }
    }

    private void btnTimLichSu_Click(object? sender, EventArgs e) => TaiLichSuThayDongHo(resetPage: true);

    private void btnTaiLai_Click(object? sender, EventArgs e)
    {
        _isBinding = true;
        txtTimLichSu.Clear();
        _sortProperty = nameof(LichSuThayDongHoDTO.MaThay);
        _sortAscending = false;
        _isBinding = false;
        NapDanhMuc();
        TaiLichSuThayDongHo(resetPage: true);
    }

    private void btnLapBienBanMoi_Click(object? sender, EventArgs e) => MoHopThoaiLapBienBan(null);

    private void MoHopThoaiLapBienBan(string? preselectedMaKH)
    {
        using var dlg = new frmThayDongHoDialog(preselectedMaKH);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            NapDanhMuc();
            TaiLichSuThayDongHo(resetPage: false);
        }
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredList, dgvLichSu, "LichSuThayDongHo");
    }

    private void frmThayDongHo_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiLichSuThayDongHo(resetPage: false);
        }
        else if (e.Control && e.KeyCode == Keys.N)
        {
            e.SuppressKeyPress = true;
            MoHopThoaiLapBienBan(null);
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
    }
}
