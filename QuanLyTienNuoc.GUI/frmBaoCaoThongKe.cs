using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

public partial class frmBaoCaoThongKe : Form
{
    private const string TieuDeTheoNhom = "Báo cáo theo nhóm khách hàng";
    private const string TieuDeTongKet = "Báo cáo tổng kết doanh thu";
    private const string CanCuTheoNhom = "Phát sinh theo kỳ hóa đơn, loại hóa đơn đã hủy.";
    private const string CanCuTongKet = "Phát sinh theo toàn kỳ hóa đơn của các tháng được chọn. Thực thu theo khoảng ngày thu.";

    private readonly BaoCaoBLL _baoCaoBll = new();
    private readonly KyGhiChiSoBLL _kyBll = new();
    private List<KyGhiChiSoDTO> _danhSachKy = new();
    private List<DoanhThuTheoKyViewDTO> _duLieuHienTai = new();
    private List<TongKetDoanhThuDTO> _tongKetHienTai = new();
    private string _sortProperty = nameof(DoanhThuTheoKyViewDTO.MaKy);
    private bool _sortAscending;
    private bool _isBinding;
    private string _phamViBaoCao = string.Empty;

    private bool LaTongKet => cboLoaiBaoCao.SelectedIndex == 1;
    private bool LocTheoKhoangNgay => cboPhamViNgay.SelectedIndex == 1;
    private string? NhomKhachHangDaChon => cboNhomKhachHang.SelectedValue as string;
    private bool CoDuLieu => LaTongKet ? _tongKetHienTai.Count > 0 : _duLieuHienTai.Count > 0;
    private string CanCuBaoCao => LaTongKet ? CanCuTongKet : CanCuTheoNhom;

    private sealed record SelectItem(string Value, string Text);
    private sealed record BangIn(
        string TieuDe, string PhamVi, string CanCu, string[] Cot, float[] TiLeCot,
        IReadOnlyList<string[]> Dong, string[] Tong);

    public frmBaoCaoThongKe()
    {
        InitializeComponent();
        UiGridHelper.ApplyEnterpriseStyle(dgvBaoCao, readOnly: true);
        UiHelper.EnableDoubleBuffer(pnlChartTheoKy);
        UiHelper.EnableDoubleBuffer(pnlChartTheoNhom);
        pnlChartTheoKy.Resize += (_, _) => pnlChartTheoKy.Invalidate();
        pnlChartTheoNhom.Resize += (_, _) => pnlChartTheoNhom.Invalidate();

        UiHelper.StyleButton(btnThongKe, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnXuatExcel, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnInBaoCao, Color.FromArgb(30, 58, 138));
        UiGridHelper.DisableMnemonicsRecursive(this);
        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvBaoCao.DataSource = null;
        dgvBaoCao.AutoGenerateColumns = false;
        dgvBaoCao.Columns.Clear();

        if (LaTongKet)
        {
            ThemCot(nameof(TongKetDoanhThuDTO.Thang), "Tháng báo cáo", 85, "MM/yyyy");
            ThemCot(nameof(TongKetDoanhThuDTO.KhoangNgayThu), "Khoảng ngày thu", 165);
            ThemCot(nameof(TongKetDoanhThuDTO.TongPhatSinh), "Phát sinh theo kỳ (đ)", 112, "N0");
            ThemCot(nameof(TongKetDoanhThuDTO.SoPhieuThu), "Số phiếu thu", 69, "N0");
            ThemCot(nameof(TongKetDoanhThuDTO.TongThucThu), "Thực thu theo ngày thu (đ)", 124, "N0");
            ThemCot(nameof(TongKetDoanhThuDTO.TienMat), "Tiền mặt (đ)", 94, "N0");
            ThemCot(nameof(TongKetDoanhThuDTO.ChuyenKhoan), "Chuyển khoản (đ)", 100, "N0");
        }
        else
        {
            ThemCot(nameof(DoanhThuTheoKyViewDTO.MaKy), "Kỳ hóa đơn", 72);
            ThemCot(nameof(DoanhThuTheoKyViewDTO.TenNhomDoiTuong), "Nhóm khách hàng", 155);
            ThemCot(nameof(DoanhThuTheoKyViewDTO.SoHoaDon), "Số HĐ", 55, "N0");
            ThemCot(nameof(DoanhThuTheoKyViewDTO.TongSanLuongM3), "Sản lượng (m³)", 85, "N0");
            ThemCot(nameof(DoanhThuTheoKyViewDTO.TongTienNuoc), "Tiền nước trước thuế (đ)", 114, "N0");
            ThemCot(nameof(DoanhThuTheoKyViewDTO.TongVAT), "VAT (đ)", 80, "N0");
            ThemCot(nameof(DoanhThuTheoKyViewDTO.TongPhiBVMT), "Phí BVMT (đ)", 86, "N0");
            ThemCot(nameof(DoanhThuTheoKyViewDTO.TongDoanhThuPhatSinh), "Tổng phát sinh (đ)", 103, "N0");
        }
    }

