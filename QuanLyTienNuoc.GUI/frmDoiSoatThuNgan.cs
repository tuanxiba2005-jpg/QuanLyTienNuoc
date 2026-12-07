using System.Drawing.Printing;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Màn hình nghiệp vụ chuyên sâu của Kế toán (KeToan / Admin):
/// Đối soát Sổ quỹ &amp; Bảng kê Phiếu thu của các Thu ngân, bóc tách Tiền nước chưa thuế - Thuế VAT - Phí BVMT,
/// hỗ trợ Xuất Excel CSV UTF-8 BOM và In Bảng kê đối soát nộp quỹ có chữ ký Kế toán &amp; Thu ngân.
/// </summary>
public partial class frmDoiSoatThuNgan : Form
{
    private readonly ThanhToanBLL _thanhToanBll = new();
    private readonly KyGhiChiSoBLL _kyBll = new();
    private List<ThanhToanDTO> _fullFilteredList = new();
    private string _sortProperty = nameof(ThanhToanDTO.NgayThu);
    private bool _sortAscending = false;
    private bool _isBinding;
    private int _printIndex;

    private sealed record SelectItem(string Value, string Text);

    public frmDoiSoatThuNgan()
    {
        InitializeComponent();

        dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtpDenNgay.Value = DateTime.Today;

        UiGridHelper.ApplyEnterpriseStyle(dgvSoQuy, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnXemHoaDon, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnXuatExcel, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnInBangKe, Color.FromArgb(30, 58, 138));
        UiGridHelper.DisableMnemonicsRecursive(this);
        UiGridHelper.AttachLiveSearch(txtTimKiem, () => TaiDuLieuSoQuy(resetPage: true), () => _isBinding);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvSoQuy.AutoGenerateColumns = false;
        dgvSoQuy.Columns.Clear();

        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.MaThanhToan),
            HeaderText = "Số PT",
            FillWeight = 52
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.NgayThu),
            HeaderText = "Thời gian thu",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.MaHoaDon),
            HeaderText = "Mã hóa đơn",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            }
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.MaKy),
            HeaderText = "Kỳ HĐ",
            FillWeight = 58
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 62
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TenKhachHang),
            HeaderText = "Tên khách hàng",
            FillWeight = 135
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TienNuocChuaThue),
            HeaderText = "Tiền nước",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TienVAT),
            HeaderText = "VAT (5%)",
            FillWeight = 68,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TienPhiBVMT),
            HeaderText = "BVMT (10%)",
            FillWeight = 72,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.SoTienThu),
            HeaderText = "Thực thu (đ)",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 128, 61)
            }
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TenHinhThucThu),
            HeaderText = "Hình thức",
            FillWeight = 92
        });
        dgvSoQuy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TenThuNgan),
            HeaderText = "Nhân viên Thu ngân",
            FillWeight = 110
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvSoQuy,
            allowSort: true,
            nameof(ThanhToanDTO.MaThanhToan),
            nameof(ThanhToanDTO.TienNuocChuaThue),
            nameof(ThanhToanDTO.TienVAT),
            nameof(ThanhToanDTO.TienPhiBVMT),
            nameof(ThanhToanDTO.SoTienThu));
        UiGridHelper.AttachStatusBadgePainting(dgvSoQuy, nameof(ThanhToanDTO.TenHinhThucThu));
    }

    private void frmDoiSoatThuNgan_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKeToan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Kế toán hoặc Quản trị viên mới có quyền truy cập chức năng Đối soát Sổ quỹ.");
            Enabled = false;
            return;
        }

        NapDanhMucBoLoc();
        TaiDuLieuSoQuy(resetPage: true);
    }

    private void NapDanhMucBoLoc()
    {
        _isBinding = true;
        try
        {
            var dsKy = new List<SelectItem> { new("", "-- Tất cả kỳ --") };
            dsKy.AddRange(_kyBll.LayDanhSach().Select(k => new SelectItem(k.MaKy, k.MaKy)));
            UiGridHelper.BindSearchableComboBox(
                cboLocKy,
                dsKy,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text));

            var dsThuNgan = new List<SelectItem> { new("0", "-- Tất cả Thu ngân --") };
            foreach (var tn in _thanhToanBll.LayDanhSachThuNgan())
            {
                dsThuNgan.Add(new SelectItem(tn.MaND.ToString(), $"{tn.HoTen} ({tn.TenDangNhap})"));
            }
            UiGridHelper.BindSearchableComboBox(
                cboLocThuNgan,
                dsThuNgan,
                nameof(SelectItem.Value),
                nameof(SelectItem.Text));

            cboLocHinhThuc.DataSource = new List<SelectItem>
            {
                new("", "-- Tất cả --"),
                new(AppConstants.HinhThucThu.TienMat, "Tiền mặt"),
                new(AppConstants.HinhThucThu.ChuyenKhoan, "Chuyển khoản")
            };
            cboLocHinhThuc.ValueMember = nameof(SelectItem.Value);
            cboLocHinhThuc.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDuLieuSoQuy(bool resetPage = true)
    {
        try
        {
            DateTime? tuNgay = chkLocNgay.Checked ? dtpTuNgay.Value.Date : null;
            DateTime? denNgay = chkLocNgay.Checked ? dtpDenNgay.Value.Date : null;

            string? maKy = cboLocKy.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKy)) maKy = null;

            int? maThuNgan = int.TryParse(cboLocThuNgan.SelectedValue?.ToString(), out int id) && id > 0 ? id : null;

            string? hinhThuc = cboLocHinhThuc.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(hinhThuc)) hinhThuc = null;

            List<ThanhToanDTO> raw = _thanhToanBll.TraCuuSoQuyDoiSoat(
                tuNgay, denNgay, maThuNgan, hinhThuc, maKy, txtTimKiem.Text);

            _fullFilteredList = UiGridHelper.SortListByProperty(raw, _sortProperty, _sortAscending);
            CapNhatTheKpi();
            HienThiTrangHienTai(resetPage);
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void CapNhatTheKpi()
    {
        var dsTM = _fullFilteredList.Where(x => x.HinhThucThu == AppConstants.HinhThucThu.TienMat).ToList();
        var dsCK = _fullFilteredList.Where(x => x.HinhThucThu == AppConstants.HinhThucThu.ChuyenKhoan).ToList();

        decimal tongTM = dsTM.Sum(x => x.SoTienThu);
        decimal tongCK = dsCK.Sum(x => x.SoTienThu);
        decimal tongVAT = _fullFilteredList.Sum(x => x.TienVAT);
        decimal tongBVMT = _fullFilteredList.Sum(x => x.TienPhiBVMT);
        decimal tongThu = _fullFilteredList.Sum(x => x.SoTienThu);

        lblKpiTienMat.Text = $"{tongTM:N0} đ";
        lblKpiTienMatSub.Text = $"Số phiếu thu tiền mặt: {dsTM.Count:N0}";

        lblKpiChuyenKhoan.Text = $"{tongCK:N0} đ";
        lblKpiChuyenKhoanSub.Text = $"Số giao dịch CK/UNC: {dsCK.Count:N0}";

        lblKpiThuePhi.Text = $"{(tongVAT + tongBVMT):N0} đ";
        lblKpiThuePhiSub.Text = $"VAT: {tongVAT:N0} đ | BVMT: {tongBVMT:N0} đ";

        lblKpiTongThu.Text = $"{tongThu:N0} đ";
        lblKpiTongThuSub.Text = $"Tổng cộng: {_fullFilteredList.Count:N0} phiếu thu hợp lệ";
    }

    private void HienThiTrangHienTai(bool resetPage = false)
    {
        _isBinding = true;
        List<ThanhToanDTO> pageItems = pagination.ApplyPaging(_fullFilteredList, resetPage);
        dgvSoQuy.DataSource = pageItems;
        UiGridHelper.ApplySortGlyphs(dgvSoQuy, _sortProperty, _sortAscending);

        if (pageItems.Count > 0)
            UiGridHelper.SelectRowSafe(dgvSoQuy, 0);

        btnXemHoaDon.Enabled = pageItems.Count > 0;
        _isBinding = false;
    }

    private void chkLocNgay_CheckedChanged(object? sender, EventArgs e)
    {
        dtpTuNgay.Enabled = chkLocNgay.Checked;
        dtpDenNgay.Enabled = chkLocNgay.Checked;
        if (!_isBinding && IsHandleCreated)
            TaiDuLieuSoQuy(resetPage: true);
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && !UiGridHelper.ShouldIgnoreComboChange(sender) && IsHandleCreated)
            TaiDuLieuSoQuy(resetPage: true);
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiDuLieuSoQuy(resetPage: true);
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDuLieuSoQuy(resetPage: true);

    private void btnTaiLai_Click(object? sender, EventArgs e)
    {
        _isBinding = true;
        chkLocNgay.Checked = false;
        dtpTuNgay.Enabled = false;
        dtpDenNgay.Enabled = false;
        txtTimKiem.Clear();
        if (cboLocKy.Items.Count > 0) cboLocKy.SelectedIndex = 0;
        if (cboLocThuNgan.Items.Count > 0) cboLocThuNgan.SelectedIndex = 0;
        if (cboLocHinhThuc.Items.Count > 0) cboLocHinhThuc.SelectedIndex = 0;
        _sortProperty = nameof(ThanhToanDTO.NgayThu);
        _sortAscending = false;
        _isBinding = false;
        NapDanhMucBoLoc();
        TaiDuLieuSoQuy(resetPage: true);
    }

    private void dgvSoQuy_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0) return;
        string prop = dgvSoQuy.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(prop)) return;

        if (string.Equals(_sortProperty, prop, StringComparison.OrdinalIgnoreCase))
            _sortAscending = !_sortAscending;
        else
        {
            _sortProperty = prop;
            _sortAscending = true;
        }

        _fullFilteredList = UiGridHelper.SortListByProperty(_fullFilteredList, _sortProperty, _sortAscending);
        HienThiTrangHienTai(resetPage: false);
    }

    private void pagination_PageChanged(object? sender, EventArgs e) => HienThiTrangHienTai(resetPage: false);

    private void dgvSoQuy_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            btnXemHoaDon_Click(sender, EventArgs.Empty);
    }

    private void btnXemHoaDon_Click(object? sender, EventArgs e)
    {
        ThanhToanDTO? pt = UiGridHelper.GetSelectedItem<ThanhToanDTO>(dgvSoQuy);
        if (pt == null || string.IsNullOrWhiteSpace(pt.MaHoaDon))
        {
            UiHelper.ShowWarning("Vui lòng chọn một phiếu thu trên sổ quỹ để xem chi tiết hóa đơn gốc.");
            return;
        }

        using var frm = new frmChiTietHoaDon(pt.MaHoaDon);
        frm.ShowDialog(this);
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiGridHelper.ExportFilteredListToCsv(_fullFilteredList, dgvSoQuy, "BangKeDoiSoatSoQuy");
    }

    private void btnInBangKe_Click(object? sender, EventArgs e)
    {
        if (_fullFilteredList.Count == 0)
        {
            UiHelper.ShowWarning("Không có phiếu thu nào trong phạm vi lọc hiện tại để in Bảng kê đối soát.");
            return;
        }

        _printIndex = 0;
        using var printDoc = new PrintDocument();
        printDoc.DefaultPageSettings.Landscape = true;
        printDoc.DocumentName = "BangKeDoiSoatSoQuyThuNgan";
        printDoc.PrintPage += PrintDoc_InBangKeSoQuy;

        using var preview = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false,
            Text = "Xem trước trang in - Bảng kê Đối soát Sổ quỹ & Phiếu thu"
        };
        preview.ShowDialog(this);
    }

    private void PrintDoc_InBangKeSoQuy(object sender, PrintPageEventArgs e)
    {
        Graphics g = e.Graphics!;
        Rectangle b = e.MarginBounds;
        int x = b.Left;
        int y = b.Top;
        int w = b.Width;

        using var fComp = new Font("Segoe UI", 11F, FontStyle.Bold);
        using var fTitle = new Font("Segoe UI", 15F, FontStyle.Bold);
        using var fHead = new Font("Segoe UI", 9F, FontStyle.Bold);
        using var fCell = new Font("Segoe UI", 8.75F, FontStyle.Regular);
        using var pen = new Pen(Color.FromArgb(51, 65, 85), 1F);
        using var brushHead = new SolidBrush(Color.FromArgb(224, 242, 254));

        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

        if (_printIndex == 0)
        {
            g.DrawString("CÔNG TY CỔ PHẦN CẤP NƯỚC SẠCH ĐÔ THỊ", fComp, Brushes.Black, x, y);
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", fCell, Brushes.Black, x + w - 195, y);
            y += 28;

            g.DrawString("BẢNG KÊ ĐỐI SOÁT SỔ QUỸ & PHIẾU THU TIỀN NƯỚC",
                fTitle, Brushes.Black, new RectangleF(x, y, w, 30), sfCenter);
            y += 30;

            string khoangNgay = chkLocNgay.Checked
                ? $"Từ {dtpTuNgay.Value:dd/MM/yyyy} đến {dtpDenNgay.Value:dd/MM/yyyy}"
                : "Tất cả thời gian";
            g.DrawString($"Thời gian: {khoangNgay}  |  Thu ngân: {cboLocThuNgan.Text}  |  Hình thức: {cboLocHinhThuc.Text}",
                fCell, Brushes.Black, new RectangleF(x, y, w, 22), sfCenter);
            y += 28;
        }

        int[] cw =
        [
            (int)(w * 0.05), // Số PT
            (int)(w * 0.12), // Ngày thu
            (int)(w * 0.11), // Mã HĐ
            (int)(w * 0.08), // Mã KH
            (int)(w * 0.18), // Tên KH
            (int)(w * 0.10), // Tiền nước
            (int)(w * 0.08), // VAT
            (int)(w * 0.08), // BVMT
            (int)(w * 0.10), // Thực thu
            w - (int)(w * 0.05) - (int)(w * 0.12) - (int)(w * 0.11) - (int)(w * 0.08)
              - (int)(w * 0.18) - (int)(w * 0.10) - (int)(w * 0.08) - (int)(w * 0.08) - (int)(w * 0.10) // Hình thức / TN
        ];
        string[] cols = ["Số PT", "Thời gian thu", "Mã HĐ", "Mã KH", "Khách hàng", "Tiền nước", "VAT", "BVMT", "Thực thu (đ)", "Hình thức"];

        int rh = 27;
        int cx = x;
        for (int i = 0; i < cols.Length; i++)
        {
            var rect = new Rectangle(cx, y, cw[i], rh);
            g.FillRectangle(brushHead, rect);
            g.DrawRectangle(pen, rect);
            g.DrawString(cols[i], fHead, Brushes.Black, rect, sfCenter);
            cx += cw[i];
        }
        y += rh;

        while (_printIndex < _fullFilteredList.Count)
        {
            if (y + rh > b.Bottom - 85)
            {
                e.HasMorePages = true;
                return;
            }

            var r = _fullFilteredList[_printIndex];
            string[] vals =
            [
                r.MaThanhToan.ToString(),
                r.NgayThu.ToString("dd/MM/yy HH:mm"),
                r.MaHoaDon,
                r.MaKH ?? string.Empty,
                r.TenKhachHang ?? string.Empty,
                $"{r.TienNuocChuaThue:N0}",
                $"{r.TienVAT:N0}",
                $"{r.TienPhiBVMT:N0}",
                $"{r.SoTienThu:N0}",
                r.TenHinhThucThu
            ];

            cx = x;
            for (int i = 0; i < vals.Length; i++)
            {
                var rect = new Rectangle(cx, y, cw[i], rh);
                g.DrawRectangle(pen, rect);
                StringFormat fmt = i is 5 or 6 or 7 or 8 ? sfRight : (i == 4 ? sfLeft : sfCenter);
                var pad = new RectangleF(rect.X + 4, rect.Y, rect.Width - 8, rect.Height);
                g.DrawString(vals[i], fCell, Brushes.Black, pad, fmt);
                cx += cw[i];
            }

            y += rh;
            _printIndex++;
        }

        decimal tongTM = _fullFilteredList.Where(v => v.HinhThucThu == AppConstants.HinhThucThu.TienMat).Sum(v => v.SoTienThu);
        decimal tongCK = _fullFilteredList.Where(v => v.HinhThucThu == AppConstants.HinhThucThu.ChuyenKhoan).Sum(v => v.SoTienThu);
        decimal tongCong = _fullFilteredList.Sum(v => v.SoTienThu);

        y += 10;
        g.DrawString(
            $"TỔNG CỘNG ĐỐI SOÁT ({_fullFilteredList.Count} phiếu thu):   Tiền mặt nộp quỹ: {tongTM:N0} đ   |   Chuyển khoản: {tongCK:N0} đ   |   TỔNG THỰC THU: {tongCong:N0} VNĐ",
            fHead, Brushes.Black, x, y);

        y += 26;
        g.DrawString("THU NGÂN NỘP QUỸ", fHead, Brushes.Black, new RectangleF(x + 60, y, 220, 22), sfCenter);
        g.DrawString("KẾ TOÁN KIỂM SOÁT SỔ QUỸ", fHead, Brushes.Black, new RectangleF(x + w - 310, y, 250, 22), sfCenter);
        e.HasMorePages = false;
    }

    private void frmDoiSoatThuNgan_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDuLieuSoQuy(resetPage: false);
        }
        else if ((e.Control && e.KeyCode == Keys.F) || e.KeyCode == Keys.F3)
        {
            e.SuppressKeyPress = true;
            txtTimKiem.Focus();
            txtTimKiem.SelectAll();
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.P)
        {
            e.SuppressKeyPress = true;
            btnInBangKe_Click(sender, EventArgs.Empty);
        }
    }
}
