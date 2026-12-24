/* ====================================================================================
   SCRIPT BỔ SUNG DỮ LIỆU MẪU PHONG PHÚ CHO TOÀN HỆ THỐNG (AN TOÀN 100% - KHÔNG XÓA DỮ LIỆU CŨ)
   - Sử dụng IF NOT EXISTS trên toàn bộ 13 bảng: chạy nhiều lần không bao giờ lỗi trùng khóa.
   - Bổ sung:
     + 7 Nhân sự mới (đủ 6 vai trò, có cả tài khoản Đang hoạt động & Đã khóa)
     + 4 Khu vực cấp nước mới khắp Hà Nội (T03..T06 -> Tổng 6 khu vực)
     + 25 Khách hàng mới (KH0011..KH0035 -> Tổng >32 KH, đủ 4 nhóm đối tượng, kích hoạt Phân trang,
       có sẵn 3 KH mới chưa gắn đồng hồ để demo Gắn đồng hồ mới, 1 KH tạm ngừng cấp nước)
     + 26 Đồng hồ nước mới (đủ cả Đang dùng, 2 đồng hồ Bị hỏng chờ thay, 4 đồng hồ cũ Đã thay)
     + 4 Biên bản Thay đồng hồ giữa kỳ mới (tổng 5 biên bản lịch sử phong phú)
     + 1 Biểu giá nước lịch sử năm 2025 + 2 Kỳ ghi chỉ số lịch sử (2026-06, 2026-07 -> Tổng 7 kỳ cho Biểu đồ)
     + >75 Bản ghi Chỉ số nước, >60 Hóa đơn + Chi tiết bậc thang khớp 100% thuật toán lũy tiến,
       >40 Phiếu thu (Tiền mặt & Chuyển khoản), Công nợ quá hạn đa kỳ, Hóa đơn đã hủy,
       và các ca Chỉ số bất thường Chờ duyệt ở kỳ 2026-12 để demo trực tiếp trên lớp!
   ==================================================================================== */

USE QuanLyTienNuoc;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

DECLARE @Pwd123456 VARCHAR(256) = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';

/* ============================================================================
   1. BỔ SUNG NGƯỜI DÙNG (6 VAI TRÒ + 1 TÀI KHOẢN ĐÃ KHÓA MINH HỌA)
   ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'kinhdoanh2')
    INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao)
    VALUES ('kinhdoanh2', @Pwd123456, N'Vũ Tuấn Kinh Doanh', '0901000008', 'kinhdoanh2@capnuoc.vn', 'KinhDoanh', 1, '2026-01-15 08:30:00');

IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'nghiepvu2')
    INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao)
    VALUES ('nghiepvu2', @Pwd123456, N'Ngô Thị Kiểm Duyệt', '0901000009', 'nghiepvu2@capnuoc.vn', 'NghiepVu', 1, '2026-01-18 09:00:00');

IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'ghiso3')
    INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao)
    VALUES ('ghiso3', @Pwd123456, N'Đặng Quốc Ghi Số Ba', '0901000010', 'ghiso3@capnuoc.vn', 'GhiChiSo', 1, '2026-02-01 08:00:00');

IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'ghiso4')
    INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao)
    VALUES ('ghiso4', @Pwd123456, N'Bùi Văn Ghi Số Bốn', '0901000011', 'ghiso4@capnuoc.vn', 'GhiChiSo', 1, '2026-02-05 08:15:00');

IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'ketoan2')
    INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao)
    VALUES ('ketoan2', @Pwd123456, N'Đinh Thu Kế Toán Viên', '0901000012', 'ketoan2@capnuoc.vn', 'KeToan', 1, '2026-02-10 08:45:00');

IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'thungan2')
    INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao)
    VALUES ('thungan2', @Pwd123456, N'Phan Minh Quầy Thu', '0901000013', 'thungan2@capnuoc.vn', 'ThuNgan', 1, '2026-02-12 09:00:00');

IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'ghiso_cu')
    INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao)
    VALUES ('ghiso_cu', @Pwd123456, N'Trịnh Văn Chuyển Công Tác', '0901000014', 'ghisocu@capnuoc.vn', 'GhiChiSo', 0, '2025-11-20 08:00:00');

-- Tra cứu ID nhân viên động để dùng cho khóa ngoại an toàn
DECLARE @MaAdmin     INT = (SELECT TOP 1 MaND FROM NguoiDung WHERE VaiTro = 'Admin' ORDER BY MaND);
DECLARE @MaGhiSo1    INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ghiso1'), @MaAdmin);
DECLARE @MaGhiSo2    INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ghiso2'), @MaGhiSo1);
DECLARE @MaGhiSo3    INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ghiso3'), @MaGhiSo1);
DECLARE @MaGhiSo4    INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ghiso4'), @MaGhiSo2);
DECLARE @MaNghiepVu1 INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'nghiepvu1'), @MaAdmin);
DECLARE @MaNghiepVu2 INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'nghiepvu2'), @MaNghiepVu1);
DECLARE @MaKeToan1   INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ketoan1'), @MaAdmin);
DECLARE @MaKeToan2   INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ketoan2'), @MaKeToan1);
DECLARE @MaThuNgan1  INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'thungan1'), @MaAdmin);
DECLARE @MaThuNgan2  INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'thungan2'), @MaThuNgan1);
DECLARE @MaKinhDoanh INT = ISNULL((SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'kinhdoanh1'), @MaAdmin);

/* ============================================================================
   2. BỔ SUNG KHU VỰC CẤP NƯỚC (TUYẾN ĐỌC T03..T06)
   ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM TuyenDoc WHERE MaTuyen = 'T03')
    INSERT INTO TuyenDoc (MaTuyen, TenTuyen, KhuVuc, MaNVPhuTrach, TrangThai)
    VALUES ('T03', N'Khu vực 03 - Đống Đa & Láng Hạ', N'Quận Đống Đa', @MaGhiSo3, 1);

IF NOT EXISTS (SELECT 1 FROM TuyenDoc WHERE MaTuyen = 'T04')
    INSERT INTO TuyenDoc (MaTuyen, TenTuyen, KhuVuc, MaNVPhuTrach, TrangThai)
    VALUES ('T04', N'Khu vực 04 - Hai Bà Trưng & Bách Khoa', N'Quận Hai Bà Trưng', @MaGhiSo4, 1);

IF NOT EXISTS (SELECT 1 FROM TuyenDoc WHERE MaTuyen = 'T05')
    INSERT INTO TuyenDoc (MaTuyen, TenTuyen, KhuVuc, MaNVPhuTrach, TrangThai)
    VALUES ('T05', N'Khu vực 05 - Tây Hồ & Xuân La', N'Quận Tây Hồ', @MaGhiSo1, 1);

IF NOT EXISTS (SELECT 1 FROM TuyenDoc WHERE MaTuyen = 'T06')
    INSERT INTO TuyenDoc (MaTuyen, TenTuyen, KhuVuc, MaNVPhuTrach, TrangThai)
    VALUES ('T06', N'Khu vực 06 - Thanh Xuân & Nguyễn Trãi', N'Quận Thanh Xuân', @MaGhiSo2, 1);

/* ============================================================================
   3. BỔ SUNG BIỂU GIÁ LỊCH SỬ NĂM 2025 (ĐỂ BẢNG GIÁ CÓ ĐỢT CŨ & ĐỢT ĐANG ÁP DỤNG)
   ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM BangGiaNuoc WHERE TenBangGia LIKE N'%2025%')
BEGIN
    INSERT INTO BangGiaNuoc (TenBangGia, NgayHieuLuc, TyLeVAT, TyLePhiBVMT, DangApDung, GhiChu)
    VALUES (N'Biểu giá nước sạch năm 2025 (Quyết định cũ - Đã hết hiệu lực)', '2025-01-01', 5.00, 10.00, 0, N'Lưu trữ lịch sử đối chiếu biểu giá năm 2025');

    DECLARE @MaBG2025 INT = SCOPE_IDENTITY();
    INSERT INTO ChiTietBacGia (MaBangGia, NhomDoiTuong, BacThu, TuMuc, DenMuc, DonGia) VALUES
    (@MaBG2025, 'SinhHoat',  1,  0,   10,  7500),
    (@MaBG2025, 'SinhHoat',  2, 10,   20,  8800),
    (@MaBG2025, 'SinhHoat',  3, 20,   30, 14500),
    (@MaBG2025, 'SinhHoat',  4, 30, NULL, 24000),
    (@MaBG2025, 'HanhChinh', 1,  0, NULL, 12000),
    (@MaBG2025, 'SanXuat',   1,  0, NULL, 14500),
    (@MaBG2025, 'KinhDoanh', 1,  0, NULL, 26500);
END

DECLARE @MaBangGiaActive INT = ISNULL(
    (SELECT TOP 1 MaBangGia FROM BangGiaNuoc WHERE DangApDung = 1 ORDER BY MaBangGia),
    (SELECT TOP 1 MaBangGia FROM BangGiaNuoc ORDER BY MaBangGia));

/* ============================================================================
   4. BỔ SUNG KỲ GHI CHỈ SỐ LỊCH SỬ (2026-06, 2026-07 -> ĐỦ 7 KỲ VẼ BIỂU ĐỒ)
   ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM KyGhiChiSo WHERE MaKy = '2026-06')
    INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
    VALUES ('2026-06', 6, 2026, '2026-06-01', '2026-06-30', '2026-07-15', 'DaChot');

IF NOT EXISTS (SELECT 1 FROM KyGhiChiSo WHERE MaKy = '2026-07')
    INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
    VALUES ('2026-07', 7, 2026, '2026-07-01', '2026-07-31', '2026-08-15', 'DaChot');

IF NOT EXISTS (SELECT 1 FROM KyGhiChiSo WHERE MaKy = '2026-08')
    INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
    VALUES ('2026-08', 8, 2026, '2026-08-01', '2026-08-31', '2026-09-15', 'DaChot');

IF NOT EXISTS (SELECT 1 FROM KyGhiChiSo WHERE MaKy = '2026-09')
    INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
    VALUES ('2026-09', 9, 2026, '2026-09-01', '2026-09-30', '2026-10-15', 'DaChot');

IF NOT EXISTS (SELECT 1 FROM KyGhiChiSo WHERE MaKy = '2026-10')
    INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
    VALUES ('2026-10', 10, 2026, '2026-10-01', '2026-10-31', '2026-11-15', 'DaChot');

IF NOT EXISTS (SELECT 1 FROM KyGhiChiSo WHERE MaKy = '2026-11')
    INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
    VALUES ('2026-11', 11, 2026, '2026-11-01', '2026-11-30', '2026-12-15', 'DaChot');

IF NOT EXISTS (SELECT 1 FROM KyGhiChiSo WHERE MaKy = '2026-12')
    INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
    VALUES ('2026-12', 12, 2026, '2026-12-01', '2026-12-31', '2027-01-15', 'DangMo');

/* ============================================================================
   5. BỔ SUNG 25 KHÁCH HÀNG MỚI (KH0011..KH0035 - ĐỦ 4 NHÓM ĐỐI TƯỢNG)
   - KH0033, KH0034, KH0035 là khách hàng mới ký hợp đồng CHƯA gắn đồng hồ
     để Bộ phận Nghiệp vụ mở "+ Gắn đồng hồ mới" có sẵn dữ liệu demo ngay!
   ============================================================================ */
