using System.ComponentModel;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Bảng giá nước &amp; Chi tiết bậc thang chuẩn Master–Detail Doanh nghiệp:
/// - Cả 2 bảng (Danh sách Đợt biểu giá &amp; Chi tiết 7 bậc thang) rộng 100% chiều ngang, không cắt chữ '...'
/// - Thanh công cụ FlowLayoutPanel + AutoSize chống đè nút ở mọi mức DPI (100%–175%)
/// - Ban hành đợt giá mới qua hộp thoại Modal frmBangGiaDialog xếp dọc, giữ nguyên ràng buộc UC-04
/// </summary>
public partial class frmBangGia : Form
{
    private readonly BangGiaNuocBLL _bangGiaBll = new();
    private List<BangGiaNuocDTO> _dsBangGia = new();
    private string _sortProperty = nameof(BangGiaNuocDTO.MaBangGia);
    private bool _sortAscending = false;
    private bool _isBinding;
    private int _selectedMaBangGia;

    public frmBangGia()
    {
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvBangGia, readOnly: true);
        UiGridHelper.ApplyEnterpriseStyle(dgvChiTietBac, readOnly: false);

        UiHelper.StyleButton(btnTaoMoiModal, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnKichHoat, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnXoaBangGia, UiHelper.DangerColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnLuuDonGia, UiHelper.WarningColor);
        UiGridHelper.DisableMnemonicsRecursive(this);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvBangGia.AutoGenerateColumns = false;
        dgvBangGia.Columns.Clear();
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.MaBangGia),
            HeaderText = "Mã",
            FillWeight = 48
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.TenBangGia),
            HeaderText = "Tên đợt biểu giá nước sạch",
            FillWeight = 235,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.NgayHieuLuc),
            HeaderText = "Ngày hiệu lực",
            FillWeight = 90,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.TyLeVAT),
            HeaderText = "Thuế VAT (%)",
            FillWeight = 78,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" }
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.TyLePhiBVMT),
            HeaderText = "Phí BVMT (%)",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" }
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.GhiChu),
            HeaderText = "Ghi chú / Số quyết định",
            FillWeight = 165
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 105
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvBangGia,
            allowSort: true,
            nameof(BangGiaNuocDTO.MaBangGia),
            nameof(BangGiaNuocDTO.TyLeVAT),
            nameof(BangGiaNuocDTO.TyLePhiBVMT));
        UiGridHelper.AttachStatusBadgePainting(dgvBangGia, nameof(BangGiaNuocDTO.TenTrangThai));

        dgvChiTietBac.AutoGenerateColumns = false;
        dgvChiTietBac.Columns.Clear();
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.TenNhomDoiTuong),
            HeaderText = "Nhóm đối tượng sử dụng nước",
            ReadOnly = true,
            FillWeight = 165
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.BacThu),
            HeaderText = "Bậc thứ",
            ReadOnly = true,
            FillWeight = 65
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.KhoangMucHienThi),
            HeaderText = "Định mức tiêu thụ (1 hộ chuẩn)",
            ReadOnly = true,
            FillWeight = 165
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colDonGia",
            DataPropertyName = nameof(ChiTietBacGiaDTO.DonGia),
            HeaderText = "Đơn giá (VNĐ/m³)",
            ReadOnly = false,
            FillWeight = 140,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 105, 161)
            }
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvChiTietBac,
            allowSort: false,
            nameof(ChiTietBacGiaDTO.BacThu),
            nameof(ChiTietBacGiaDTO.DonGia));
    }

    private void frmBangGia_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin && !UserSession.IsKeToan && !UserSession.IsKinhDoanh)
        {
            UiHelper.ShowError("Bạn không có quyền truy cập trang Bảng giá nước.");
            Enabled = false;
            return;
        }

        // KeToan & KinhDoanh được mở ở chế độ Chỉ xem (Read-Only) phục vụ đối chiếu thuế phí & tư vấn khách hàng
        if (!UserSession.IsAdmin)
        {
            btnTaoMoiModal.Visible = false;
            btnKichHoat.Visible = false;
            btnXoaBangGia.Visible = false;
            btnLuuDonGia.Visible = false;
            lblToolbarHint.Text = "👁️ Chế độ Tra cứu Biểu giá & Thuế phí hiện hành (Chỉ Quản trị viên mới có quyền ban hành/sửa bảng giá)";
        }

        TaiDanhSachBangGia();
    }

    private void TaiDanhSachBangGia(int? keepSelectedMaBangGia = null)
    {
        try
        {
            _isBinding = true;
            List<BangGiaNuocDTO> raw = _bangGiaBll.LayDanhSachBangGia();
            _dsBangGia = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);
            dgvBangGia.DataSource = _dsBangGia;
            UiGridHelper.ApplySortGlyphs(dgvBangGia, _sortProperty, _sortAscending);
            _isBinding = false;

            if (_dsBangGia.Count > 0)
            {
                int targetIdx = 0;
                if (keepSelectedMaBangGia.HasValue)
                {
                    int found = _dsBangGia.FindIndex(x => x.MaBangGia == keepSelectedMaBangGia.Value);
                    if (found >= 0) targetIdx = found;
                }

                UiGridHelper.SelectRowSafe(dgvBangGia, targetIdx);
                NapChiTietBangGia(_dsBangGia[targetIdx]);
            }
            else
            {
                _selectedMaBangGia = 0;
                dgvChiTietBac.DataSource = null;
                btnKichHoat.Enabled = false;
                btnXoaBangGia.Enabled = false;
                btnLuuDonGia.Visible = false;
            }
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải danh sách bảng giá: {ex.Message}");
        }
    }

    private void NapChiTietBangGia(BangGiaNuocDTO bg)
    {
        _selectedMaBangGia = bg.MaBangGia;

        // UC-04: Nếu MaBangGia đã tồn tại trong bảng HoaDon thì vô hiệu hóa sửa/xóa và nhắc tạo đợt giá mới
        bool daLapHoaDon = _bangGiaBll.KiemTraDaPhatSinhHoaDon(bg.MaBangGia);

        var dsBac = new BindingList<ChiTietBacGiaDTO>(_bangGiaBll.LayChiTietTheoBangGia(bg.MaBangGia));
        dgvChiTietBac.DataSource = dsBac;

        bool chiXemTheoQuyen = !UserSession.IsAdmin;
        bool khoaSua = daLapHoaDon || chiXemTheoQuyen;

        var colDonGia = dgvChiTietBac.Columns["colDonGia"]!;
        colDonGia.ReadOnly = khoaSua;
        colDonGia.HeaderText = khoaSua
            ? "Đơn giá (VNĐ/m³) [Chỉ xem]"
            : "Đơn giá (VNĐ/m³) [Cho phép sửa]";

        btnLuuDonGia.Visible = !khoaSua;
        btnLuuDonGia.Enabled = !khoaSua;
        btnXoaBangGia.Enabled = UserSession.IsAdmin && !daLapHoaDon && !bg.DangApDung;
        btnKichHoat.Enabled = UserSession.IsAdmin && !bg.DangApDung;

        lblChiTietTitle.Text = $"CHI TIẾT 7 BẬC GIÁ — BIỂU GIÁ #{bg.MaBangGia}";
        if (chiXemTheoQuyen)
        {
            lblGhiChuSuaGia.ForeColor = UiHelper.PrimaryColor;
            lblGhiChuSuaGia.Text = $"👁️ Thuế VAT: {bg.TyLeVAT:0.##}% | Phí BVMT: {bg.TyLePhiBVMT:0.##}% — Bạn có thể bấm 'Xuất Excel' để tải bảng giá.";
        }
        else
        {
            lblGhiChuSuaGia.ForeColor = daLapHoaDon ? UiHelper.DangerColor : UiHelper.SuccessColor;
            lblGhiChuSuaGia.Text = daLapHoaDon
                ? "🔒 Đã tồn tại trong Hóa đơn (UC-04) — Không thể sửa/xóa. Hãy bấm '+ Tạo đợt giá mới' ở thanh trên để ban hành giá mới."
                : "✏️ Bản nháp chưa phát sinh Hóa đơn — Nhấp vào cột Đơn giá bên dưới để chỉnh sửa rồi bấm 'Lưu cập nhật Đơn giá'.";
        }

        pnlDetailHeader.PerformLayout();
    }

    private void dgvBangGia_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        BangGiaNuocDTO? bg = UiGridHelper.GetSelectedItem<BangGiaNuocDTO>(dgvBangGia);
        if (bg != null)
            NapChiTietBangGia(bg);
    }

    private void dgvBangGia_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0 || _dsBangGia.Count == 0) return;
        string prop = dgvBangGia.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        int? curId = UiGridHelper.GetSelectedItem<BangGiaNuocDTO>(dgvBangGia)?.MaBangGia;
        TaiDanhSachBangGia(keepSelectedMaBangGia: curId);
    }

    private void btnTaoMoiModal_Click(object? sender, EventArgs e)
    {
        using var dlg = new frmBangGiaDialog(templateMaBangGia: _selectedMaBangGia);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            TaiDanhSachBangGia(keepSelectedMaBangGia: dlg.CreatedMaBangGia);
        }
    }

    private void btnLuuDonGia_Click(object? sender, EventArgs e)
    {
        if (_selectedMaBangGia <= 0) return;
        dgvChiTietBac.EndEdit();

        if (dgvChiTietBac.DataSource is not BindingList<ChiTietBacGiaDTO> list)
            return;

        try
        {
            _bangGiaBll.CapNhatDonGiaCacBac(_selectedMaBangGia, null, list.ToList());
            UiHelper.ShowInfo("Đã lưu cập nhật đơn giá các bậc thành công!");
            TaiDanhSachBangGia(keepSelectedMaBangGia: _selectedMaBangGia);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnXoaBangGia_Click(object? sender, EventArgs e)
    {
        BangGiaNuocDTO? bg = UiGridHelper.GetSelectedItem<BangGiaNuocDTO>(dgvBangGia);
        if (bg == null) return;

        if (!UiHelper.Confirm($"Bạn có chắc chắn muốn xóa bảng giá nháp '{bg.TenBangGia}' (chưa phát sinh hóa đơn)?"))
            return;

        try
        {
            _bangGiaBll.XoaBangGia(bg.MaBangGia);
            UiHelper.ShowInfo($"Đã xóa bảng giá '{bg.TenBangGia}' thành công!");
            TaiDanhSachBangGia();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnKichHoat_Click(object? sender, EventArgs e)
    {
        BangGiaNuocDTO? bg = UiGridHelper.GetSelectedItem<BangGiaNuocDTO>(dgvBangGia);
        if (bg == null) return;

        if (!UiHelper.Confirm(
                $"Xác nhận kích hoạt áp dụng biểu giá '{bg.TenBangGia}'?\r\n" +
                "(Hệ thống sẽ tự động tắt biểu giá cũ, bật biểu giá mới trong SqlTransaction và ghi Nhật ký hệ thống)"))
        {
            return;
        }

        try
        {
            _bangGiaBll.KichHoatApDung(bg.MaBangGia);
            UiHelper.ShowInfo($"Đã kích hoạt biểu giá '{bg.TenBangGia}' thành công!");
            TaiDanhSachBangGia(keepSelectedMaBangGia: bg.MaBangGia);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        if (dgvChiTietBac.DataSource is BindingList<ChiTietBacGiaDTO> dsBac && dsBac.Count > 0)
        {
            UiGridHelper.ExportFilteredListToCsv(dsBac.ToList(), dgvChiTietBac, $"ChiTietBangGia_{_selectedMaBangGia}");
        }
        else
        {
            UiGridHelper.ExportFilteredListToCsv(_dsBangGia, dgvBangGia, "DanhSachBangGiaNuoc");
        }
    }

    private void btnTaiLai_Click(object? sender, EventArgs e) =>
        TaiDanhSachBangGia(keepSelectedMaBangGia: _selectedMaBangGia > 0 ? _selectedMaBangGia : null);

    private void frmBangGia_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            btnTaiLai_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.N)
        {
            e.SuppressKeyPress = true;
            btnTaoMoiModal_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
    }
}
