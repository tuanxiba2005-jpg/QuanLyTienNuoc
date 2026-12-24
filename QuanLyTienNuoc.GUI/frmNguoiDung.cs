using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Người dùng &amp; Phân quyền mẫu chuẩn phần mềm doanh nghiệp:
/// - DataGridView rộng 100% chiều ngang hiển thị đầy đủ mọi cột (bao gồm cột Mật khẩu cho Admin bật/tắt tra cứu)
/// - Tích hợp Status Badge bo tròn, Sắp xếp cột (Sort), Phân trang (Pagination) và Xuất Excel (CSV UTF-8 BOM)
/// - Thao tác Thêm mới / Sửa qua hộp thoại Modal frmNguoiDungDialog (nhấp đúp dòng mở nhanh Sửa)
/// </summary>
public partial class frmNguoiDung : Form
{
    private readonly NguoiDungBLL _nguoiDungBll = new();
    private List<NguoiDungDTO> _fullFilteredList = new();
    private string _sortProperty = nameof(NguoiDungDTO.MaND);
    private bool _sortAscending = true;
    private bool _isBinding;
    private bool _hienMatKhau;

    private sealed record ComboItem(string Value, string Text);

    public frmNguoiDung()
    {
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvNguoiDung, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnHienMatKhau, Color.FromArgb(79, 70, 229));
        UiHelper.StyleButton(btnThemMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnSua, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnKhoaMo, UiHelper.WarningColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTimKiem, () => TaiDanhSach(resetPage: true), () => _isBinding);