DECLARE @NewKH TABLE (
    MaKH VARCHAR(20), HoTen NVARCHAR(100), DiaChi NVARCHAR(200), SoDienThoai VARCHAR(15),
    CCCD_MST VARCHAR(20), NhomDoiTuong VARCHAR(20), SoHo INT, MaTuyen VARCHAR(20),
    NgayDangKy DATE, TrangThai BIT
);

INSERT INTO @NewKH VALUES
('KH0011', N'Hoàng Văn Thái',                   N'34 Lý Thường Kiệt, Hoàn Kiếm',       '0912000011', '001084000011', 'SinhHoat',  1, 'T01', '2024-03-12', 1),
('KH0012', N'Đặng Thị Thu Hà',                  N'18 Ngõ 82 Chùa Láng, Đống Đa',       '0912000012', '001091000012', 'SinhHoat',  1, 'T03', '2024-03-20', 1),
('KH0013', N'Bùi Quang Huy (Nhà trọ sinh viên)',N'56 Tạ Quang Bửu, Hai Bà Trưng',     '0912000013', '001080000013', 'SinhHoat',  4, 'T04', '2024-04-05', 1),
('KH0014', N'Ngô Thanh Tùng',                   N'105 Láng Hạ, Đống Đa',               '0912000014', '001087000014', 'SinhHoat',  1, 'T03', '2024-04-18', 1),
('KH0015', N'Vũ Thị Ngọc Lan',                  N'22 Xuân La, Tây Hồ',                 '0912000015', '001093000015', 'SinhHoat',  1, 'T05', '2024-05-02', 1),
('KH0016', N'Đỗ Minh Quân (Chung cư mini)',     N'89 Nguyễn Trãi, Thanh Xuân',         '0912000016', '001079000016', 'SinhHoat',  5, 'T06', '2024-05-15', 1),
('KH0017', N'Trịnh Kim Chi',                    N'14 Phan Đình Phùng, Hoàn Kiếm',      '0912000017', '001095000017', 'SinhHoat',  1, 'T01', '2024-06-01', 1),
('KH0018', N'Lý Văn Hùng',                      N'73 Hoàng Quốc Việt, Cầu Giấy',       '0912000018', '001086000018', 'SinhHoat',  2, 'T02', '2024-06-20', 1),
('KH0019', N'Phan Thị Tuyết Mai',               N'41 Lê Thanh Nghị, Hai Bà Trưng',     '0912000019', '001089000019', 'SinhHoat',  1, 'T04', '2024-07-10', 1),
('KH0020', N'Đinh Xuân Trường',                 N'128 Thụy Khuê, Tây Hồ',              '0912000020', '001082000020', 'SinhHoat',  1, 'T05', '2024-08-05', 1),
('KH0021', N'Mai Quốc Khánh',                   N'64 Vũ Trọng Phụng, Thanh Xuân',      '0912000021', '001094000021', 'SinhHoat',  1, 'T06', '2024-09-12', 1),
('KH0022', N'Hồ Văn Sơn (Đã chuyển nhà)',       N'09 Ngõ Trạm, Hoàn Kiếm',             '0912000022', '001078000022', 'SinhHoat',  1, 'T01', '2024-02-10', 0),
('KH0023', N'Khách sạn Hồ Tây Palace',          N'168 Quảng An, Tây Hồ',               '0912000023', '0105556661',   'KinhDoanh', 1, 'T05', '2024-03-01', 1),
('KH0024', N'Siêu thị Mini WinMart+ Láng Hạ',   N'92 Láng Hạ, Đống Đa',                '0912000024', '0105556662',   'KinhDoanh', 1, 'T03', '2024-04-10', 1),
('KH0025', N'Cà phê Highlands Bách Khoa',       N'101 Trần Đại Nghĩa, Hai Bà Trưng',   '0912000025', '0105556663',   'KinhDoanh', 1, 'T04', '2024-05-22', 1),
('KH0026', N'Tiệm Giặt Là Sạch Tinh 24h',       N'210 Khương Đình, Thanh Xuân',        '0912000026', '0105556664',   'KinhDoanh', 1, 'T06', '2024-06-15', 1),
('KH0027', N'UBND Phường Bách Khoa',            N'30 Lê Thanh Nghị, Hai Bà Trưng',     '0912000027', '0106667771',   'HanhChinh', 1, 'T04', '2024-01-20', 1),
('KH0028', N'Trạm Y tế Phường Láng Hạ',         N'55 Chùa Láng, Đống Đa',              '0912000028', '0106667772',   'HanhChinh', 1, 'T03', '2024-02-15', 1),
('KH0029', N'Trường THPT Chu Văn An',           N'10 Thụy Khuê, Tây Hồ',               '0912000029', '0106667773',   'HanhChinh', 1, 'T05', '2024-01-25', 1),
('KH0030', N'Công ty Dệt May Thanh Xuân',       N'275 Nguyễn Trãi, Thanh Xuân',        '0912000030', '0107778881',   'SanXuat',   1, 'T06', '2024-03-08', 1),
('KH0031', N'Xưởng Bánh Kẹo Truyền Thống Bảo Minh', N'48 Xuân Đỉnh, Tây Hồ',          '0912000031', '0107778882',   'SanXuat',   1, 'T05', '2024-04-12', 1),
('KH0032', N'Cơ sở Nước đá Tinh Khiết Hà Thành',N'152 Giải Phóng, Hai Bà Trưng',      '0912000032', '0107778883',   'SanXuat',   1, 'T04', '2024-05-19', 1),
-- 3 Khách hàng mới đăng ký hợp đồng, chờ Bộ phận Nghiệp vụ gắn đồng hồ mới:
('KH0033', N'Vũ Hoàng Nam (Hồ sơ mới chờ lắp ĐH)',      N'27 Ngõ 165 Cầu Giấy, Cầu Giấy',      '0912000033', '001098000033', 'SinhHoat',  1, 'T02', '2026-12-20', 1),
('KH0034', N'Lương Thị Mai Hương (Hồ sơ mới chờ lắp ĐH)',N'15 Ngõ 42 Vũ Ngọc Phan, Đống Đa',   '0912000034', '001097000034', 'SinhHoat',  2, 'T03', '2026-12-22', 1),
('KH0035', N'Công ty TNHH Phần mềm Sao Khuê (Chờ lắp ĐH)',N'88 Tôn Thất Tùng, Đống Đa',        '0912000035', '0108889995',   'KinhDoanh', 1, 'T03', '2026-12-23', 1);

