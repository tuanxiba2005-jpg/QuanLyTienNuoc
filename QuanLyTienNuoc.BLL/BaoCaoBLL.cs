using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ tổng hợp Báo cáo thống kê doanh thu &amp; công nợ theo kỳ từ vw_ThongKeDoanhThuTheoKy
/// </summary>
public class BaoCaoBLL
{
    private readonly BaoCaoDAL _baoCaoDal = new();

    public List<DoanhThuTheoKyViewDTO> LayThongKeDoanhThu(
        string? maKy = null, int? nam = null, string? nhomDoiTuong = null)
    {
        return _baoCaoDal.LayThongKeDoanhThu(maKy, nam, nhomDoiTuong);
    }

    public List<int> LayDanhSachNam(bool baoGomNamThuTien = false) =>
        _baoCaoDal.LayDanhSachNamCoDuLieu(baoGomNamThuTien);

    public List<TongKetDoanhThuDTO> LayTongKetDoanhThu(DateTime tuNgay, DateTime denNgay)
    {
        if (!UserSession.IsAdmin && !UserSession.IsKeToan)
            throw new UnauthorizedAccessException("Chỉ Quản trị viên hoặc Kế toán được xem tổng kết doanh thu.");

        if (tuNgay.Date > denNgay.Date || denNgay.Date == DateTime.MaxValue.Date)
            throw new ArgumentException("Khoảng ngày báo cáo không hợp lệ.");

        return _baoCaoDal.LayTongKetDoanhThu(tuNgay.Date, denNgay.Date);
    }

    public TongQuanHeThongDTO LayTongQuanDashboard()
    {
        int? maNVGhi = UserSession.IsGhiChiSo ? UserSession.MaND : null;
        return _baoCaoDal.LayTongQuanDashboard(maNVGhi);
    }
}
