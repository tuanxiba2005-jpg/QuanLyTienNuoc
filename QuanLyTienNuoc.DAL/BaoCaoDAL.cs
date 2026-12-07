using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu Báo cáo thống kê từ View vw_ThongKeDoanhThuTheoKy
/// </summary>
public class BaoCaoDAL
{
    public List<DoanhThuTheoKyViewDTO> LayThongKeDoanhThu(
        string? maKy = null, int? nam = null, string? nhomDoiTuong = null)
    {
        const string sql = @"
            SELECT ky.MaKy, nh.NhomDoiTuong,
                   ISNULL(tk.SoHoaDon, 0) AS SoHoaDon,
                   ISNULL(tk.TongSanLuongM3, 0) AS TongSanLuongM3,
                   ISNULL(tk.TongTienNuoc, 0) AS TongTienNuoc,
                   ISNULL(tk.TongVAT, 0) AS TongVAT,
                   ISNULL(tk.TongPhiBVMT, 0) AS TongPhiBVMT,
                   ISNULL(tk.TongDoanhThuPhatSinh, 0) AS TongDoanhThuPhatSinh,
                   ISNULL(tk.DoanhThuDaThu, 0) AS DoanhThuDaThu,
                   ISNULL(tk.CongNoTonDong, 0) AS CongNoTonDong
            FROM KyGhiChiSo ky
            CROSS JOIN (VALUES
                ('SinhHoat', 1), ('HanhChinh', 2), ('SanXuat', 3), ('KinhDoanh', 4)
            ) nh(NhomDoiTuong, ThuTu)
            LEFT JOIN vw_ThongKeDoanhThuTheoKy tk
                ON tk.MaKy = ky.MaKy AND tk.NhomDoiTuong = nh.NhomDoiTuong
            WHERE (@MaKy IS NULL OR ky.MaKy = @MaKy)
              AND (@Nam IS NULL OR ky.Nam = @Nam)
              AND (@NhomDoiTuong IS NULL OR nh.NhomDoiTuong = @NhomDoiTuong)
            ORDER BY ky.MaKy DESC, nh.ThuTu;";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10)
            {
                Value = string.IsNullOrWhiteSpace(maKy) ? DBNull.Value : maKy.Trim()
            },
            new("@Nam", SqlDbType.Int)
            {
                Value = nam.HasValue && nam.Value > 0 ? nam.Value : DBNull.Value
            },
            new("@NhomDoiTuong", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(nhomDoiTuong) ? DBNull.Value : nhomDoiTuong.Trim()
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<DoanhThuTheoKyViewDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new DoanhThuTheoKyViewDTO
            {
                MaKy = row["MaKy"].ToString() ?? string.Empty,
                NhomDoiTuong = row["NhomDoiTuong"].ToString() ?? string.Empty,
                SoHoaDon = Convert.ToInt32(row["SoHoaDon"]),
                TongSanLuongM3 = Convert.ToInt32(row["TongSanLuongM3"]),
                TongTienNuoc = Convert.ToDecimal(row["TongTienNuoc"]),
                TongVAT = Convert.ToDecimal(row["TongVAT"]),
                TongPhiBVMT = Convert.ToDecimal(row["TongPhiBVMT"]),
                TongDoanhThuPhatSinh = Convert.ToDecimal(row["TongDoanhThuPhatSinh"]),
                DoanhThuDaThu = Convert.ToDecimal(row["DoanhThuDaThu"]),
                CongNoTonDong = Convert.ToDecimal(row["CongNoTonDong"])
            });
        }
        return list;
    }

    public List<TongKetDoanhThuDTO> LayTongKetDoanhThu(DateTime tuNgay, DateTime denNgay)
    {
        const string sql = @"
            WITH PhatSinh AS (
                SELECT DATEFROMPARTS(ky.Nam, ky.Thang, 1) AS Thang,
                       SUM(tk.TongDoanhThuPhatSinh) AS TongPhatSinh
                FROM vw_ThongKeDoanhThuTheoKy tk
                INNER JOIN KyGhiChiSo ky ON tk.MaKy = ky.MaKy
                WHERE ky.Nam * 100 + ky.Thang BETWEEN @TuThang AND @DenThang
                GROUP BY ky.Nam, ky.Thang
            ),
            ThucThu AS (
                SELECT DATEFROMPARTS(YEAR(NgayThu), MONTH(NgayThu), 1) AS Thang,
                       COUNT(*) AS SoPhieuThu,
                       SUM(SoTienThu) AS TongThucThu,
                       SUM(CASE WHEN HinhThucThu = 'TienMat' THEN SoTienThu ELSE 0 END) AS TienMat,
                       SUM(CASE WHEN HinhThucThu = 'ChuyenKhoan' THEN SoTienThu ELSE 0 END) AS ChuyenKhoan
                FROM ThanhToan
                WHERE NgayThu >= @TuNgay AND NgayThu < @NgaySauKhoang
                GROUP BY YEAR(NgayThu), MONTH(NgayThu)
            )
            SELECT COALESCE(ps.Thang, tt.Thang) AS Thang,
                   ISNULL(ps.TongPhatSinh, 0) AS TongPhatSinh,
                   ISNULL(tt.SoPhieuThu, 0) AS SoPhieuThu,
                   ISNULL(tt.TongThucThu, 0) AS TongThucThu,
                   ISNULL(tt.TienMat, 0) AS TienMat,
                   ISNULL(tt.ChuyenKhoan, 0) AS ChuyenKhoan
            FROM PhatSinh ps
            FULL OUTER JOIN ThucThu tt ON ps.Thang = tt.Thang
            ORDER BY Thang DESC;";

        var thamSo = new SqlParameter[]
        {
            new("@TuThang", SqlDbType.Int) { Value = tuNgay.Year * 100 + tuNgay.Month },
            new("@DenThang", SqlDbType.Int) { Value = denNgay.Year * 100 + denNgay.Month },
            new("@TuNgay", SqlDbType.Date) { Value = tuNgay },
            new("@NgaySauKhoang", SqlDbType.Date) { Value = denNgay.AddDays(1) }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, thamSo);
        var danhSach = new List<TongKetDoanhThuDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            DateTime thang = (DateTime)row["Thang"];
            var cuoiThang = new DateTime(thang.Year, thang.Month, DateTime.DaysInMonth(thang.Year, thang.Month));
            danhSach.Add(new TongKetDoanhThuDTO
            {
                Thang = thang,
                TuNgayThu = tuNgay > thang ? tuNgay : thang,
                DenNgayThu = denNgay < cuoiThang ? denNgay : cuoiThang,
                TongPhatSinh = Convert.ToDecimal(row["TongPhatSinh"]),
                SoPhieuThu = Convert.ToInt32(row["SoPhieuThu"]),
                TongThucThu = Convert.ToDecimal(row["TongThucThu"]),
                TienMat = Convert.ToDecimal(row["TienMat"]),
                ChuyenKhoan = Convert.ToDecimal(row["ChuyenKhoan"])
            });
        }
        return danhSach;
    }

    public List<int> LayDanhSachNamCoDuLieu(bool baoGomNamThuTien = false)
    {
        const string sql = @"
            SELECT Nam FROM KyGhiChiSo
            UNION
            SELECT YEAR(NgayThu) AS Nam FROM ThanhToan WHERE @BaoGomNamThuTien = 1
            ORDER BY Nam DESC;";
        DataTable dt = DatabaseHelper.ExecuteQuery(sql,
            [new SqlParameter("@BaoGomNamThuTien", SqlDbType.Bit) { Value = baoGomNamThuTien }]);
        var years = new List<int>();
        foreach (DataRow row in dt.Rows)
        {
            years.Add(Convert.ToInt32(row["Nam"]));
        }
        return years;
    }

    public TongQuanHeThongDTO LayTongQuanDashboard(int? maNVGhiChiSo = null)
    {
        var dto = new TongQuanHeThongDTO();

        const string sqlSummary = @"
            DECLARE @MaKyMo VARCHAR(10), @HanTT DATE;
            SELECT TOP 1 @MaKyMo = MaKy, @HanTT = HanThanhToan
            FROM KyGhiChiSo
            WHERE TrangThaiKy = 'DangMo'
            ORDER BY Nam DESC, Thang DESC;

            SELECT
                ISNULL(@MaKyMo, N'Chưa mở kỳ') AS MaKyDangMo,
                @HanTT AS HanThanhToanKyMo,
                (SELECT COUNT(1) FROM KhachHang WHERE TrangThai = 1) AS TongKHDangCap,
                (SELECT COUNT(1) FROM DongHoNuoc WHERE TrangThai = 'DangDung') AS TongDHDangDung,
                (SELECT COUNT(1) FROM DongHoNuoc WHERE TrangThai = 'Hong') AS SoDHHong,
                (SELECT COUNT(1)
                 FROM KhachHang kh
                 INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
                 WHERE kh.TrangThai = 1
                   AND (@MaNV IS NULL OR td.MaNVPhuTrach = @MaNV)
                   AND EXISTS (SELECT 1 FROM DongHoNuoc dh WHERE dh.MaKH = kh.MaKH AND dh.TrangThai IN ('DangDung', 'Hong'))
                ) AS SoHoCanGhi,
                (SELECT COUNT(1)
                 FROM ChiSoNuoc cs
                 INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
                 INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                 INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
                 WHERE (@MaKyMo IS NOT NULL AND cs.MaKy = @MaKyMo)
                   AND (@MaNV IS NULL OR td.MaNVPhuTrach = @MaNV)
                ) AS SoHoDaGhi,
                (SELECT COUNT(1) FROM ChiSoNuoc WHERE TrangThaiDuyet = 'ChoDuyet') AS SoChoDuyet,
                (SELECT COUNT(1) FROM ChiSoNuoc WHERE TrangThaiDuyet = 'ChoDuyet' AND CanhBaoBatThuong = 1) AS SoBatThuong,
                (SELECT COUNT(1) FROM vw_DanhSachCongNo) AS SoHDChuaThu,
                (SELECT ISNULL(SUM(TongTien), 0) FROM vw_DanhSachCongNo) AS TongTienChuaThu,
                (SELECT COUNT(1) FROM vw_DanhSachCongNo WHERE SoNgayQuaHan > 0) AS SoHDQuaHan;";

        var p = new SqlParameter[]
        {
            new("@MaNV", SqlDbType.Int) { Value = maNVGhiChiSo.HasValue ? maNVGhiChiSo.Value : DBNull.Value }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sqlSummary, p);
        if (dt.Rows.Count > 0)
        {
            DataRow r = dt.Rows[0];
            dto.MaKyDangMo = r["MaKyDangMo"].ToString() ?? "Chưa mở kỳ";
            dto.HanThanhToanKyMo = r["HanThanhToanKyMo"] == DBNull.Value ? null : Convert.ToDateTime(r["HanThanhToanKyMo"]);
            dto.TongKhachHangDangCap = Convert.ToInt32(r["TongKHDangCap"]);
            dto.TongDongHoDangDung = Convert.ToInt32(r["TongDHDangDung"]);
            dto.SoDongHoHong = Convert.ToInt32(r["SoDHHong"]);
            dto.SoHoCanGhiTrongKy = Convert.ToInt32(r["SoHoCanGhi"]);
            dto.SoHoDaGhiTrongKy = Convert.ToInt32(r["SoHoDaGhi"]);
            dto.SoChiSoChoDuyet = Convert.ToInt32(r["SoChoDuyet"]);
            dto.SoChiSoBatThuongChoDuyet = Convert.ToInt32(r["SoBatThuong"]);
            dto.SoHoaDonChuaThu = Convert.ToInt32(r["SoHDChuaThu"]);
            dto.TongTienChuaThu = Convert.ToDecimal(r["TongTienChuaThu"]);
            dto.SoHoaDonQuaHan = Convert.ToInt32(r["SoHDQuaHan"]);
        }

        const string sqlTrend = @"
            SELECT TOP 6
                   MaKy,
                   SUM(TongDoanhThuPhatSinh) AS TongPhatSinh,
                   SUM(DoanhThuDaThu) AS DaThu,
                   SUM(CongNoTonDong) AS ConNo
            FROM vw_ThongKeDoanhThuTheoKy
            GROUP BY MaKy
            ORDER BY MaKy DESC;";

        DataTable dtTrend = DatabaseHelper.ExecuteQuery(sqlTrend);
        var trends = new List<DoanhThuKyTomTatDTO>(dtTrend.Rows.Count);
        foreach (DataRow row in dtTrend.Rows)
        {
            trends.Add(new DoanhThuKyTomTatDTO
            {
                MaKy = row["MaKy"].ToString() ?? string.Empty,
                TongPhatSinh = Convert.ToDecimal(row["TongPhatSinh"]),
                DaThu = Convert.ToDecimal(row["DaThu"]),
                ConNo = Convert.ToDecimal(row["ConNo"])
            });
        }
        trends.Reverse(); // Sắp xếp từ kỳ cũ sang kỳ mới để vẽ biểu đồ trái -> phải
        dto.XuHuongDoanhThu = trends;

        return dto;
    }
}