INSERT INTO KhachHang (MaKH, HoTen, DiaChi, SoDienThoai, CCCD_MST, NhomDoiTuong, SoHoDungChung, MaTuyen, NgayDangKy, TrangThai)
SELECT n.MaKH, n.HoTen, n.DiaChi, n.SoDienThoai, n.CCCD_MST, n.NhomDoiTuong, n.SoHo, n.MaTuyen, n.NgayDangKy, n.TrangThai
FROM @NewKH n
WHERE NOT EXISTS (SELECT 1 FROM KhachHang existing WHERE existing.MaKH = n.MaKH);

/* ============================================================================
   6. BỔ SUNG ĐỒNG HỒ NƯỚC & LỊCH SỬ THAY ĐỒNG HỒ GIỮA KỲ (PHẦN THÀNH VIÊN 3)
   - Bao gồm:
     + 4 đồng hồ cũ đã thay (DaThay) + 4 đồng hồ mới thay thế (DangDung)
     + 2 đồng hồ đang BỊ HỎNG (Hong) chờ lập biên bản thay mới (KH0019, KH0026)
     + Các đồng hồ Đang dùng (4 số, 5 số, 6 số) cho KH0011..KH0032
   ============================================================================ */
DECLARE @NewDH TABLE (
    SoSeri VARCHAR(30), MaKH VARCHAR(20), SoChuSo INT, NgayLap DATE, ChiSoDau INT, TrangThai VARCHAR(20)
);

INSERT INTO @NewDH VALUES
-- 4 đồng hồ cũ đã thay thế trong lịch sử (TrangThai = 'DaThay')
('DH-2022-C11', 'KH0011', 4, '2021-06-10',  0, 'DaThay'),
('DH-2022-C14', 'KH0014', 4, '2021-08-15',  0, 'DaThay'),
('DH-2023-C23', 'KH0023', 5, '2023-01-20',  0, 'DaThay'),
('DH-2023-C30', 'KH0030', 5, '2023-03-10',  0, 'DaThay'),
-- Đồng hồ hiện hữu cho KH0011..KH0032 (chỉ gắn nếu KH đó chưa có đồng hồ DangDung/Hong)
('DH-2026-011', 'KH0011', 5, '2026-09-10',  0, 'DangDung'),
('DH-2026-012', 'KH0012', 5, '2024-03-22',  0, 'DangDung'),
('DH-2026-013', 'KH0013', 5, '2024-04-06',  0, 'DangDung'),
('DH-2026-014', 'KH0014', 5, '2026-10-12',  0, 'DangDung'),
('DH-2026-015', 'KH0015', 5, '2024-05-03',  0, 'DangDung'),
('DH-2026-016', 'KH0016', 5, '2024-05-16',  0, 'DangDung'),
('DH-2026-017', 'KH0017', 4, '2024-06-02', 10, 'DangDung'),
('DH-2026-018', 'KH0018', 5, '2024-06-21',  0, 'DangDung'),
('DH-2026-019', 'KH0019', 5, '2024-07-12',  0, 'Hong'),      -- Đang BỊ HỎNG chờ thay!
('DH-2026-020', 'KH0020', 5, '2024-08-06',  0, 'DangDung'),
('DH-2026-021', 'KH0021', 5, '2024-09-14',  0, 'DangDung'),
('DH-2026-022', 'KH0022', 4, '2024-02-12',  0, 'DaThay'),    -- KH ngừng cấp nước
('DH-2026-023', 'KH0023', 6, '2026-11-05',  5, 'DangDung'),  -- Khách sạn đồng hồ 6 số
('DH-2026-024', 'KH0024', 5, '2024-04-11',  0, 'DangDung'),
('DH-2026-025', 'KH0025', 5, '2024-05-23',  0, 'DangDung'),
('DH-2026-026', 'KH0026', 5, '2024-06-16',  0, 'Hong'),      -- Đang BỊ HỎNG chờ thay!
('DH-2026-027', 'KH0027', 5, '2024-01-22',  0, 'DangDung'),
('DH-2026-028', 'KH0028', 5, '2024-02-16',  0, 'DangDung'),
('DH-2026-029', 'KH0029', 6, '2024-01-26',  0, 'DangDung'),
('DH-2026-030', 'KH0030', 6, '2026-12-03',  0, 'DangDung'),  -- Nhà máy đồng hồ 6 số mới thay T12
('DH-2026-031', 'KH0031', 5, '2024-04-14',  0, 'DangDung'),
('DH-2026-032', 'KH0032', 6, '2024-05-20',  0, 'DangDung');

