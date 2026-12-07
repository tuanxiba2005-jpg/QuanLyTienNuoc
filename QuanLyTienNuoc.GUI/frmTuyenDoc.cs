using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Tuyến đọc chuẩn Nhóm A:
/// - Bảng rộng 100% chiều ngang + Status Badge + Phân trang + Sắp xếp + Xuất Excel CSV UTF-8 BOM
/// - Thêm/Sửa qua hộp thoại Modal frmTuyenDocDialog, giữ nguyên ràng buộc UC-03
/// </summary>
public partial class frmTuyenDoc : Form
{
    private readonly TuyenDocBLL _tuyenDocBll = new();
    private List<TuyenDocDTO> _fullFilteredList = new();
    private string _sortProperty = nameof(TuyenDocDTO.MaTuyen);
    private bool _sortAscending = true;
    private bool _isBinding;

    private sealed record NhanVienItem(int MaND, string DisplayText);
    private sealed record StatusItem(string Value, string Text);

    public frmTuyenDoc()
    {
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvTuyenDoc, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnThemMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnSua, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnNgungKichHoat, UiHelper.WarningColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTimKiem, () => TaiDanhSach(resetPage: true), () => _isBinding);

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvTuyenDoc.AutoGenerateColumns = false;
        dgvTuyenDoc.Columns.Clear();

        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.MaTuyen),
            HeaderText = "Mã khu vực",
            FillWeight = 75,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.TenTuyen),
            HeaderText = "Tên khu vực cấp nước",
            FillWeight = 175
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.KhuVuc),
            HeaderText = "Địa bàn hành chính",
            FillWeight = 155
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.TenNVPhuTrach),
            HeaderText = "Nhân viên Ghi chỉ số phụ trách",
            FillWeight = 150
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 105
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(dgvTuyenDoc, allowSort: true);
        UiGridHelper.AttachStatusBadgePainting(dgvTuyenDoc, nameof(TuyenDocDTO.TenTrangThai));
    }

    private void frmTuyenDoc_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKinhDoanh && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Bộ phận Kinh doanh hoặc Quản trị viên mới có quyền Quản lý Khu vực cấp nước.");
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
            List<NguoiDungDTO> dsGhiSo = _tuyenDocBll.LayDanhSachNhanVienGhiChiSo(chiLayDangHoatDong: false);
            var nvFilterList = new List<NhanVienItem> { new(0, "-- Tất cả NV ghi số --") };
            foreach (var nv in dsGhiSo)
            {
                nvFilterList.Add(new NhanVienItem(nv.MaND, $"{nv.HoTen} ({nv.TenDangNhap})"));
            }
            UiGridHelper.BindSearchableComboBox(
                cboLocNV,
                nvFilterList,
                nameof(NhanVienItem.MaND),
                nameof(NhanVienItem.DisplayText));

            cboLocTrangThai.DataSource = new List<StatusItem>
            {
                new("", "-- Tất cả --"),
                new("1", "Đang hoạt động"),
                new("0", "Ngừng hoạt động")
            };
            cboLocTrangThai.ValueMember = nameof(StatusItem.Value);
            cboLocTrangThai.DisplayMember = nameof(StatusItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDanhSach(bool resetPage = false, string? keepSelectedMaTuyen = null)
    {
        try
        {
            int? maNV = cboLocNV.SelectedValue is int id && id > 0 ? id : null;
            string? st = cboLocTrangThai.SelectedValue?.ToString();
            bool? trangThai = st switch
            {
                "1" => true,
                "0" => false,
                _ => null
            };

            List<TuyenDocDTO> raw = _tuyenDocBll.LayDanhSach(txtTimKiem.Text, maNV, trangThai);
            _fullFilteredList = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);
            HienThiTrangHienTai(resetPage, keepSelectedMaTuyen);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải danh sách tuyến đọc: {ex.Message}");
        }
    }

    private void HienThiTrangHienTai(bool resetPage = false, string? keepSelectedMaTuyen = null)
    {
        _isBinding = true;
        List<TuyenDocDTO> pageItems = pagination.ApplyPaging(_fullFilteredList, resetPage);
        dgvTuyenDoc.DataSource = pageItems;
        UiGridHelper.ApplySortGlyphs(dgvTuyenDoc, _sortProperty, _sortAscending);

        if (pageItems.Count > 0)
        {
            int targetIdx = 0;
            if (!string.IsNullOrWhiteSpace(keepSelectedMaTuyen))
            {
                int found = pageItems.FindIndex(x => string.Equals(x.MaTuyen, keepSelectedMaTuyen, StringComparison.OrdinalIgnoreCase));
                if (found >= 0) targetIdx = found;
            }
            UiGridHelper.SelectRowSafe(dgvTuyenDoc, targetIdx);
        }

        _isBinding = false;
        CapNhatTrangThaiNutHanhDong();
    }

    private void CapNhatTrangThaiNutHanhDong()
    {
        TuyenDocDTO? td = UiGridHelper.GetSelectedItem<TuyenDocDTO>(dgvTuyenDoc);
        if (td != null)
        {
            btnSua.Enabled = true;
            btnNgungKichHoat.Enabled = true;
            btnNgungKichHoat.Text = td.TrangThai ? "⏸ Ngừng hoạt động" : "▶ Kích hoạt lại";
        }
        else
        {
            btnSua.Enabled = false;
            btnNgungKichHoat.Enabled = false;
            btnNgungKichHoat.Text = "⏸ Ngừng hoạt động";
        }
        flpActionsRight.PerformLayout();
    }

    private void dgvTuyenDoc_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            CapNhatTrangThaiNutHanhDong();
    }

    private void dgvTuyenDoc_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            MoHopThoaiSua();
    }

    private void dgvTuyenDoc_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvTuyenDoc.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        string? curMa = UiGridHelper.GetSelectedItem<TuyenDocDTO>(dgvTuyenDoc)?.MaTuyen;
        _fullFilteredList = UiGridHelper.SortListByProperty(_fullFilteredList, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false, keepSelectedMaTuyen: curMa);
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
        _sortProperty = nameof(TuyenDocDTO.MaTuyen);
        _sortAscending = true;
        _isBinding = false;
        NapDanhSachComboBox();
        TaiDanhSach(resetPage: true);
    }

    private void btnThemMoi_Click(object? sender, EventArgs e)
    {
        using var dlg = new frmTuyenDocDialog(editingTuyen: null);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false);
        }
    }

    private void btnSua_Click(object? sender, EventArgs e) => MoHopThoaiSua();

    private void MoHopThoaiSua()
    {
        TuyenDocDTO? td = UiGridHelper.GetSelectedItem<TuyenDocDTO>(dgvTuyenDoc);
        if (td == null)
        {
            UiHelper.ShowWarning("Vui lòng chọn một khu vực trên bảng để sửa.");
            return;
        }

        using var dlg = new frmTuyenDocDialog(editingTuyen: td);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false, keepSelectedMaTuyen: td.MaTuyen);
        }
    }

    private void btnNgungKichHoat_Click(object? sender, EventArgs e)
    {
        TuyenDocDTO? td = UiGridHelper.GetSelectedItem<TuyenDocDTO>(dgvTuyenDoc);
        if (td == null) return;

        bool moi = !td.TrangThai;
        string tenThaoTac = moi ? "KÍCH HOẠT LẠI" : "NGỪNG HOẠT ĐỘNG";
        if (!UiHelper.Confirm($"Bạn có chắc chắn muốn {tenThaoTac} khu vực '{td.MaTuyen} - {td.TenTuyen}'?"))
            return;

        try
        {
            // UC-03: Chặn ngừng hoạt động nếu khu vực còn Khách hàng đang hoạt động (TrangThai = 1)
            _tuyenDocBll.DoiTrangThaiTuyenDoc(td.MaTuyen, moi);
            UiHelper.ShowInfo($"Đã cập nhật trạng thái khu vực '{td.MaTuyen}'.");
            TaiDanhSach(resetPage: false, keepSelectedMaTuyen: td.MaTuyen);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredList, dgvTuyenDoc, "DanhSachKhuVucCapNuoc");
    }

    private void frmTuyenDoc_KeyDown(object? sender, KeyEventArgs e)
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
