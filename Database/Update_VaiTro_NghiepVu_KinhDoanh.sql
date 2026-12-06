/* ============================================================================
   SCRIPT CẬP NHẬT PHÂN QUYỀN 6 ACTOR (CHẠY TRÊN SSMS - KHÔNG MẤT DỮ LIỆU CŨ)
   - Bổ sung 2 vai trò mới: 'NghiepVu' (Bộ phận Nghiệp vụ) & 'KinhDoanh' (Bộ phận Kinh doanh)
   - Giữ nguyên toàn bộ 13 bảng, Khách hàng, Đồng hồ, Chỉ số, Hóa đơn & Phiếu thu hiện có
   - Bổ sung tài khoản mẫu: nghiepvu1 / 123456 và kinhdoanh1 / 123456
   ============================================================================ */

USE QuanLyTienNuoc;
GO

SET NOCOUNT ON;
GO

-- 1. Gỡ bỏ ràng buộc CHECK VaiTro cũ trên bảng NguoiDung (hỗ trợ cả tên tường minh hoặc tên tự sinh)
DECLARE @ConstraintName NVARCHAR(200);
SELECT @ConstraintName = dc.name
FROM sys.check_constraints dc
INNER JOIN sys.columns c
    ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
WHERE dc.parent_object_id = OBJECT_ID(N'dbo.NguoiDung')
  AND c.name = N'VaiTro';

IF @ConstraintName IS NOT NULL
BEGIN
    EXEC(N'ALTER TABLE dbo.NguoiDung DROP CONSTRAINT [' + @ConstraintName + N'];');
END
GO

-- 2. Tạo lại ràng buộc CHECK chuẩn 6 vai trò của Công ty Cấp nước sạch
ALTER TABLE dbo.NguoiDung
ADD CONSTRAINT CK_NguoiDung_VaiTro
CHECK (VaiTro IN ('Admin', 'GhiChiSo', 'NghiepVu', 'KinhDoanh', 'KeToan', 'ThuNgan'));
GO

-- 3. Bổ sung tài khoản mẫu cho Bộ phận Nghiệp vụ và Bộ phận Kinh doanh (Mật khẩu SHA-256 của '123456')
IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE TenDangNhap = 'nghiepvu1')
BEGIN
    INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai)
    VALUES (
        'nghiepvu1',
        '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',
        N'Lê Văn Nghiệp Vụ',
        '0901000006',
        'nghiepvu1@capnuoc.vn',
        'NghiepVu',
        1
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE TenDangNhap = 'kinhdoanh1')
BEGIN
    INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai)
    VALUES (
        'kinhdoanh1',
        '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',
        N'Đỗ Thị Kinh Doanh',
        '0901000007',
        'kinhdoanh1@capnuoc.vn',
        'KinhDoanh',
        1
    );
END
GO

-- 4. Kiểm tra lại danh sách tài khoản sau khi cập nhật
SELECT MaND, TenDangNhap, HoTen, VaiTro, Email, TrangThai
FROM dbo.NguoiDung
ORDER BY MaND ASC;
GO