    private void ThemCot(string thuocTinh, string tieuDe, float tiLe, string dinhDang = "")
    {
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = thuocTinh,
            HeaderText = tieuDe,
            FillWeight = tiLe,
            SortMode = DataGridViewColumnSortMode.Programmatic,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = dinhDang == "N0"
                    ? DataGridViewContentAlignment.MiddleRight
                    : DataGridViewContentAlignment.MiddleLeft,
                Format = dinhDang
            }
        });
    }

    private void frmBaoCaoThongKe_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin && !UserSession.IsKeToan && !UserSession.IsKinhDoanh)
        {
            UiHelper.ShowError("Bạn không có quyền truy cập Báo cáo thống kê.");
            Enabled = false;
            return;
        }

        NapDanhMucBoLoc();
        CapNhatBoLoc();
        TaiDuLieuBaoCao();
    }

    private void NapDanhMucBoLoc()
    {
        _isBinding = true;
        try
        {
            cboLoaiBaoCao.Items.Add(TieuDeTheoNhom);
            bool coQuyenTongKet = UserSession.IsAdmin || UserSession.IsKeToan;
            if (coQuyenTongKet)
                cboLoaiBaoCao.Items.Add(TieuDeTongKet);
            cboLoaiBaoCao.SelectedIndex = 0;
            cboPhamViNgay.SelectedIndex = 0;
            cboNhomKhachHang.ValueMember = nameof(SelectItem.Value);
            cboNhomKhachHang.DisplayMember = nameof(SelectItem.Text);
            cboNhomKhachHang.DataSource = new List<SelectItem>
            {
                new("", "Tất cả các nhóm"),
                new(AppConstants.NhomDoiTuong.SinhHoat, "Sinh hoạt"),
                new(AppConstants.NhomDoiTuong.HanhChinh, "Hành chính"),
                new(AppConstants.NhomDoiTuong.SanXuat, "Sản xuất"),
                new(AppConstants.NhomDoiTuong.KinhDoanh, "Kinh doanh")
            };

            DateTime homNay = DateTime.Today;
            dtpTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1);
            dtpDenNgay.Value = new DateTime(homNay.Year, homNay.Month, DateTime.DaysInMonth(homNay.Year, homNay.Month));
            if (coQuyenTongKet)
            {
                cboNamTongKet.DataSource = _baoCaoBll.LayDanhSachNam(baoGomNamThuTien: true)
                    .Append(homNay.Year).Distinct().OrderDescending().ToList();
                cboNamTongKet.SelectedItem = homNay.Year;
                cboThang.ValueMember = nameof(SelectItem.Value);
                cboThang.DisplayMember = nameof(SelectItem.Text);
                cboThang.DataSource = Enumerable.Range(1, 12)
                    .Select(thang => new SelectItem(thang.ToString(), $"Tháng {thang:00}")).ToList();
                cboThang.SelectedValue = homNay.Month.ToString();
            }

            _danhSachKy = _kyBll.LayDanhSach();
            var dsNam = new List<SelectItem> { new("0", "Tất cả các năm") };
            foreach (int nam in _danhSachKy.Select(ky => ky.Nam).Distinct().OrderDescending())
                dsNam.Add(new SelectItem(nam.ToString(), $"Năm {nam}"));

            cboNam.ValueMember = nameof(SelectItem.Value);
            cboNam.DisplayMember = nameof(SelectItem.Text);
            cboNam.DataSource = dsNam;

            NapDanhSachKy();
        }
        finally
        {
            _isBinding = false;
        }
    }

    private int? LayNamBaoCao() =>
        int.TryParse(cboNam.SelectedValue?.ToString(), out int nam) && nam > 0 ? nam : null;

    private void NapDanhSachKy()
    {
        int? nam = LayNamBaoCao();
        string? kyDaChon = cboKy.SelectedValue?.ToString();
        var dsKy = new List<SelectItem> { new("", "Tất cả các kỳ") };
        dsKy.AddRange(_danhSachKy.Where(ky => !nam.HasValue || ky.Nam == nam)
            .Select(ky => new SelectItem(ky.MaKy, $"Kỳ {ky.MaKy}")));
        string kyCanChon = dsKy.FirstOrDefault(ky => ky.Value == kyDaChon)?.Value ?? "";
        UiGridHelper.BindSearchableComboBox(cboKy, dsKy, nameof(SelectItem.Value), nameof(SelectItem.Text), kyCanChon);
    }

    private void NamBaoCao_Changed(object? sender, EventArgs e)
    {
        if (_isBinding) return;

        _isBinding = true;
        try
        {
            NapDanhSachKy();
        }
        finally
        {
            _isBinding = false;
        }
        TaiDuLieuBaoCao();
    }

    private void LoaiBaoCao_Changed(object? sender, EventArgs e)
    {
        if (_isBinding) return;

        _sortProperty = LaTongKet ? nameof(TongKetDoanhThuDTO.Thang) : nameof(DoanhThuTheoKyViewDTO.MaKy);
        _sortAscending = false;
        CapNhatBoLoc();
        CauHinhCotLuoi();
        TaiDuLieuBaoCao();
    }

    private void PhamViBaoCao_Changed(object? sender, EventArgs e)
    {
        if (_isBinding) return;

        CapNhatBoLoc();
        TaiDuLieuBaoCao();
    }

    private void CapNhatBoLoc()
    {
        lblNam.Visible = cboNam.Visible = lblKy.Visible = cboKy.Visible = !LaTongKet;
        lblNhomKhachHang.Visible = cboNhomKhachHang.Visible = !LaTongKet;
        cboPhamViNgay.Visible = LaTongKet;
        lblNamTongKet.Visible = cboNamTongKet.Visible = lblThang.Visible = cboThang.Visible =
            LaTongKet && !LocTheoKhoangNgay;
        lblTuNgay.Visible = dtpTuNgay.Visible = lblDenNgay.Visible = dtpDenNgay.Visible =
            LaTongKet && LocTheoKhoangNgay;

        bool hienCoCauNhom = !LaTongKet && string.IsNullOrEmpty(NhomKhachHangDaChon);
        pnlChartRightWrap.Visible = hienCoCauNhom;
        tlpCharts.SetColumnSpan(pnlChartLeftWrap, hienCoCauNhom ? 1 : 2);
        lblChartLeftTitle.Text = LaTongKet ? "PHÁT SINH VÀ THỰC THU THEO THÁNG" : "PHÁT SINH THEO KỲ HÓA ĐƠN";
    }

    private (DateTime TuNgay, DateTime DenNgay) LayKhoangNgayTongKet()
    {
        if (LocTheoKhoangNgay)
            return (dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);

        int nam = (int)cboNamTongKet.SelectedItem!;
        int thang = int.Parse((string)cboThang.SelectedValue!);
        return (new DateTime(nam, thang, 1), new DateTime(nam, thang, DateTime.DaysInMonth(nam, thang)));
    }

    private void TaiDuLieuBaoCao()
    {
        _duLieuHienTai = new();
        _tongKetHienTai = new();
        try
        {
            if (LaTongKet)
            {
                var (tuNgay, denNgay) = LayKhoangNgayTongKet();
                if (tuNgay > denNgay)
                {
                    _phamViBaoCao = "Từ ngày phải trước hoặc bằng đến ngày.";
                    return;
                }

                _phamViBaoCao = $"Từ {tuNgay:dd/MM/yyyy} đến {denNgay:dd/MM/yyyy}";
                var duLieu = _baoCaoBll.LayTongKetDoanhThu(tuNgay, denNgay);
                _tongKetHienTai = UiGridHelper.SortListByProperty(duLieu, _sortProperty, _sortAscending);
            }
            else
            {
                int? nam = LayNamBaoCao();
                string? maKy = cboKy.SelectedValue?.ToString();
                _phamViBaoCao = $"{cboNam.Text}  |  {cboKy.Text}  |  {cboNhomKhachHang.Text}";
                var duLieu = _baoCaoBll.LayThongKeDoanhThu(maKy, nam, NhomKhachHangDaChon);
                _duLieuHienTai = UiGridHelper.SortListByProperty(duLieu, _sortProperty, _sortAscending);
            }
        }
        catch (Exception ex)
        {
            _phamViBaoCao = "Không thể tải dữ liệu báo cáo.";
            UiHelper.ShowError($"{_phamViBaoCao}\r\n{ex.Message}");
        }
        finally
        {
            HienThiTrangHienTai(resetPage: true);
            CapNhatChiSo();
            lblGridHeader.Text = CoDuLieu ? CanCuBaoCao : $"{_phamViBaoCao}  ·  Không có dữ liệu hiển thị.";
            btnXuatExcel.Enabled = btnInBaoCao.Enabled = CoDuLieu;
            pnlChartTheoKy.Invalidate();
            pnlChartTheoNhom.Invalidate();
        }
    }

    private void CapNhatChiSo()
    {
        if (LaTongKet)
        {
            lblKpi1Title.Text = "PHÁT SINH THEO KỲ";
            lblKpiSanLuong.Text = $"{_tongKetHienTai.Sum(x => x.TongPhatSinh):N0} đ";
            lblKpiSanLuongSub.Text = "Tổng tiền hóa đơn theo kỳ";
            lblKpi2Title.Text = "THỰC THU THEO NGÀY";
            lblKpiPhatSinh.Text = $"{_tongKetHienTai.Sum(x => x.TongThucThu):N0} đ";
            lblKpiPhatSinhSub.Text = $"{_tongKetHienTai.Sum(x => x.SoPhieuThu):N0} phiếu thu";
            lblKpi3Title.Text = "TIỀN MẶT";
            lblKpiDaThu.Text = $"{_tongKetHienTai.Sum(x => x.TienMat):N0} đ";
            lblKpiDaThuSub.Text = "Theo ngày thu";
            lblKpi4Title.Text = "CHUYỂN KHOẢN";
            lblKpiCongNo.Text = $"{_tongKetHienTai.Sum(x => x.ChuyenKhoan):N0} đ";
            lblKpiCongNoSub.Text = "Theo ngày thu";
        }
        else
        {
            lblKpi1Title.Text = "SẢN LƯỢNG THEO KỲ";
            lblKpiSanLuong.Text = $"{_duLieuHienTai.Sum(x => x.TongSanLuongM3):N0} m³";
            lblKpiSanLuongSub.Text = $"{_duLieuHienTai.Sum(x => x.SoHoaDon):N0} hóa đơn";
            lblKpi2Title.Text = "PHÁT SINH THEO KỲ";
            lblKpiPhatSinh.Text = $"{_duLieuHienTai.Sum(x => x.TongDoanhThuPhatSinh):N0} đ";
            lblKpiPhatSinhSub.Text = $"Tiền nước trước thuế: {_duLieuHienTai.Sum(x => x.TongTienNuoc):N0} đ";
            lblKpi3Title.Text = "THUẾ VAT";
            lblKpiDaThu.Text = $"{_duLieuHienTai.Sum(x => x.TongVAT):N0} đ";
            lblKpiDaThuSub.Text = "Theo hóa đơn";
            lblKpi4Title.Text = "PHÍ BẢO VỆ MÔI TRƯỜNG";
            lblKpiCongNo.Text = $"{_duLieuHienTai.Sum(x => x.TongPhiBVMT):N0} đ";
            lblKpiCongNoSub.Text = "Theo hóa đơn";
        }

        lblKpiCongNo.ForeColor = UiHelper.TextDark;
        lblKpiCongNoSub.ForeColor = UiHelper.TextMuted;
    }

    /// <summary>
    /// Vẽ phát sinh theo kỳ hoặc so sánh phát sinh và thực thu theo tháng.
    /// </summary>
    private void pnlChartTheoKy_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        Rectangle r = pnlChartTheoKy.ClientRectangle;
        if (r.Width < 100 || r.Height < 80) return;

        using var fSmall = new Font("Segoe UI", 8.25F);
        using var fBold = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        using var bPhatSinh = new SolidBrush(Color.FromArgb(2, 132, 199));
        using var bDaThu = new SolidBrush(Color.FromArgb(22, 163, 74));
        using var penGrid = new Pen(Color.FromArgb(226, 232, 240), 1F) { DashStyle = DashStyle.Dot };
        using var penAxis = new Pen(Color.FromArgb(148, 163, 184), 1F);

        var kyGroups = LaTongKet
            ? _tongKetHienTai.OrderBy(x => x.Thang).TakeLast(6)
                .Select(x => (MaKy: x.Thang.ToString("MM/yyyy"), PhatSinh: x.TongPhatSinh, DaThu: x.TongThucThu))
                .ToList()
            : _duLieuHienTai.GroupBy(x => x.MaKy).OrderBy(x => x.Key).TakeLast(6)
                .Select(ky => (MaKy: ky.Key, PhatSinh: ky.Sum(x => x.TongDoanhThuPhatSinh), DaThu: 0m))
                .ToList();

        if (kyGroups.Count == 0)
        {
            using var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Không có số liệu kỳ để vẽ biểu đồ.", fSmall, Brushes.Gray, r, sfEmpty);
            return;
        }

        // Legend góc trên phải
        g.FillRectangle(bPhatSinh, r.Right - 190, 2, 11, 11);
        g.DrawString("Phát sinh", fSmall, Brushes.DarkSlateGray, r.Right - 176, 0);
        if (LaTongKet)
        {
            g.FillRectangle(bDaThu, r.Right - 96, 2, 11, 11);
            g.DrawString("Thực thu", fSmall, Brushes.DarkSlateGray, r.Right - 82, 0);
        }

        int padLeft = 58, padRight = 10, padTop = 22, padBottom = 24;
        int plotW = r.Width - padLeft - padRight;
        int plotH = r.Height - padTop - padBottom;
        if (plotW <= 20 || plotH <= 20) return;

        decimal maxVal = kyGroups.Max(x => Math.Max(x.PhatSinh, x.DaThu));
        if (maxVal <= 0) maxVal = 1_000_000m;
        maxVal *= 1.18m;

        using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        for (int s = 0; s <= 3; s++)
        {
            float gy = padTop + plotH - (plotH * s / 3f);
            g.DrawLine(s == 0 ? penAxis : penGrid, padLeft, gy, padLeft + plotW, gy);
            g.DrawString(FormatShortMoney(maxVal * s / 3m), fSmall, Brushes.DimGray,
                new RectangleF(0, gy - 8, padLeft - 6, 16), sfRight);
        }

        float groupW = plotW / (float)kyGroups.Count;
        float barW = Math.Clamp(groupW * 0.28f, 10f, 32f);

        for (int i = 0; i < kyGroups.Count; i++)
        {
            var item = kyGroups[i];
            float cx = padLeft + groupW * i + groupW / 2f;
            float h1 = (float)(item.PhatSinh / maxVal) * plotH;
            float h2 = (float)(item.DaThu / maxVal) * plotH;

            if (h1 > 0)
            {
                float x = LaTongKet ? cx - barW - 1.5f : cx - barW / 2f;
                g.FillRectangle(bPhatSinh, x, padTop + plotH - h1, barW, h1);
            }
            if (LaTongKet && h2 > 0)
                g.FillRectangle(bDaThu, cx + 1.5f, padTop + plotH - h2, barW, h2);

            g.DrawString(item.MaKy, fBold, Brushes.DarkSlateGray,
                new RectangleF(cx - groupW / 2f, padTop + plotH + 4, groupW, 18), sfCenter);
        }
    }

    /// <summary>
    /// Vẽ biểu đồ thanh ngang cơ cấu doanh thu &amp; tỷ trọng % theo 4 nhóm đối tượng
    /// </summary>
    private void pnlChartTheoNhom_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        Rectangle r = pnlChartTheoNhom.ClientRectangle;
        if (r.Width < 120 || r.Height < 80) return;

        using var fLabel = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        using var fVal = new Font("Segoe UI", 8.25F);
        using var brushTrack = new SolidBrush(Color.FromArgb(241, 245, 249));

        decimal tongTatCa = _duLieuHienTai.Sum(x => x.TongDoanhThuPhatSinh);
        if (tongTatCa <= 0)
        {
            using var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Không có dữ liệu tỷ trọng nhóm đối tượng.", fVal, Brushes.Gray, r, sfEmpty);
            return;
        }

        (string Code, string Name, Color Color)[] groups =
        [
            (AppConstants.NhomDoiTuong.SinhHoat, "Sinh hoạt", Color.FromArgb(2, 132, 199)),
            (AppConstants.NhomDoiTuong.HanhChinh, "Hành chính", Color.FromArgb(79, 70, 229)),
            (AppConstants.NhomDoiTuong.SanXuat, "Sản xuất", Color.FromArgb(22, 163, 74)),
            (AppConstants.NhomDoiTuong.KinhDoanh, "Kinh doanh", Color.FromArgb(217, 119, 6))
        ];

        int rowH = Math.Max(28, (r.Height - 8) / 4);
        int barLeft = 92;
        int barMaxW = Math.Max(40, r.Width - barLeft - 125);

        for (int i = 0; i < groups.Length; i++)
        {
            var grp = groups[i];
            decimal val = _duLieuHienTai
                .Where(x => string.Equals(x.NhomDoiTuong, grp.Code, StringComparison.OrdinalIgnoreCase))
                .Sum(x => x.TongDoanhThuPhatSinh);

            decimal pct = Math.Round(val * 100m / tongTatCa, 1);
            int y = 6 + i * rowH;

            g.DrawString(grp.Name, fLabel, Brushes.DarkSlateGray, 4, y + 4);

            Rectangle trackRect = new(barLeft, y + 6, barMaxW, 14);
            g.FillRectangle(brushTrack, trackRect);

            int fillW = (int)Math.Round((double)(val / tongTatCa) * barMaxW);
            if (fillW > 0)
            {
                using var bFill = new SolidBrush(grp.Color);
                g.FillRectangle(bFill, new Rectangle(barLeft, y + 6, Math.Max(3, fillW), 14));
            }

            g.DrawString($"{FormatShortMoney(val)} ({pct:0.#}%)", fVal, Brushes.Black, barLeft + barMaxW + 8, y + 4);
        }
    }

    private static string FormatShortMoney(decimal val)
    {
        if (val >= 1_000_000_000m) return $"{(val / 1_000_000_000m):0.##} tỷ";
        if (val >= 1_000_000m) return $"{(val / 1_000_000m):0.##} tr";
        if (val >= 1_000m) return $"{(val / 1_000m):0.#}k";
        return $"{val:0}";
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && !UiGridHelper.ShouldIgnoreComboChange(sender) && IsHandleCreated)
            TaiDuLieuBaoCao();
    }

    private void HienThiTrangHienTai(bool resetPage = false)
    {
        _isBinding = true;
        try
        {
            dgvBaoCao.DataSource = LaTongKet
                ? (object)pagination.ApplyPaging(_tongKetHienTai, resetPage)
                : pagination.ApplyPaging(_duLieuHienTai, resetPage);
            UiGridHelper.ApplySortGlyphs(dgvBaoCao, _sortProperty, _sortAscending);
            if (dgvBaoCao.Rows.Count > 0)
                UiGridHelper.SelectRowSafe(dgvBaoCao, 0);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void dgvBaoCao_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvBaoCao.Columns[e.ColumnIndex].DataPropertyName;

        _sortAscending = _sortProperty != prop || !_sortAscending;
        _sortProperty = prop;
        if (LaTongKet)
            _tongKetHienTai = UiGridHelper.SortListByProperty(_tongKetHienTai, _sortProperty, _sortAscending);
        else
            _duLieuHienTai = UiGridHelper.SortListByProperty(_duLieuHienTai, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: true);
    }

    private void pagination_PageChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            HienThiTrangHienTai();
    }

    private void btnThongKe_Click(object? sender, EventArgs e) => TaiDuLieuBaoCao();

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        if (!CoDuLieu) return;

        if (LaTongKet)
            UiGridHelper.ExportFilteredListToCsv(_tongKetHienTai, dgvBaoCao, "BaoCaoTongKetDoanhThu");
        else
            UiGridHelper.ExportFilteredListToCsv(_duLieuHienTai, dgvBaoCao, "BaoCaoTheoNhomKhachHang");
    }

    private void frmBaoCaoThongKe_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDuLieuBaoCao();
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.P)
        {
            e.SuppressKeyPress = true;
            btnInBaoCao_Click(sender, EventArgs.Empty);
        }
    }

    private BangIn TaoBangIn()
    {
        var (cot, dong) = LaTongKet
            ? UiGridHelper.BuildExportTable(_tongKetHienTai, dgvBaoCao)
            : UiGridHelper.BuildExportTable(_duLieuHienTai, dgvBaoCao);
        float[] tiLeCot = dgvBaoCao.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .OrderBy(c => c.DisplayIndex)
            .Select(c => c.FillWeight)
            .ToArray();
        string[] tong = LaTongKet
            ? [
                "TỔNG", "",
                $"{_tongKetHienTai.Sum(x => x.TongPhatSinh):N0}",
                $"{_tongKetHienTai.Sum(x => x.SoPhieuThu):N0}",
                $"{_tongKetHienTai.Sum(x => x.TongThucThu):N0}",
                $"{_tongKetHienTai.Sum(x => x.TienMat):N0}",
                $"{_tongKetHienTai.Sum(x => x.ChuyenKhoan):N0}"
            ]
            : [
                "TỔNG", "",
                $"{_duLieuHienTai.Sum(x => x.SoHoaDon):N0}",
                $"{_duLieuHienTai.Sum(x => x.TongSanLuongM3):N0}",
                $"{_duLieuHienTai.Sum(x => x.TongTienNuoc):N0}",
                $"{_duLieuHienTai.Sum(x => x.TongVAT):N0}",
                $"{_duLieuHienTai.Sum(x => x.TongPhiBVMT):N0}",
                $"{_duLieuHienTai.Sum(x => x.TongDoanhThuPhatSinh):N0}"
            ];
        return new BangIn(LaTongKet ? TieuDeTongKet : TieuDeTheoNhom, _phamViBaoCao,
            CanCuBaoCao, cot, tiLeCot, dong.ToList(), tong);
    }

    private void btnInBaoCao_Click(object? sender, EventArgs e)
    {
        if (!CoDuLieu) return;

        BangIn baoCao = TaoBangIn();
        int dongHienTai = 0;
        using var printDoc = new PrintDocument();
        printDoc.DefaultPageSettings.Landscape = true;
        printDoc.DocumentName = baoCao.TieuDe;
        printDoc.BeginPrint += (_, _) => dongHienTai = 0;
        printDoc.PrintPage += (_, args) => InMotTrang(args, baoCao, ref dongHienTai);

        using var preview = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false,
            Text = $"Xem trước - {baoCao.TieuDe}"
        };
        preview.ShowDialog(this);
    }

    private static void InMotTrang(PrintPageEventArgs e, BangIn baoCao, ref int dongHienTai)
    {
        Graphics g = e.Graphics!;
        Rectangle b = e.MarginBounds;
        using var fTitle = new Font("Segoe UI", 15F, FontStyle.Bold);
        using var fHead = new Font("Segoe UI", 9F, FontStyle.Bold);
        using var fCell = new Font("Segoe UI", 9F);
        using var pen = new Pen(Color.FromArgb(51, 65, 85));
        using var brushHead = new SolidBrush(Color.FromArgb(224, 242, 254));
        using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var sfLeft = new StringFormat { LineAlignment = StringAlignment.Center };
        using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

        int y = b.Top;
        g.DrawString("CÔNG TY CỔ PHẦN CẤP NƯỚC SẠCH ĐÔ THỊ", fHead, Brushes.Black, b.Left, y);
        g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", fCell, Brushes.Black, b.Right - 160, y);
        y += 22;
        g.DrawString(baoCao.TieuDe.ToUpper(), fTitle, Brushes.Black, new RectangleF(b.Left, y, b.Width, 29), sfCenter);
        y += 29;
        g.DrawString(baoCao.PhamVi, fCell, Brushes.Black, new RectangleF(b.Left, y, b.Width, 20), sfCenter);
        y += 20;
        g.DrawString(baoCao.CanCu, fCell, Brushes.Black, new RectangleF(b.Left, y, b.Width, 24), sfCenter);
        y += 30;

        float tiLeTong = baoCao.TiLeCot.Sum();
        int[] doRong = baoCao.TiLeCot.Select(w => (int)(b.Width * w / tiLeTong)).ToArray();
        doRong[^1] += b.Width - doRong.Sum();
        const int chieuCaoToiThieu = 25;

        void VeDong(string[] giaTri, int chieuCao, bool toNen, bool laTieuDe)
        {
            int x = b.Left;
            for (int i = 0; i < giaTri.Length; i++)
            {
                var o = new Rectangle(x, y, doRong[i], chieuCao);
                if (toNen)
                    g.FillRectangle(brushHead, o);
                g.DrawRectangle(pen, o);
                var noiDung = new RectangleF(x + 4, y, o.Width - 8, chieuCao);
                var canLe = laTieuDe ? sfCenter : i < 2 ? sfLeft : sfRight;
                g.DrawString(giaTri[i], toNen ? fHead : fCell, Brushes.Black, noiDung, canLe);
                x += o.Width;
            }
            y += chieuCao;
        }

        VeDong(baoCao.Cot, 36, toNen: true, laTieuDe: true);
        while (dongHienTai < baoCao.Dong.Count)
        {
            string[] giaTri = baoCao.Dong[dongHienTai];
            float chieuCaoNoiDung = g.MeasureString(giaTri[1], fCell, doRong[1] - 8, sfLeft).Height;
            int chieuCaoDong = Math.Max(chieuCaoToiThieu, (int)Math.Ceiling(chieuCaoNoiDung) + 8);
            if (y + chieuCaoDong > b.Bottom - 60)
            {
                e.HasMorePages = true;
                return;
            }
            VeDong(giaTri, chieuCaoDong, toNen: false, laTieuDe: false);
            dongHienTai++;
        }

        VeDong(baoCao.Tong, chieuCaoToiThieu, toNen: true, laTieuDe: false);
        g.DrawString($"Người lập báo cáo: {UserSession.CurrentUser?.HoTen}", fHead, Brushes.Black,
            new RectangleF(b.Left, y + 8, b.Width, 26), sfRight);
        e.HasMorePages = false;
    }
}