        CauHinhCotDataGridView();
        KhoiTaoComboBox();
    }

    private void CauHinhCotDataGridView()
    {
        dgvNguoiDung.AutoGenerateColumns = false;
        dgvNguoiDung.Columns.Clear();

        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.MaND),
            HeaderText = "Mã ND",
            FillWeight = 46
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.TenDangNhap),
            HeaderText = "Tên đăng nhập",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMatKhau",
            DataPropertyName = nameof(NguoiDungDTO.MatKhauGoc),
            HeaderText = "Mật khẩu",
            FillWeight = 92
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.HoTen),
            HeaderText = "Họ và tên nhân viên",
            FillWeight = 145
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.TenVaiTro),
            HeaderText = "Vai trò phân quyền",
            FillWeight = 145
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.SoDienThoai),
            HeaderText = "Số điện thoại",
            FillWeight = 90
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.Email),
            HeaderText = "Email công vụ",
            FillWeight = 135
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTrangThai",
            DataPropertyName = nameof(NguoiDungDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 110
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.NgayTao),
            HeaderText = "Ngày tạo",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "dd/MM/yyyy",
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(dgvNguoiDung, allowSort: true, nameof(NguoiDungDTO.MaND));
        UiGridHelper.AttachStatusBadgePainting(dgvNguoiDung, nameof(NguoiDungDTO.TenTrangThai));
    }

    private void dgvNguoiDung_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
            return;

        if (dgvNguoiDung.Columns[e.ColumnIndex].Name == "colMatKhau" && e.CellStyle != null)
        {
            if (!_hienMatKhau)
            {
                e.Value = "●●●●●●";
                e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(15, 118, 110);
                e.CellStyle.Font = new Font("Consolas", 9.75F, FontStyle.Bold);
            }
            e.FormattingApplied = true;
        }
    }

    private void btnHienMatKhau_Click(object? sender, EventArgs e)
    {
        _hienMatKhau = !_hienMatKhau;
        if (_hienMatKhau)
        {
            btnHienMatKhau.Text = "🙈 Ẩn mật khẩu";
            btnHienMatKhau.BackColor = Color.FromArgb(15, 118, 110);
        }
        else
        {
            btnHienMatKhau.Text = "👁 Hiện mật khẩu";
            btnHienMatKhau.BackColor = Color.FromArgb(79, 70, 229);
        }

        flpActionsRight.PerformLayout();
        pnlActionRow.PerformLayout();
        dgvNguoiDung.Invalidate();
    }

    private void KhoiTaoComboBox()
    {
        _isBinding = true;

        var filterRoles = new List<ComboItem>
        {
            new("", "-- Tất cả vai trò --"),
            new(AppConstants.VaiTro.Admin, "Quản trị viên (Admin)"),
            new(AppConstants.VaiTro.KinhDoanh, "Bộ phận Kinh doanh & CSKH"),
            new(AppConstants.VaiTro.NghiepVu, "Bộ phận Nghiệp vụ (ĐH & Chỉ số)"),
            new(AppConstants.VaiTro.GhiChiSo, "Nhân viên ghi chỉ số"),
            new(AppConstants.VaiTro.KeToan, "Kế toán doanh thu & công nợ"),
            new(AppConstants.VaiTro.ThuNgan, "Thu ngân quầy thu")
        };
        cboLocVaiTro.DataSource = filterRoles;
        cboLocVaiTro.ValueMember = nameof(ComboItem.Value);
        cboLocVaiTro.DisplayMember = nameof(ComboItem.Text);

        cboLocTrangThai.DataSource = new List<ComboItem>
        {
            new("", "-- Tất cả --"),
            new("1", "Đang hoạt động"),
            new("0", "Đã khóa")
        };
        cboLocTrangThai.ValueMember = nameof(ComboItem.Value);
        cboLocTrangThai.DisplayMember = nameof(ComboItem.Text);

        _isBinding = false;
    }

    private void frmNguoiDung_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Quản trị viên (Admin) mới có quyền truy cập chức năng này.");
            Enabled = false;
            return;
        }

        TaiDanhSach(resetPage: true);
    }

    private void TaiDanhSach(bool resetPage = false, int? keepSelectedMaND = null)
    {
        try
        {
            string? vaiTro = cboLocVaiTro.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(vaiTro)) vaiTro = null;

            string? statusVal = cboLocTrangThai.SelectedValue?.ToString();
            bool? trangThai = statusVal switch
            {
                "1" => true,
                "0" => false,
                _ => null
            };

            List<NguoiDungDTO> raw = _nguoiDungBll.LayDanhSach(txtTimKiem.Text, vaiTro, trangThai);
            _fullFilteredList = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);

            HienThiTrangHienTai(resetPage, keepSelectedMaND);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải danh sách người dùng: {ex.Message}");
        }
    }

    private void HienThiTrangHienTai(bool resetPage = false, int? keepSelectedMaND = null)
    {
        _isBinding = true;
        List<NguoiDungDTO> pageItems = pagination.ApplyPaging(_fullFilteredList, resetPage);
        dgvNguoiDung.DataSource = pageItems;

        foreach (DataGridViewColumn col in dgvNguoiDung.Columns)
        {
            col.HeaderCell.SortGlyphDirection =
                string.Equals(col.DataPropertyName, _sortProperty, StringComparison.OrdinalIgnoreCase)
                    ? (_sortAscending ? SortOrder.Ascending : SortOrder.Descending)
                    : SortOrder.None;
        }

        if (pageItems.Count > 0)
        {
            int targetIdx = 0;
            if (keepSelectedMaND.HasValue)
            {
                int found = pageItems.FindIndex(x => x.MaND == keepSelectedMaND.Value);
                if (found >= 0) targetIdx = found;
            }

            dgvNguoiDung.ClearSelection();
            dgvNguoiDung.CurrentCell = dgvNguoiDung.Rows[targetIdx].Cells[0];
            dgvNguoiDung.Rows[targetIdx].Selected = true;
        }

        _isBinding = false;
        CapNhatTrangThaiNutHanhDong();
    }

    private NguoiDungDTO? LayNguoiDungDangChon()
    {
        if (dgvNguoiDung.CurrentRow?.DataBoundItem is NguoiDungDTO cur)
            return cur;

        if (dgvNguoiDung.SelectedRows.Count > 0 &&
            dgvNguoiDung.SelectedRows[0].DataBoundItem is NguoiDungDTO sel)
        {
            return sel;
        }

        return null;
    }

    private void CapNhatTrangThaiNutHanhDong()
    {
        NguoiDungDTO? nd = LayNguoiDungDangChon();
        if (nd != null)
        {
            btnSua.Enabled = true;

            bool laTaiKhoanHienTai = nd.MaND == UserSession.MaND;
            btnKhoaMo.Enabled = !laTaiKhoanHienTai;
            btnKhoaMo.Text = laTaiKhoanHienTai
                ? "🔒 Đang đăng nhập"
                : (nd.TrangThai ? "🔒 Khóa tài khoản" : "🔓 Mở khóa tài khoản");
            flpActionsRight.PerformLayout();
            pnlActionRow.PerformLayout();
        }
        else
        {
            btnSua.Enabled = false;
            btnKhoaMo.Enabled = false;
            btnKhoaMo.Text = "🔒 Khóa tài khoản";
            flpActionsRight.PerformLayout();
            pnlActionRow.PerformLayout();
        }
    }

    private void dgvNguoiDung_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            CapNhatTrangThaiNutHanhDong();
    }

    private void dgvNguoiDung_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            MoHopThoaiSua();
    }

    private void dgvNguoiDung_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvNguoiDung.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
        {
            _sortAscending = !_sortAscending;
        }
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        int? curId = (dgvNguoiDung.CurrentRow?.DataBoundItem as NguoiDungDTO)?.MaND;
        _fullFilteredList = UiGridHelper.SortListByProperty(_fullFilteredList, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false, keepSelectedMaND: curId);
    }

    private void pagination_PageChanged(object? sender, EventArgs e)
    {
        HienThiTrangHienTai(resetPage: false);
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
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
        cboLocVaiTro.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndex = 0;
        _sortProperty = nameof(NguoiDungDTO.MaND);
        _sortAscending = true;
        _isBinding = false;
        TaiDanhSach(resetPage: true);
    }

    private void btnThemMoi_Click(object? sender, EventArgs e)
    {
        using var dlg = new frmNguoiDungDialog(editingUser: null);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false);
        }
    }

    private void btnSua_Click(object? sender, EventArgs e) => MoHopThoaiSua();

    private void MoHopThoaiSua()
    {
        NguoiDungDTO? nd = LayNguoiDungDangChon();
        if (nd == null)
        {
            UiHelper.ShowWarning("Vui lòng chọn một tài khoản trên bảng để sửa.");
            return;
        }

        using var dlg = new frmNguoiDungDialog(editingUser: nd);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSach(resetPage: false, keepSelectedMaND: nd.MaND);
        }
    }

    private void btnKhoaMo_Click(object? sender, EventArgs e)
    {
        NguoiDungDTO? nd = LayNguoiDungDangChon();
        if (nd == null)
            return;

        if (nd.MaND == UserSession.MaND)
        {
            UiHelper.ShowWarning("Không thể tự khóa tài khoản đang đăng nhập của chính bạn (BR-01).");
            return;
        }

        bool trangThaiMoi = !nd.TrangThai;
        string actionName = trangThaiMoi ? "MỞ KHÓA" : "KHÓA";

        if (!UiHelper.Confirm($"Bạn có chắc chắn muốn {actionName} tài khoản '{nd.TenDangNhap}' ({nd.HoTen})?"))
            return;

        try
        {
            _nguoiDungBll.DoiTrangThaiKhoa(nd.MaND, trangThaiMoi);
            UiHelper.ShowInfo($"Đã {actionName.ToLower()} tài khoản '{nd.TenDangNhap}'.");
            TaiDanhSach(resetPage: false, keepSelectedMaND: nd.MaND);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredList, dgvNguoiDung, "DanhSachNguoiDung");
    }

    private void frmNguoiDung_KeyDown(object? sender, KeyEventArgs e)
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
