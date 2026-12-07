using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ Thu ngân: Tra cứu công nợ, Gạch nợ qua sp_ThuTienHoaDon (xử lý xung đột đa luồng SqlException),
/// lọc nợ quá hạn và lấy dữ liệu in biên nhận
/// </summary>
public class ThanhToanBLL
{
    private readonly ThanhToanDAL _thanhToanDal = new();
    private readonly NguoiDungDAL _nguoiDungDal = new();

    public List<CongNoViewDTO> TraCuuCongNo(
        string? tuKhoa = null,
        string? maKy = null,
        string? tenTuyen = null,
        int? soNgayQuaHanToiThieu = null)
    {
        List<CongNoViewDTO> ds = _thanhToanDal.TraCuuCongNo(tuKhoa: null, maKy, tenTuyen, soNgayQuaHanToiThieu);
        string[] tokens = VietnameseSearchHelper.SplitTokens(tuKhoa);
        if (tokens.Length == 0)
            return ds;

        return ds.Where(c => VietnameseSearchHelper.MatchesAllTokens(
                tokens,
                c.MaHoaDon,
                c.MaKy,
                c.MaKH,
                c.TenKhachHang,
                c.DiaChi,
                c.SoDienThoai,
                c.TenTuyen,
                c.TenNhomDoiTuong,
                c.TinhTrangNo))
            .ToList();
    }

    public List<ThanhToanDTO> LayPhieuThuGanDay(int top = 50, string? tuKhoa = null)
    {
        string[] tokens = VietnameseSearchHelper.SplitTokens(tuKhoa);
        int fetchLimit = tokens.Length == 0 ? top : Math.Max(top, 500);
        List<ThanhToanDTO> ds = _thanhToanDal.LayDanhSachPhieuThuGanDay(fetchLimit, tuKhoa: null);
        if (tokens.Length == 0)
            return ds;

        return ds.Where(p => VietnameseSearchHelper.MatchesAllTokens(
                tokens,
                p.MaThanhToan.ToString(),
                p.MaHoaDon,
                p.MaKy,
                p.MaKH,
                p.TenKhachHang,
                p.DiaChi,
                p.TenHinhThucThu,
                p.TenThuNgan,
                p.GhiChu))
            .Take(top)
            .ToList();
    }

    /// <summary>
    /// Dành cho Kế toán: Đối soát sổ quỹ &amp; bảng kê phiếu thu theo khoảng ngày, thu ngân, hình thức thu, kỳ hóa đơn
    /// </summary>
    public List<ThanhToanDTO> TraCuuSoQuyDoiSoat(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        int? maThuNgan = null,
        string? hinhThucThu = null,
        string? maKy = null,
        string? tuKhoa = null)
    {
        if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
            throw new ArgumentException("Ngày bắt đầu đối soát không được lớn hơn ngày kết thúc.");

        List<ThanhToanDTO> ds = _thanhToanDal.TraCuuSoQuyDoiSoat(tuNgay, denNgay, maThuNgan, hinhThucThu, maKy, tuKhoa: null);
        string[] tokens = VietnameseSearchHelper.SplitTokens(tuKhoa);
        if (tokens.Length == 0)
            return ds;

        return ds.Where(p => VietnameseSearchHelper.MatchesAllTokens(
                tokens,
                p.MaThanhToan.ToString(),
                p.MaHoaDon,
                p.MaKy,
                p.MaKH,
                p.TenKhachHang,
                p.DiaChi,
                p.TenHinhThucThu,
                p.TenThuNgan,
                p.GhiChu))
            .ToList();
    }

    public List<NguoiDungDTO> LayDanhSachThuNgan()
    {
        return _nguoiDungDal.LayDanhSach(vaiTro: AppConstants.VaiTro.ThuNgan);
    }

    public ThanhToanDTO? LayPhieuThuTheoMaHoaDon(string maHoaDon)
    {
        if (string.IsNullOrWhiteSpace(maHoaDon))
            return null;
        return _thanhToanDal.LayPhieuThuTheoMaHoaDon(maHoaDon);
    }

    /// <summary>
    /// Thực hiện thu tiền hóa đơn qua sp_ThuTienHoaDon và trả về thông tin Phiếu thu để in biên nhận.
    /// Bắt đúng SqlException khi 2 thu ngân cùng thu 1 hóa đơn đồng thời để ném thông báo tiếng Việt thân thiện.
    /// </summary>
    public ThanhToanDTO ThuTienHoaDon(string maHoaDon, string hinhThucThu, string? ghiChu)
    {
        if (string.IsNullOrWhiteSpace(maHoaDon))
            throw new ArgumentException("Vui lòng chọn hóa đơn cần thu tiền.");

        if (hinhThucThu is not (AppConstants.HinhThucThu.TienMat or AppConstants.HinhThucThu.ChuyenKhoan))
            throw new ArgumentException("Hình thức thanh toán chỉ chấp nhận Tiền mặt (TienMat) hoặc Chuyển khoản (ChuyenKhoan).");

        int maThuNgan = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");

        try
        {
            _thanhToanDal.ThuTienQuaStoredProcedure(maHoaDon, hinhThucThu, maThuNgan, ghiChu);
        }
        catch (SqlException sqlEx)
        {
            // Mã lỗi 50000: RAISERROR từ sp_ThuTienHoaDon khi TrangThai <> 'ChuaThu' hoặc không tìm thấy mã HĐ
            // Mã lỗi 2627 / 2601: Vi phạm ràng buộc UNIQUE trên ThanhToan(MaHoaDon) khi thu trùng đồng thời
            if (sqlEx.Number is 50000 or 2627 or 2601)
            {
                throw new InvalidOperationException(
                    $"Không thể gạch nợ hóa đơn '{maHoaDon}':\r\n" +
                    "Hóa đơn này vừa được một thu ngân khác thanh toán hoặc đã bị hủy trên hệ thống.\r\n" +
                    "Danh sách công nợ sẽ được tự động cập nhật lại!",
                    sqlEx);
            }

            if (sqlEx.Number == 1205) // Deadlock victim
            {
                throw new InvalidOperationException(
                    "Máy chủ đang xử lý giao dịch đồng thời cho hóa đơn này. Vui lòng kiểm tra lại trạng thái hóa đơn trước khi thử lại.",
                    sqlEx);
            }

            throw new InvalidOperationException($"Lỗi cơ sở dữ liệu khi thu tiền: {sqlEx.Message}", sqlEx);
        }

        return _thanhToanDal.LayPhieuThuTheoMaHoaDon(maHoaDon)
            ?? throw new InvalidOperationException("Đã thu tiền thành công nhưng không đọc được thông tin phiếu thu để in biên nhận.");
    }
}