INSERT INTO DongHoNuoc (SoSeri, MaKH, SoChuSoBoDem, NgayLapDat, ChiSoKhoiTao, TrangThai)
SELECT d.SoSeri, d.MaKH, d.SoChuSo, d.NgayLap, d.ChiSoDau, d.TrangThai
FROM @NewDH d
WHERE NOT EXISTS (SELECT 1 FROM DongHoNuoc ex WHERE ex.SoSeri = d.SoSeri)
  AND (d.TrangThai <> 'DangDung'
       OR NOT EXISTS (SELECT 1 FROM DongHoNuoc ex2 WHERE ex2.MaKH = d.MaKH AND ex2.TrangThai = 'DangDung'));

-- Bổ sung 4 biên bản LichSuThayDongHo phong phú
DECLARE @IdCu11 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2022-C11');
DECLARE @IdMoi11 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2026-011');
IF @IdCu11 IS NOT NULL AND @IdMoi11 IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM LichSuThayDongHo WHERE MaDongHoCu = @IdCu11)
BEGIN
    INSERT INTO LichSuThayDongHo (MaKH, MaKy, MaDongHoCu, ChiSoChotCu, MaDongHoMoi, ChiSoDauMoi, NgayThay, LyDo, MaNVThucHien)
    VALUES ('KH0011', '2026-09', @IdCu11, 3840, @IdMoi11, 0, '2026-09-10', N'Đồng hồ 4 số hết hạn kiểm định định kỳ 5 năm, nâng cấp lên đồng hồ 5 số', @MaNghiepVu1);
END

DECLARE @IdCu14 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2022-C14');
DECLARE @IdMoi14 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2026-014');
IF @IdCu14 IS NOT NULL AND @IdMoi14 IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM LichSuThayDongHo WHERE MaDongHoCu = @IdCu14)
BEGIN
    INSERT INTO LichSuThayDongHo (MaKH, MaKy, MaDongHoCu, ChiSoChotCu, MaDongHoMoi, ChiSoDauMoi, NgayThay, LyDo, MaNVThucHien)
    VALUES ('KH0014', '2026-10', @IdCu14, 4125, @IdMoi14, 0, '2026-10-12', N'Mặt kính đồng hồ bị nứt mờ do thi công vỉa hè, thay mới theo biên bản hiện trường', @MaNghiepVu2);
END

DECLARE @IdCu23 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2023-C23');
DECLARE @IdMoi23 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2026-023');
IF @IdCu23 IS NOT NULL AND @IdMoi23 IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM LichSuThayDongHo WHERE MaDongHoCu = @IdCu23)
BEGIN
    INSERT INTO LichSuThayDongHo (MaKH, MaKy, MaDongHoCu, ChiSoChotCu, MaDongHoMoi, ChiSoDauMoi, NgayThay, LyDo, MaNVThucHien)
    VALUES ('KH0023', '2026-11', @IdCu23, 18950, @IdMoi23, 5, '2026-11-05', N'Nâng cấp đồng hồ công suất lớn 6 chữ số cho Khách sạn Hồ Tây Palace', @MaNghiepVu1);
END

DECLARE @IdCu30 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2023-C30');
DECLARE @IdMoi30 INT = (SELECT MaDongHo FROM DongHoNuoc WHERE SoSeri = 'DH-2026-030');
IF @IdCu30 IS NOT NULL AND @IdMoi30 IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM LichSuThayDongHo WHERE MaDongHoCu = @IdCu30)
BEGIN
    INSERT INTO LichSuThayDongHo (MaKH, MaKy, MaDongHoCu, ChiSoChotCu, MaDongHoMoi, ChiSoDauMoi, NgayThay, LyDo, MaNVThucHien)
    VALUES ('KH0030', '2026-12', @IdCu30, 27400, @IdMoi30, 0, '2026-12-03', N'Đồng hồ cũ kẹt trục bánh răng đo lưu lượng lớn, thay đồng hồ công nghiệp 6 số', @MaNghiepVu1);
END

/* ============================================================================
   7. BỔ SUNG CHỈ SỐ NƯỚC ĐA KỲ (2026-06 ĐẾN 2026-12)
   - Các kỳ 2026-06..2026-11: Đã duyệt 100% để sinh Hóa đơn & Biểu đồ doanh thu 6 tháng liên tục
   - Kỳ 2026-12 (Đang mở):
     + 4 bản ghi DaDuyet chưa lập hóa đơn (để Kế toán vào bấm Phát hành hóa đơn)
     + 5 bản ghi ChoDuyet kèm Cảnh báo bất thường (để Nghiệp vụ vào Duyệt chỉ số bất thường)
     + Các khách hàng còn lại chưa ghi (để Nhân viên Ghi chỉ số vào Nhập chỉ số nước)
   ============================================================================ */
DECLARE @RawChiSo TABLE (
    MaKy VARCHAR(10), SoSeri VARCHAR(30), ChiSoCu INT, ChiSoMoi INT, SanLuong INT,
    TinhTrang VARCHAR(20), CanhBao BIT, TrangThaiDuyet VARCHAR(20),
    NgayGhi DATETIME, MaNVGhi INT, MaNVDuyet INT NULL, GhiChu NVARCHAR(250)
);

INSERT INTO @RawChiSo VALUES
-- Kỳ 2026-06
('2026-06', 'DH-0001',   1115, 1138,  23, 'BinhThuong', 0, 'DaDuyet', '2026-06-25 09:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-06', 'DH-0002',    645,  682,  37, 'BinhThuong', 0, 'DaDuyet', '2026-06-25 09:30:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-06', 'DH-0005',   2620, 2710,  90, 'BinhThuong', 0, 'DaDuyet', '2026-06-26 10:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-06', 'DH-0007',   7050, 7230, 180, 'BinhThuong', 0, 'DaDuyet', '2026-06-26 14:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-06', 'DH-2026-012',210,  228,  18, 'BinhThuong', 0, 'DaDuyet', '2026-06-26 15:00:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-06', 'DH-2026-013',540,  592,  52, 'BinhThuong', 0, 'DaDuyet', '2026-06-27 08:30:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-06', 'DH-2026-024',890,  945,  55, 'BinhThuong', 0, 'DaDuyet', '2026-06-27 09:30:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-06', 'DH-2026-027',1200, 1285, 85, 'BinhThuong', 0, 'DaDuyet', '2026-06-27 10:15:00', @MaGhiSo4, @MaNghiepVu1, NULL),

