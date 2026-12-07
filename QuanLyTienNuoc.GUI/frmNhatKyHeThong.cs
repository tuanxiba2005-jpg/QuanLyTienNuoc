using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Tra cứu Nhật ký Hệ thống (Audit Log) phục vụ kiểm toán:
/// Tích hợp Header Navy, Sắp xếp cột, Phân trang (20/50/100) và Xuất Excel CSV UTF-8 BOM toàn bộ danh sách lọc
/// </summary>
public partial class frmNhatKyHeThong : Form
{
    private readonly NhatKyBLL _nhatKyBll = new();
    private List<NhatKyHeThongDTO> _fullFilteredLogs = new();
    private string _sortProperty = nameof(NhatKyHeThongDTO.MaLog);
    private bool _sortAscending = false;
    private bool _isBinding;

    public frmNhatKyHeThong()
    {
        InitializeComponent();
        UiGridHelper.ApplyEnterpriseStyle(dgvNhatKy, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnLamMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTuKhoa, () => TraCuuNhatKy(resetPage: true), () => _isBinding);

        cboGioiHan.SelectedIndex = 1; // Mặc định 500 dòng
        dtpTuNgay.Value = DateTime.Today.AddDays(-30);
        dtpDenNgay.Value = DateTime.Today;

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvNhatKy.AutoGenerateColumns = false;
        dgvNhatKy.Columns.Clear();

        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.MaLog),
            HeaderText = "Mã Log",
            FillWeight = 55
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.ThoiGian),
            HeaderText = "Thời gian",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm:ss" }
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.TenDangNhap),
            HeaderText = "Tài khoản",
            FillWeight = 80
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.HoTenNguoiDung),
            HeaderText = "Người thực hiện",
            FillWeight = 120
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.HanhDong),
            HeaderText = "Hành động",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.BangTacDong),
            HeaderText = "Bảng tác động",
            FillWeight = 95
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.MaBanGhi),
            HeaderText = "Mã bản ghi",
            FillWeight = 80
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.NoiDungChiTiet),
            HeaderText = "Nội dung chi tiết",
            FillWeight = 220
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(dgvNhatKy, allowSort: true, nameof(NhatKyHeThongDTO.MaLog));
    }

    private void frmNhatKyHeThong_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Quản trị viên (Admin) mới có quyền xem Nhật ký hệ thống.");
            Enabled = false;
            return;
        }

        NapDanhMucBoLoc();
        TraCuuNhatKy(resetPage: true);
    }

    private void NapDanhMucBoLoc()
    {
        try
        {
            var dsHanhDong = new List<string> { "-- Tất cả --" };
            dsHanhDong.AddRange(_nhatKyBll.LayDanhSachHanhDong());
            cboHanhDong.DataSource = dsHanhDong;

            var dsBang = new List<string> { "-- Tất cả --" };
            dsBang.AddRange(_nhatKyBll.LayDanhSachBangTacDong());
            cboBangTacDong.DataSource = dsBang;
        }
        catch
        {
            cboHanhDong.DataSource = new List<string> { "-- Tất cả --" };
            cboBangTacDong.DataSource = new List<string> { "-- Tất cả --" };
        }
    }

    private void TraCuuNhatKy(bool resetPage = true)
    {
        try
        {
            DateTime? tuNgay = chkLocNgay.Checked ? dtpTuNgay.Value.Date : null;
            DateTime? denNgay = chkLocNgay.Checked ? dtpDenNgay.Value.Date : null;

            string? hanhDong = cboHanhDong.SelectedIndex > 0 ? cboHanhDong.SelectedItem?.ToString() : null;
            string? bang = cboBangTacDong.SelectedIndex > 0 ? cboBangTacDong.SelectedItem?.ToString() : null;
            int limit = int.TryParse(cboGioiHan.SelectedItem?.ToString(), out int n) ? n : 500;

            List<NhatKyHeThongDTO> raw = _nhatKyBll.TimKiemNhatKy(tuNgay, denNgay, hanhDong, bang, txtTuKhoa.Text, limit);
            _fullFilteredLogs = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);
            HienThiTrangHienTai(resetPage);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void HienThiTrangHienTai(bool resetPage = false)
    {
        _isBinding = true;
        List<NhatKyHeThongDTO> pageItems = pagination.ApplyPaging(_fullFilteredLogs, resetPage);
        dgvNhatKy.DataSource = pageItems;
        UiGridHelper.ApplySortGlyphs(dgvNhatKy, _sortProperty, _sortAscending);

        if (pageItems.Count > 0)
        {
            UiGridHelper.SelectRowSafe(dgvNhatKy, 0);
            HienThiChiTietLog(pageItems[0]);
        }
        else
        {
            txtChiTietLog.Text = "Không có bản ghi nhật ký nào khớp với bộ lọc hiện tại.";
        }
        _isBinding = false;
    }

    private void HienThiChiTietLog(NhatKyHeThongDTO log)
    {
        txtChiTietLog.Text =
            $"[#{log.MaLog} | {log.ThoiGian:dd/MM/yyyy HH:mm:ss}] Người thực hiện: {log.HoTenNguoiDung} ({log.TenDangNhap} - {log.VaiTro}) " +
            $"| Hành động: {log.HanhDong} trên bảng {log.BangTacDong} (Mã bản ghi: {log.MaBanGhi ?? "N/A"})\r\n" +
            $"Nội dung: {log.NoiDungChiTiet}";
    }

    private void dgvNhatKy_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvNhatKy.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        _fullFilteredLogs = UiGridHelper.SortListByProperty(_fullFilteredLogs, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false);
    }

    private void pagination_PageChanged(object? sender, EventArgs e) => HienThiTrangHienTai(resetPage: false);

    private void chkLocNgay_CheckedChanged(object? sender, EventArgs e)
    {
        dtpTuNgay.Enabled = chkLocNgay.Checked;
        dtpDenNgay.Enabled = chkLocNgay.Checked;
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TraCuuNhatKy(resetPage: true);
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => TraCuuNhatKy(resetPage: true);

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        chkLocNgay.Checked = false;
        txtTuKhoa.Clear();
        if (cboHanhDong.Items.Count > 0) cboHanhDong.SelectedIndex = 0;
        if (cboBangTacDong.Items.Count > 0) cboBangTacDong.SelectedIndex = 0;
        cboGioiHan.SelectedIndex = 1;
        _sortProperty = nameof(NhatKyHeThongDTO.MaLog);
        _sortAscending = false;
        NapDanhMucBoLoc();
        TraCuuNhatKy(resetPage: true);
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredLogs, dgvNhatKy, "NhatKyHeThong_AuditLog");
    }

    private void dgvNhatKy_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        NhatKyHeThongDTO? log = UiGridHelper.GetSelectedItem<NhatKyHeThongDTO>(dgvNhatKy);
        if (log != null)
            HienThiChiTietLog(log);
    }

    private void frmNhatKyHeThong_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TraCuuNhatKy(resetPage: false);
        }
        else if ((e.Control && e.KeyCode == Keys.F) || e.KeyCode == Keys.F3)
        {
            e.SuppressKeyPress = true;
            txtTuKhoa.Focus();
            txtTuKhoa.SelectAll();
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
    }
}
