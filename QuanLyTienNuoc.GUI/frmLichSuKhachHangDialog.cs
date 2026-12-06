using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại CSKH 360° dành cho Bộ phận Kinh doanh &amp; Quản trị viên:
/// Tra cứu toàn bộ thông tin hợp đồng, danh sách đồng hồ nước đã lắp/thay thế,
/// lịch sử hóa đơn tiêu thụ các kỳ và tình trạng công nợ của một khách hàng.
/// </summary>
public partial class frmLichSuKhachHangDialog : Form
{
    private readonly KhachHangDTO? _khachHang;
    private readonly DongHoNuocBLL _dongHoBll = new();
    private readonly HoaDonBLL _hoaDonBll = new();
    private readonly KhachHangBLL _khachHangBll = new();
    private List<HoaDonDTO> _dsHoaDon = new();

    public frmLichSuKhachHangDialog() : this(null)
    {
    }

    public frmLichSuKhachHangDialog(KhachHangDTO? khachHang)
    {
        _khachHang = khachHang;
        InitializeComponent();

        UiGridHelper.ApplyEnterpriseStyle(dgvDongHo, readOnly: true);
        UiGridHelper.ApplyEnterpriseStyle(dgvHoaDon, readOnly: true);
        UiHelper.StyleButton(btnXemChiTietHD, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(51, 65, 85));
        UiHelper.StyleButton(btnDong, UiHelper.NeutralColor);
        UiGridHelper.DisableMnemonicsRecursive(this);

        CauHinhBangDongHo();
        CauHinhBangHoaDon();
    }