-- Kỳ 2026-07
('2026-07', 'DH-0001',   1138, 1164,  26, 'BinhThuong', 0, 'DaDuyet', '2026-07-25 09:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-07', 'DH-0002',    682,  724,  42, 'BinhThuong', 0, 'DaDuyet', '2026-07-25 09:30:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-07', 'DH-0005',   2710, 2805,  95, 'BinhThuong', 0, 'DaDuyet', '2026-07-26 10:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-07', 'DH-0007',   7230, 7420, 190, 'BinhThuong', 0, 'DaDuyet', '2026-07-26 14:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-07', 'DH-2026-012',228,  248,  20, 'BinhThuong', 0, 'DaDuyet', '2026-07-26 15:00:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-07', 'DH-2026-013',592,  648,  56, 'BinhThuong', 0, 'DaDuyet', '2026-07-27 08:30:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-07', 'DH-2026-016',910,  978,  68, 'BinhThuong', 0, 'DaDuyet', '2026-07-27 09:00:00', @MaGhiSo2, @MaNghiepVu2, NULL),
('2026-07', 'DH-2026-024',945, 1005,  60, 'BinhThuong', 0, 'DaDuyet', '2026-07-27 09:30:00', @MaGhiSo3, @MaNghiepVu1, NULL),
('2026-07', 'DH-2026-029',3100, 3260,160, 'BinhThuong', 0, 'DaDuyet', '2026-07-27 11:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),

-- Kỳ 2026-08
('2026-08', 'DH-0001',   1164, 1190,  26, 'BinhThuong', 0, 'DaDuyet', '2026-08-25 09:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-08', 'DH-0002',    724,  762,  38, 'BinhThuong', 0, 'DaDuyet', '2026-08-25 09:30:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-08', 'DH-0005',   2805, 2905, 100, 'BinhThuong', 0, 'DaDuyet', '2026-08-26 10:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-08', 'DH-0007',   7420, 7610, 190, 'BinhThuong', 0, 'DaDuyet', '2026-08-26 14:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-08', 'DH-2026-012',248,  267,  19, 'BinhThuong', 0, 'DaDuyet', '2026-08-26 15:00:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-08', 'DH-2026-013',648,  702,  54, 'BinhThuong', 0, 'DaDuyet', '2026-08-27 08:30:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-08', 'DH-2026-016',978, 1042,  64, 'BinhThuong', 0, 'DaDuyet', '2026-08-27 09:00:00', @MaGhiSo2, @MaNghiepVu2, NULL),
('2026-08', 'DH-2026-025',1150, 1235, 85, 'BinhThuong', 0, 'DaDuyet', '2026-08-27 10:00:00', @MaGhiSo4, @MaNghiepVu1, NULL),
('2026-08', 'DH-2026-029',3260, 3410,150, 'BinhThuong', 0, 'DaDuyet', '2026-08-27 11:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-08', 'DH-2026-031',4200, 4370,170, 'BinhThuong', 0, 'DaDuyet', '2026-08-28 08:45:00', @MaGhiSo1, @MaNghiepVu1, NULL),

-- Kỳ 2026-09
('2026-09', 'DH-0001',   1190, 1215,  25, 'BinhThuong', 0, 'DaDuyet', '2026-09-25 09:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-09', 'DH-0002',    762,  800,  38, 'BinhThuong', 0, 'DaDuyet', '2026-09-25 09:30:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-09', 'DH-0005',   2905, 3000,  95, 'BinhThuong', 0, 'DaDuyet', '2026-09-26 10:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-09', 'DH-0007',   7610, 7805, 195, 'BinhThuong', 0, 'DaDuyet', '2026-09-26 14:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-09', 'DH-2026-011',  0,   21,  21, 'ThayMoi',    0, 'DaDuyet', '2026-09-26 14:30:00', @MaGhiSo1, @MaNghiepVu1, N'Kỳ đầu sau thay đồng hồ mới'),
('2026-09', 'DH-2026-012',267,  285,  18, 'BinhThuong', 0, 'DaDuyet', '2026-09-26 15:00:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-09', 'DH-2026-013',702,  758,  56, 'BinhThuong', 0, 'DaDuyet', '2026-09-27 08:30:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-09', 'DH-2026-015',310,  326,  16, 'BinhThuong', 0, 'DaDuyet', '2026-09-27 08:50:00', @MaGhiSo1, @MaNghiepVu2, NULL),
('2026-09', 'DH-2026-016',1042, 1110, 68, 'BinhThuong', 0, 'DaDuyet', '2026-09-27 09:00:00', @MaGhiSo2, @MaNghiepVu2, NULL),
('2026-09', 'DH-2026-019',410,  428,  18, 'BinhThuong', 0, 'DaDuyet', '2026-09-27 09:20:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-09', 'DH-2026-024',1005, 1063, 58, 'BinhThuong', 0, 'DaDuyet', '2026-09-27 09:40:00', @MaGhiSo3, @MaNghiepVu1, NULL),
('2026-09', 'DH-2026-025',1235, 1325, 90, 'BinhThuong', 0, 'DaDuyet', '2026-09-27 10:00:00', @MaGhiSo4, @MaNghiepVu1, NULL),
('2026-09', 'DH-2026-029',3410, 3590,180, 'BinhThuong', 0, 'DaDuyet', '2026-09-27 11:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-09', 'DH-2026-031',4370, 4550,180, 'BinhThuong', 0, 'DaDuyet', '2026-09-28 08:45:00', @MaGhiSo1, @MaNghiepVu1, NULL),

-- Kỳ 2026-10
('2026-10', 'DH-0001',   1215, 1240,  25, 'BinhThuong', 0, 'DaDuyet', '2026-10-25 09:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-10', 'DH-0005',   3000, 3100, 100, 'BinhThuong', 0, 'DaDuyet', '2026-10-26 10:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-10', 'DH-0006',   4390, 4500, 110, 'BinhThuong', 0, 'DaDuyet', '2026-10-26 11:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-10', 'DH-0007',   7805, 8000, 195, 'BinhThuong', 0, 'DaDuyet', '2026-10-26 14:00:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-011', 21,   44,  23, 'BinhThuong', 0, 'DaDuyet', '2026-10-26 14:30:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-012',285,  304,  19, 'BinhThuong', 0, 'DaDuyet', '2026-10-26 15:00:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-10', 'DH-2026-013',758,  812,  54, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 08:30:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-10', 'DH-2026-014',  0,   19,  19, 'ThayMoi',    0, 'DaDuyet', '2026-10-27 08:40:00', @MaGhiSo3, @MaNghiepVu2, N'Đồng hồ mới thay giữa kỳ T10'),
('2026-10', 'DH-2026-015',326,  343,  17, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 08:50:00', @MaGhiSo1, @MaNghiepVu2, NULL),
('2026-10', 'DH-2026-016',1110, 1182, 72, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 09:00:00', @MaGhiSo2, @MaNghiepVu2, NULL),
('2026-10', 'DH-2026-017',9955, 9972, 17, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 09:10:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-018',520,  551,  31, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 09:15:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-019',428,  448,  20, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 09:20:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-10', 'DH-2026-024',1063, 1125, 62, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 09:40:00', @MaGhiSo3, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-025',1325, 1410, 85, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 10:00:00', @MaGhiSo4, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-027',1285, 1380, 95, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 10:30:00', @MaGhiSo4, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-029',3590, 3775,185, 'BinhThuong', 0, 'DaDuyet', '2026-10-27 11:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-031',4550, 4740,190, 'BinhThuong', 0, 'DaDuyet', '2026-10-28 08:45:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-10', 'DH-2026-032',6100, 6340,240, 'BinhThuong', 0, 'DaDuyet', '2026-10-28 09:15:00', @MaGhiSo4, @MaNghiepVu1, NULL),

-- Kỳ 2026-11
('2026-11', 'DH-2026-011', 44,   68,  24, 'BinhThuong', 0, 'DaDuyet', '2026-11-25 14:30:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-012',304,  324,  20, 'BinhThuong', 0, 'DaDuyet', '2026-11-25 15:00:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-11', 'DH-2026-013',812,  870,  58, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 08:30:00', @MaGhiSo4, @MaNghiepVu2, N'Nhà trọ 4 hộ dùng chung'),
('2026-11', 'DH-2026-014', 19,   41,  22, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 08:40:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-11', 'DH-2026-015',343,  361,  18, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 08:50:00', @MaGhiSo1, @MaNghiepVu2, NULL),
('2026-11', 'DH-2026-016',1182, 1257, 75, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 09:00:00', @MaGhiSo2, @MaNghiepVu2, N'Chung cư mini 5 hộ'),
('2026-11', 'DH-2026-017',9972, 9990, 18, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 09:10:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-018',551,  585,  34, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 09:15:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-019',448,  470,  22, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 09:20:00', @MaGhiSo4, @MaNghiepVu2, NULL),
('2026-11', 'DH-2026-020',290,  312,  22, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 09:25:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-021',180,  205,  25, 'BinhThuong', 0, 'DaDuyet', '2026-11-26 09:30:00', @MaGhiSo2, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-023',  5,  325, 320, 'ThayMoi',    0, 'DaDuyet', '2026-11-27 09:00:00', @MaGhiSo1, @MaNghiepVu1, N'Khách sạn Hồ Tây Palace'),
('2026-11', 'DH-2026-024',1125, 1190, 65, 'BinhThuong', 0, 'DaDuyet', '2026-11-27 09:40:00', @MaGhiSo3, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-025',1410, 1505, 95, 'BinhThuong', 0, 'DaDuyet', '2026-11-27 10:00:00', @MaGhiSo4, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-026',740,  810,  70, 'BinhThuong', 0, 'DaDuyet', '2026-11-27 10:15:00', @MaGhiSo2, @MaNghiepVu2, NULL),
('2026-11', 'DH-2026-027',1380, 1480,100, 'BinhThuong', 0, 'DaDuyet', '2026-11-27 10:30:00', @MaGhiSo4, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-028',610,  665,  55, 'BinhThuong', 0, 'DaDuyet', '2026-11-27 10:45:00', @MaGhiSo3, @MaNghiepVu2, NULL),
('2026-11', 'DH-2026-029',3775, 3965,190, 'BinhThuong', 0, 'DaDuyet', '2026-11-27 11:00:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-031',4740, 4940,200, 'BinhThuong', 0, 'DaDuyet', '2026-11-28 08:45:00', @MaGhiSo1, @MaNghiepVu1, NULL),
('2026-11', 'DH-2026-032',6340, 6590,250, 'BinhThuong', 0, 'DaDuyet', '2026-11-28 09:15:00', @MaGhiSo4, @MaNghiepVu1, NULL),

-- Kỳ 2026-12 (Đang mở):
-- Nhóm A: 4 bản ghi ĐÃ DUYỆT nhưng CHƯA lập hóa đơn -> để Kế toán demo bấm Phát hành Hóa đơn ngay!
('2026-12', 'DH-0002',    888,  939,  51, 'BinhThuong', 0, 'DaDuyet',  '2026-12-20 08:30:00', @MaGhiSo2, @MaNghiepVu1, N'Đã duyệt - Chờ Kế toán phát hành HĐ'),
('2026-12', 'DH-0005',   3200, 3310, 110, 'BinhThuong', 0, 'DaDuyet',  '2026-12-20 09:15:00', @MaGhiSo2, @MaNghiepVu1, N'Nhà hàng Sen Vàng kỳ T12'),
('2026-12', 'DH-2026-011', 68,   91,  23, 'BinhThuong', 0, 'DaDuyet',  '2026-12-21 08:45:00', @MaGhiSo1, @MaNghiepVu1, N'Đã kiểm duyệt hợp lệ'),
('2026-12', 'DH-2026-023',325,  665, 340, 'BinhThuong', 0, 'DaDuyet',  '2026-12-21 10:00:00', @MaGhiSo1, @MaNghiepVu1, N'Khách sạn Hồ Tây Palace kỳ cao điểm cuối năm'),

-- Nhóm B: 5 bản ghi CHỜ DUYỆT & BẤT THƯỜNG -> để Bộ phận Nghiệp vụ demo màn Duyệt chỉ số bất thường!
('2026-12', 'DH-2026-012',324,  412,  88, 'BinhThuong', 1, 'ChoDuyet', '2026-12-22 09:00:00', @MaGhiSo3, NULL, N'Cảnh báo: Sản lượng tăng đột biến >300% so với BQ 3 kỳ (nghi rò rỉ bồn ngầm)'),
('2026-12', 'DH-2026-017',9990,  16,  26, 'TranVong',   1, 'ChoDuyet', '2026-12-22 09:40:00', @MaGhiSo1, NULL, N'Đồng hồ 4 số tràn vòng qua mốc 9999 -> 0016 (SL = 26 m3)'),
('2026-12', 'DH-2026-019',470,  470,  20, 'Hong',       1, 'ChoDuyet', '2026-12-22 10:20:00', @MaGhiSo4, NULL, N'Đồng hồ kẹt kim - Hệ thống tự ấn định BQ 3 kỳ gần nhất = 20 m3'),
('2026-12', 'DH-2026-020',312,  312,   0, 'VangNha',    1, 'ChoDuyet', '2026-12-22 11:00:00', @MaGhiSo1, NULL, N'Chủ hộ đi công tác dài ngày khóa cổng, tạm ghi sản lượng 0 m3'),
('2026-12', 'DH-2026-025',1505, 1745,240, 'BinhThuong', 1, 'ChoDuyet', '2026-12-23 08:30:00', @MaGhiSo4, NULL, N'Quán cà phê tăng vọt lượng khách dịp lễ Noel (>250% BQ)');

INSERT INTO ChiSoNuoc (MaKy, MaDongHo, ChiSoCu, ChiSoMoi, SanLuongTieuThu, TinhTrangDongHo, CanhBaoBatThuong, TrangThaiDuyet, NgayGhi, MaNVGhi, MaNVDuyet, GhiChu)
SELECT r.MaKy, dh.MaDongHo, r.ChiSoCu, r.ChiSoMoi, r.SanLuong, r.TinhTrang, r.CanhBao, r.TrangThaiDuyet, r.NgayGhi, r.MaNVGhi, r.MaNVDuyet, r.GhiChu
FROM @RawChiSo r
INNER JOIN DongHoNuoc dh ON dh.SoSeri = r.SoSeri
WHERE NOT EXISTS (
    SELECT 1 FROM ChiSoNuoc ex WHERE ex.MaKy = r.MaKy AND ex.MaDongHo = dh.MaDongHo
);

/* ============================================================================
   8. TỰ ĐỘNG PHÁT HÀNH HÓA ĐƠN & CHI TIẾT BẬC THANG CHUẨN 100% THUẬT TOÁN LŨY TIẾN
      CHO TOÀN BỘ CHỈ SỐ ĐÃ DUYỆT CỦA CÁC KỲ ĐÃ CHỐT (2026-06 .. 2026-11)
   ============================================================================ */
DECLARE @CurMaChiSo INT, @CurMaKy VARCHAR(10), @CurMaKH VARCHAR(20), @CurNhom VARCHAR(20),
        @CurSoHo INT, @CurSanLuong INT, @CurNgayGhi DATETIME;

DECLARE cur_hd CURSOR LOCAL FAST_FORWARD FOR
SELECT cs.MaChiSo, cs.MaKy, kh.MaKH, kh.NhomDoiTuong, kh.SoHoDungChung, cs.SanLuongTieuThu, cs.NgayGhi
FROM ChiSoNuoc cs
INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
WHERE cs.TrangThaiDuyet = 'DaDuyet'
  AND cs.MaKy IN ('2026-06', '2026-07', '2026-08', '2026-09', '2026-10', '2026-11')
  AND NOT EXISTS (
      SELECT 1 FROM HoaDon hd WHERE hd.MaChiSo = cs.MaChiSo AND hd.TrangThaiThanhToan <> 'DaHuy'
  )
ORDER BY cs.MaKy ASC, cs.MaChiSo ASC;

OPEN cur_hd;
FETCH NEXT FROM cur_hd INTO @CurMaChiSo, @CurMaKy, @CurMaKH, @CurNhom, @CurSoHo, @CurSanLuong, @CurNgayGhi;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @Prefix VARCHAR(12) = 'HD' + REPLACE(@CurMaKy, '-', '');
    DECLARE @NextSeq INT = ISNULL((
        SELECT MAX(CAST(RIGHT(MaHoaDon, 4) AS INT))
        FROM HoaDon
        WHERE MaHoaDon LIKE @Prefix + '[0-9][0-9][0-9][0-9]'
    ), 0) + 1;
    DECLARE @NewMaHD VARCHAR(20) = @Prefix + RIGHT('0000' + CAST(@NextSeq AS VARCHAR(10)), 4);

    DECLARE @TienNuoc DECIMAL(18,0) = 0;
    DECLARE @Bac TABLE (BacThu INT, TuMuc INT, DenMuc INT NULL, SLBac INT, DonGia DECIMAL(18,0), ThanhTien DECIMAL(18,0));
    DELETE FROM @Bac;

    IF @CurNhom = 'SinhHoat'
    BEGIN
        DECLARE @M1 INT = 10 * @CurSoHo, @M2 INT = 20 * @CurSoHo, @M3 INT = 30 * @CurSoHo;
        DECLARE @ConLai INT = @CurSanLuong;

        -- Bậc 1
        DECLARE @SL1 INT = CASE WHEN @ConLai > @M1 THEN @M1 ELSE @ConLai END;
        IF @SL1 > 0 OR @CurSanLuong = 0
        BEGIN
            INSERT INTO @Bac VALUES (1, 0, @M1, @SL1, 8500, CAST(@SL1 AS DECIMAL(18,0)) * 8500);
            SET @ConLai = @ConLai - @SL1;
        END
        -- Bậc 2
        IF @ConLai > 0
        BEGIN
            DECLARE @Span2 INT = @M2 - @M1;
            DECLARE @SL2 INT = CASE WHEN @ConLai > @Span2 THEN @Span2 ELSE @ConLai END;
            INSERT INTO @Bac VALUES (2, @M1, @M2, @SL2, 9900, CAST(@SL2 AS DECIMAL(18,0)) * 9900);
            SET @ConLai = @ConLai - @SL2;
        END
        -- Bậc 3
        IF @ConLai > 0
        BEGIN
            DECLARE @Span3 INT = @M3 - @M2;
            DECLARE @SL3 INT = CASE WHEN @ConLai > @Span3 THEN @Span3 ELSE @ConLai END;
            INSERT INTO @Bac VALUES (3, @M2, @M3, @SL3, 16000, CAST(@SL3 AS DECIMAL(18,0)) * 16000);
            SET @ConLai = @ConLai - @SL3;
        END
        -- Bậc 4
        IF @ConLai > 0
        BEGIN
            INSERT INTO @Bac VALUES (4, @M3, NULL, @ConLai, 27000, CAST(@ConLai AS DECIMAL(18,0)) * 27000);
        END
    END
    ELSE
    BEGIN
        DECLARE @DonGiaNhom DECIMAL(18,0) = CASE @CurNhom
            WHEN 'HanhChinh' THEN 13500
            WHEN 'SanXuat'   THEN 16000
            ELSE 29000
        END;
        INSERT INTO @Bac VALUES (1, 0, NULL, @CurSanLuong, @DonGiaNhom, CAST(@CurSanLuong AS DECIMAL(18,0)) * @DonGiaNhom);
    END

    SELECT @TienNuoc = ISNULL(SUM(ThanhTien), 0) FROM @Bac;
    DECLARE @VAT DECIMAL(18,0)  = ROUND(@TienNuoc * 0.05, 0);
    DECLARE @BVMT DECIMAL(18,0) = ROUND(@TienNuoc * 0.10, 0);
    DECLARE @Tong DECIMAL(18,0) = @TienNuoc + @VAT + @BVMT;

    -- Phân bổ trạng thái thanh toán tự nhiên:
    -- Các kỳ 06..09 hầu hết đã thu (trừ 2 hóa đơn tồn nợ quá hạn lâu ngày của KH0016, KH0026),
    -- Kỳ 10 & 11 khoảng 70% đã thu, 30% chưa thu (tạo danh sách Công nợ quá hạn & Quầy thu ngân phong phú)
    DECLARE @TrangThaiHD VARCHAR(20) = 'DaThu';
    IF (@CurMaKy = '2026-09' AND @CurMaKH IN ('KH0016'))
       OR (@CurMaKy = '2026-10' AND @CurMaKH IN ('KH0013', 'KH0018', 'KH0025'))
       OR (@CurMaKy = '2026-11' AND @CurMaKH IN ('KH0012', 'KH0015', 'KH0019', 'KH0021', 'KH0024', 'KH0028', 'KH0032'))
    BEGIN
        SET @TrangThaiHD = 'ChuaThu';
    END

    DECLARE @NgayLapHD DATETIME = DATEADD(DAY, 1, @CurNgayGhi);
    DECLARE @NVLap INT = CASE WHEN @CurMaChiSo % 2 = 0 THEN @MaKeToan1 ELSE @MaKeToan2 END;

    INSERT INTO HoaDon (
        MaHoaDon, MaChiSo, MaKy, MaKH, MaBangGia, NhomDoiTuongTaiKy, SoHoTaiKy,
        TongSanLuong, TienNuocChuaThue, TienVAT, TienPhiBVMT, TongTien,
        TrangThaiThanhToan, NgayLap, MaNVLap
    )
    VALUES (
        @NewMaHD, @CurMaChiSo, @CurMaKy, @CurMaKH, @MaBangGiaActive, @CurNhom, @CurSoHo,
        @CurSanLuong, @TienNuoc, @VAT, @BVMT, @Tong,
        @TrangThaiHD, @NgayLapHD, @NVLap
    );

    INSERT INTO ChiTietHoaDon (MaHoaDon, BacThu, TuMuc, DenMuc, SanLuongBac, DonGiaApDung, ThanhTien)
    SELECT @NewMaHD, BacThu, TuMuc, DenMuc, SLBac, DonGia, ThanhTien FROM @Bac;

    IF @TrangThaiHD = 'DaThu' AND @Tong > 0
    BEGIN
        DECLARE @HinhThuc VARCHAR(20) = CASE WHEN @CurMaChiSo % 3 = 0 THEN 'TienMat' ELSE 'ChuyenKhoan' END;
        DECLARE @ThuNgan INT = CASE WHEN @CurMaChiSo % 2 = 0 THEN @MaThuNgan1 ELSE @MaThuNgan2 END;
        DECLARE @GhiChuThu NVARCHAR(200) = CASE WHEN @HinhThuc = 'TienMat'
            THEN N'Thu tiền mặt trực tiếp tại quầy giao dịch'
            ELSE N'Khách thanh toán chuyển khoản QR ngân hàng'
        END;

        INSERT INTO ThanhToan (MaHoaDon, NgayThu, SoTienThu, HinhThucThu, MaThuNgan, GhiChu)
        VALUES (@NewMaHD, DATEADD(DAY, 3, @NgayLapHD), @Tong, @HinhThuc, @ThuNgan, @GhiChuThu);
    END

    FETCH NEXT FROM cur_hd INTO @CurMaChiSo, @CurMaKy, @CurMaKH, @CurNhom, @CurSoHo, @CurSanLuong, @CurNgayGhi;
END

CLOSE cur_hd;
DEALLOCATE cur_hd;

-- Thêm 1 hóa đơn ĐÃ HỦY mẫu (và đã phát hành lại hóa đơn đúng ở trên) để bảng Hóa đơn có đủ cả 3 nhãn Đã thu / Chưa thu / Đã hủy
IF NOT EXISTS (SELECT 1 FROM HoaDon WHERE MaHoaDon = 'HD2026119999')
BEGIN
    DECLARE @SampleChiSo INT = (SELECT TOP 1 MaChiSo FROM ChiSoNuoc WHERE MaKy = '2026-11' ORDER BY MaChiSo DESC);
    DECLARE @SampleKH VARCHAR(20) = (
        SELECT kh.MaKH FROM ChiSoNuoc cs JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo JOIN KhachHang kh ON dh.MaKH = kh.MaKH
        WHERE cs.MaChiSo = @SampleChiSo
    );
    IF @SampleChiSo IS NOT NULL AND @SampleKH IS NOT NULL
    BEGIN
        INSERT INTO HoaDon (
            MaHoaDon, MaChiSo, MaKy, MaKH, MaBangGia, NhomDoiTuongTaiKy, SoHoTaiKy,
            TongSanLuong, TienNuocChuaThue, TienVAT, TienPhiBVMT, TongTien,
            TrangThaiThanhToan, NgayLap, MaNVLap, LyDoHuy
        )
        VALUES (
            'HD2026119999', @SampleChiSo, '2026-11', @SampleKH, @MaBangGiaActive, 'SinhHoat', 1,
            30, 344000, 17200, 34400, 395600,
            'DaHuy', '2026-11-28 08:10:00', @MaKeToan1, N'Hủy phiếu nháp sai nhóm đối tượng để phát hành lại hóa đơn chuẩn'
        );
    END
END

/* ============================================================================
   9. BỔ SUNG NHẬT KÝ HỆ THỐNG (AUDIT LOG ĐA VAI TRÒ SINH ĐỘNG)
   ============================================================================ */
IF (SELECT COUNT(*) FROM NhatKyHeThong) < 15
BEGIN
    INSERT INTO NhatKyHeThong (MaND, ThoiGian, HanhDong, BangTacDong, MaBanGhi, NoiDungChiTiet) VALUES
    (@MaAdmin,     '2026-12-01 08:05:00', 'THEM_TUYENDOC',  'TuyenDoc',         'T03..T06',     N'Mở rộng thêm 4 khu vực cấp nước Đống Đa, Hai Bà Trưng, Tây Hồ, Thanh Xuân'),
    (@MaKinhDoanh, '2026-12-02 09:20:00', 'THEM_KHACHHANG', 'KhachHang',        'KH0023',       N'Ký hợp đồng cấp nước mới cho Khách sạn Hồ Tây Palace (Nhóm Kinh doanh dịch vụ)'),
    (@MaNghiepVu1, '2026-12-03 10:15:00', 'THAY_DONG_HO',   'LichSuThayDongHo', 'KH0030',       N'Lập biên bản thay đồng hồ công nghiệp 6 số DH-2026-030 cho Công ty Dệt May Thanh Xuân'),
    (@MaNghiepVu2, '2026-12-15 14:10:00', 'BAO_HONG_DONGHO','DongHoNuoc',       'DH-2026-019',  N'Ghi nhận đồng hồ DH-2026-019 (KH0019 - Phan Thị Tuyết Mai) bị kẹt kim chờ thay thế'),
    (@MaNghiepVu1, '2026-12-16 08:00:00', 'MO_KY_GHI',      'KyGhiChiSo',       '2026-12',      N'Mở kỳ ghi chỉ số tháng 12/2026 (Hạn thanh toán: 15/01/2027)'),
    (@MaGhiSo3,    '2026-12-22 09:02:00', 'GHI_CHI_SO',     'ChiSoNuoc',        '2026-12',      N'Nhập chỉ số kỳ 2026-12 khu vực Đống Đa - phát hiện 1 cảnh báo tăng đột biến chờ duyệt'),
    (@MaKeToan1,   '2026-12-22 15:30:00', 'HUY_HOA_DON',    'HoaDon',           'HD2026119999', N'Hủy hóa đơn lập nhầm nhóm đối tượng và phát hành lại hóa đơn chuẩn'),
    (@MaThuNgan1,  '2026-12-23 10:45:00', 'DOI_SOAT_QUY',   'ThanhToan',        '2026-11',      N'Đối soát sổ quỹ thu ngân kỳ 2026-11 khớp 100% biên lai tiền mặt & chuyển khoản'),
    (@MaKinhDoanh, '2026-12-23 16:00:00', 'THEM_KHACHHANG', 'KhachHang',        'KH0035',       N'Tiếp nhận hồ sơ đăng ký lắp mới cho Công ty TNHH Phần mềm Sao Khuê (chờ gắn đồng hồ)');
END

COMMIT TRANSACTION;
GO

/* ---------------- TỔNG KẾT SỐ LƯỢNG DỮ LIỆU SAU KHI NẠP ---------------- */
SELECT N'1. Người dùng (NguoiDung)'          AS [Bảng dữ liệu], COUNT(*) AS [Tổng số bản ghi] FROM NguoiDung
UNION ALL SELECT N'2. Khu vực cấp nước (TuyenDoc)',             COUNT(*) FROM TuyenDoc
UNION ALL SELECT N'3. Khách hàng (KhachHang)',                  COUNT(*) FROM KhachHang
UNION ALL SELECT N'4. Đồng hồ nước (DongHoNuoc)',               COUNT(*) FROM DongHoNuoc
UNION ALL SELECT N'5. Lịch sử thay ĐH (LichSuThayDongHo)',      COUNT(*) FROM LichSuThayDongHo
UNION ALL SELECT N'6. Biểu giá nước (BangGiaNuoc)',             COUNT(*) FROM BangGiaNuoc
UNION ALL SELECT N'7. Kỳ ghi chỉ số (KyGhiChiSo)',              COUNT(*) FROM KyGhiChiSo
UNION ALL SELECT N'8. Chỉ số nước (ChiSoNuoc)',                 COUNT(*) FROM ChiSoNuoc
UNION ALL SELECT N'9. Hóa đơn tiền nước (HoaDon)',              COUNT(*) FROM HoaDon
UNION ALL SELECT N'10. Chi tiết bậc thang HĐ (ChiTietHoaDon)',  COUNT(*) FROM ChiTietHoaDon
UNION ALL SELECT N'11. Phiếu thu thanh toán (ThanhToan)',       COUNT(*) FROM ThanhToan
UNION ALL SELECT N'12. Nhật ký hệ thống (NhatKyHeThong)',       COUNT(*) FROM NhatKyHeThong;
GO
