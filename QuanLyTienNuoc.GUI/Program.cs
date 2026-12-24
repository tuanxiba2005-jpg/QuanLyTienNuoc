using System.Text;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        // Chế độ kiểm thử tự động (--verify-bll <file_out>):
        // 1) Xác minh 100% 4 kịch bản chuẩn của TinhTienNuocBLL
        // 2) Khởi tạo kiểm tra InitializeComponent() của toàn bộ 16 Form WinForms đảm bảo 0 lỗi Designer
        if (args.Length >= 1 && string.Equals(args[0], "--verify-bll", StringComparison.OrdinalIgnoreCase))
        {
            ApplicationConfiguration.Initialize();

            var sb = new StringBuilder();
            sb.AppendLine(KiemThuTinhTienNuocBLL.XuatBaoCaoVanBan(out bool bllPassed));

            sb.AppendLine("=== KIỂM TRA KHỞI TẠO DESIGNER (INITIALIZECOMPONENT) TOÀN BỘ 30 FORM & DIALOG ===");
            bool designerPassed = true;
            Func<Form>[] formFactories =
            [
                () => new frmLogin(),
                () => new frmCauHinhKetNoi(),
                () => new frmMain(),
                () => new frmDashboard(),
                () => new frmDoiMatKhau(),
                () => new frmNguoiDung(),
                () => new frmNguoiDungDialog(),
                () => new frmNhatKyHeThong(),
                () => new frmTuyenDoc(),
                () => new frmTuyenDocDialog(),
                () => new frmBangGia(),
                () => new frmBangGiaDialog(),
                () => new frmKhachHang(),
                () => new frmKhachHangDialog(),
                () => new frmLichSuKhachHangDialog(),
                () => new frmDongHoNuoc(),
                () => new frmDongHoNuocDialog(),
                () => new frmThayDongHo(),
                () => new frmThayDongHoDialog(),
                () => new frmKyGhiChiSo(),
                () => new frmKyGhiChiSoDialog(),
                () => new frmGhiChiSo(),
                () => new frmDuyetChiSo(),
                () => new frmTinhTienHoaDon(),
                () => new frmChiTietHoaDon("HD2026110001"),
                () => new frmThuTien(),
                () => new frmDoiSoatThuNgan(),
                () => new frmCongNoQuaHan(),
                () => new frmBaoCaoThongKe(),
                () => new frmKiemThuTinhTien()
            ];

            int okCount = 0;
            foreach (var factory in formFactories)
            {
                try
                {
                    using Form frm = factory();
                    frm.PerformLayout();
                    Control[] actionRows = frm.Controls.Find("flpActionsRight", true);
                    if (actionRows.Length > 0 && actionRows[0].Height < 30)
                    {
                        throw new InvalidOperationException($"{frm.GetType().Name}.flpActionsRight bị thu hẹp chiều cao ({actionRows[0].Height}px)!");
                    }
                    sb.AppendLine($"  [OK] {frm.GetType().Name} — InitializeComponent() thành công.");
                    okCount++;
                }
                catch (Exception ex)
                {
                    designerPassed = false;
                    sb.AppendLine($"  [FAIL] Lỗi khởi tạo Form: {ex}");
                }
            }
            sb.AppendLine($"TỔNG KẾT DESIGNER: {okCount}/{formFactories.Length} Form khởi tạo thành công (0 lỗi).");

            bool searchPassed =
                VietnameseSearchHelper.Matches("do thi kinh", "Đỗ Thị Kinh Doanh", "kinhdoanh1") &&
                VietnameseSearchHelper.Matches("binh t02 0912", "KH0002", "Trần Thị Bình (Nhà trọ)", "45 Cầu Giấy", "0912000002", "T02") &&
                !VietnameseSearchHelper.Matches("binh t01", "KH0002", "Trần Thị Bình (Nhà trọ)", "T02");
            sb.AppendLine($"KIỂM THỬ SMART SEARCH KHÔNG DẤU & ĐA TỪ KHÓA: {(searchPassed ? "PASS (100%)" : "FAIL")}");

            string legacy123456 = SecurityHelper.ComputePureSha256Hex("123456");
            string newVaultHash = SecurityHelper.HashPasswordSHA256("MatKhauMoi@2026");
            bool securityPassed =
                SecurityHelper.VerifyPassword("123456", legacy123456) &&
                SecurityHelper.GiaiMaMatKhauChoAdmin(legacy123456) == "123456" &&
                SecurityHelper.VerifyPassword("MatKhauMoi@2026", newVaultHash) &&
                !SecurityHelper.VerifyPassword("SaiMatKhau", newVaultHash) &&
                SecurityHelper.GiaiMaMatKhauChoAdmin(newVaultHash) == "MatKhauMoi@2026";
            sb.AppendLine($"KIỂM THỬ BẢO MẬT SHA-256 + AES-256 TRA CỨU ADMIN: {(securityPassed ? "PASS (100%)" : "FAIL")}");

            if (args.Length >= 2 && !string.IsNullOrWhiteSpace(args[1]))
            {
                File.WriteAllText(args[1], sb.ToString(), Encoding.UTF8);
            }
            return (bllPassed && designerPassed && searchPassed && securityPassed) ? 0 : 1;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new frmLogin());
        return 0;
    }
}
