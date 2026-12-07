namespace QuanLyTienNuoc.DTO;

/// <summary>Gộp phát sinh theo kỳ hóa đơn và thực thu theo ngày thu trong cùng tháng lịch.</summary>
public class TongKetDoanhThuDTO
{
    public DateTime Thang { get; init; }
    public DateTime TuNgayThu { get; init; }
    public DateTime DenNgayThu { get; init; }
    public int SoPhieuThu { get; init; }
    public decimal TongPhatSinh { get; init; }
    public decimal TongThucThu { get; init; }
    public decimal TienMat { get; init; }
    public decimal ChuyenKhoan { get; init; }

    public string KhoangNgayThu => FormattableString.Invariant($"{TuNgayThu:dd/MM/yyyy} - {DenNgayThu:dd/MM/yyyy}");
}