    private void CauHinhBangDongHo()
    {
        dgvDongHo.AutoGenerateColumns = false;
        dgvDongHo.Columns.Clear();

        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.SoSeri),
            HeaderText = "Số Seri Đồng hồ",
            FillWeight = 130,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.SoChuSoBoDem),
            HeaderText = "Số chữ số bộ đếm",
            FillWeight = 95
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.ChiSoKhoiTao),
            HeaderText = "Chỉ số khởi tạo",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.NgayLapDat),
            HeaderText = "Ngày lắp đặt",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "dd/MM/yyyy",
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.TenTrangThai),
            HeaderText = "Trạng thái đồng hồ",
            FillWeight = 115
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvDongHo,
            allowSort: false,
            nameof(DongHoNuocDTO.SoChuSoBoDem),
            nameof(DongHoNuocDTO.ChiSoKhoiTao));
        UiGridHelper.AttachStatusBadgePainting(dgvDongHo, nameof(DongHoNuocDTO.TenTrangThai));
    }

    private void CauHinhBangHoaDon()
    {
        dgvHoaDon.AutoGenerateColumns = false;
        dgvHoaDon.Columns.Clear();

        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.MaHoaDon),
            HeaderText = "Mã Hóa đơn",
            FillWeight = 108,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.MaKy),
            HeaderText = "Kỳ HĐ",
            FillWeight = 72
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.SoSeriDongHo),
            HeaderText = "Đồng hồ",
            FillWeight = 85
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.ChiSoCu),
            HeaderText = "CS Cũ",
            FillWeight = 62,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.ChiSoMoi),
            HeaderText = "CS Mới",
            FillWeight = 62,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TongSanLuong),
            HeaderText = "Sản lượng (m³)",
            FillWeight = 85,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold)
            }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TongTien),
            HeaderText = "Tổng tiền HĐ (đ)",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold)
            }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.NgayLap),
            HeaderText = "Ngày lập",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "dd/MM/yyyy",
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TenTrangThaiThanhToan),
            HeaderText = "Thanh toán",
            FillWeight = 98
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvHoaDon,
            allowSort: false,
            nameof(HoaDonDTO.ChiSoCu),
            nameof(HoaDonDTO.ChiSoMoi),
            nameof(HoaDonDTO.TongSanLuong),
            nameof(HoaDonDTO.TongTien));
        UiGridHelper.AttachStatusBadgePainting(dgvHoaDon, nameof(HoaDonDTO.TenTrangThaiThanhToan));
    }

    private void frmLichSuKhachHangDialog_Load(object? sender, EventArgs e)
    {
        if (_khachHang == null)
            return;

        lblDialogTitle.Text = $"HỒ SƠ & LỊCH SỬ CẤP NƯỚC: {_khachHang.MaKH} — {_khachHang.HoTen}";
        lblThongTinHopDong.Text =
            $"📍 Địa chỉ: {_khachHang.DiaChi}   |   ☎ SĐT: {_khachHang.SoDienThoai ?? "N/A"}   |   " +
            $"🗺 Khu vực: {_khachHang.MaTuyen}   |   🏷 Đối tượng: {_khachHang.TenNhomDoiTuong} ({_khachHang.SoHoDungChung} hộ)   |   " +
            $"Trạng thái: {_khachHang.TenTrangThai}";

        try
        {
            List<DongHoNuocDTO> dsDongHo = _dongHoBll.LayDanhSach(maKH: _khachHang.MaKH);
            dgvDongHo.DataSource = dsDongHo;

            _dsHoaDon = _hoaDonBll.LayDanhSachHoaDon(tuKhoa: _khachHang.MaKH)
                .Where(h => string.Equals(h.MaKH, _khachHang.MaKH, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(h => h.MaKy)
                .ThenByDescending(h => h.NgayLap)
                .ToList();
            dgvHoaDon.DataSource = _dsHoaDon;

            var (soHDChuaThu, tongNo) = _khachHangBll.KiemTraCongNoChuaThu(_khachHang.MaKH);
            int tongSanLuong = _dsHoaDon
                .Where(h => h.TrangThaiThanhToan != AppConstants.TrangThaiHoaDon.DaHuy)
                .Sum(h => h.TongSanLuong);

            if (soHDChuaThu > 0)
            {
                lblTongKetCongNo.ForeColor = Color.FromArgb(185, 28, 28);
                lblTongKetCongNo.Text =
                    $"⚠ Đang nợ {soHDChuaThu} hóa đơn chưa thu: {tongNo:N0} VNĐ   •   " +
                    $"Tổng số hóa đơn đã phát hành: {_dsHoaDon.Count} kỳ   •   Tổng sản lượng lũy kế: {tongSanLuong:N0} m³";
            }
            else
            {
                lblTongKetCongNo.ForeColor = Color.FromArgb(21, 128, 61);
                lblTongKetCongNo.Text =
                    $"✅ Không có nợ đọng (0 VNĐ)   •   " +
                    $"Tổng số hóa đơn đã phát hành: {_dsHoaDon.Count} kỳ   •   Tổng sản lượng lũy kế: {tongSanLuong:N0} m³";
            }

            CapNhatNutXemHoaDon();
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải lịch sử khách hàng: {ex.Message}");
        }
    }

    private void CapNhatNutXemHoaDon()
    {
        HoaDonDTO? hd = UiGridHelper.GetSelectedItem<HoaDonDTO>(dgvHoaDon);
        btnXemChiTietHD.Enabled = hd != null;
        btnXuatExcel.Enabled = _dsHoaDon.Count > 0;
    }

    private void dgvHoaDon_SelectionChanged(object? sender, EventArgs e) => CapNhatNutXemHoaDon();

    private void dgvHoaDon_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            MoChiTietHoaDon();
    }

    private void btnXemChiTietHD_Click(object? sender, EventArgs e) => MoChiTietHoaDon();

    private void MoChiTietHoaDon()
    {
        HoaDonDTO? hd = UiGridHelper.GetSelectedItem<HoaDonDTO>(dgvHoaDon);
        if (hd == null)
        {
            UiHelper.ShowWarning("Vui lòng chọn một hóa đơn trong bảng lịch sử để xem chi tiết bậc thang.");
            return;
        }

        using var frm = new frmChiTietHoaDon(hd.MaHoaDon);
        frm.ShowDialog(this);
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        string maKH = _khachHang?.MaKH ?? "KhachHang";
        UiGridHelper.ExportFilteredListToCsv(_dsHoaDon, dgvHoaDon, $"LichSuTieuThu_{maKH}");
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();

    private void frmLichSuKhachHangDialog_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            Close();
        }
    }
}
