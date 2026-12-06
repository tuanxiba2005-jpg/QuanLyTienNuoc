using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Text;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Tiện ích giao diện DataGridView chuẩn phần mềm doanh nghiệp:
/// - Header Navy đậm giữ nguyên màu nền khi chọn cột đầu tiên (không bị sáng nền chìm chữ trắng)
/// - Vẽ thẻ trạng thái bo tròn (Status Badge) bằng CellPainting
/// - Hỗ trợ Sắp xếp (Sort) khi nhấp tiêu đề cột và căn phải cột số / tiền tệ
/// - Xuất toàn bộ dữ liệu theo bộ lọc hiện tại ra CSV UTF-8 BOM mở trực tiếp bằng Excel
/// - Khắc phục triệt để lỗi mất ký tự '&amp;' trên Label / Button (UseMnemonic = false)
/// </summary>
public static class UiGridHelper
{
    public static readonly Color NavyHeaderBg = Color.FromArgb(30, 58, 138);
    public static readonly Color GridBorderColor = Color.FromArgb(226, 232, 240);
    public static readonly Color RowSelectionBg = Color.FromArgb(224, 242, 254);
    public static readonly Color RowSelectionFore = Color.FromArgb(12, 74, 110);

    /// <summary>
    /// Chuẩn hóa DataGridView phong cách doanh nghiệp, sửa lỗi sáng nền Header cột đầu tiên
    /// </summary>
    public static void ApplyEnterpriseStyle(DataGridView dgv, bool readOnly = true)
    {
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgv,
            [true]);

        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = GridBorderColor;
        dgv.EnableHeadersVisualStyles = false;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.ReadOnly = readOnly;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 42;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        // Quan trọng: SelectionBackColor trùng khít với BackColor để cột đầu tiên không bị sáng nền chìm chữ trắng
        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = NavyHeaderBg,
            ForeColor = Color.White,
            SelectionBackColor = NavyHeaderBg,
            SelectionForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 8, 0),
            WrapMode = DataGridViewTriState.False
        };

        dgv.RowTemplate.Height = 38;
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = UiHelper.TextDark,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            SelectionBackColor = RowSelectionBg,
            SelectionForeColor = RowSelectionFore,
            Padding = new Padding(8, 0, 8, 0)
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = UiHelper.TextDark,
            SelectionBackColor = RowSelectionBg,
            SelectionForeColor = RowSelectionFore,
            Padding = new Padding(8, 0, 8, 0)
        };
    }

    /// <summary>
    /// Chuẩn hóa căn phải cho các cột số/tiền tệ và bật chế độ bấm tiêu đề cột để sắp xếp
    /// </summary>
    public static void ConfigureColumnAlignmentAndSort(
        DataGridView dgv,
        bool allowSort = true,
        params string[] rightAlignedDataProperties)
    {
        var rightSet = new HashSet<string>(rightAlignedDataProperties ?? [], StringComparer.OrdinalIgnoreCase);

        foreach (DataGridViewColumn col in dgv.Columns)
        {
            if (allowSort && col is DataGridViewTextBoxColumn)
            {
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
            }

            string fmt = col.DefaultCellStyle?.Format ?? string.Empty;
            bool isNumericFormat = fmt.StartsWith("N", StringComparison.OrdinalIgnoreCase) ||
                                   fmt.StartsWith("C", StringComparison.OrdinalIgnoreCase) ||
                                   fmt.StartsWith("0", StringComparison.OrdinalIgnoreCase);

            if (isNumericFormat || (!string.IsNullOrEmpty(col.DataPropertyName) && rightSet.Contains(col.DataPropertyName)))
            {
                col.DefaultCellStyle ??= new DataGridViewCellStyle();
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }

    /// <summary>
    /// Gắn bộ vẽ Status Badge bo tròn mềm bằng CellPainting cho các cột trạng thái
    /// </summary>
    public static void AttachStatusBadgePainting(DataGridView dgv, params string[] statusPropertyOrColumnNames)
    {
        var targetCols = new HashSet<string>(
            statusPropertyOrColumnNames is { Length: > 0 }
                ? statusPropertyOrColumnNames
                :
                [
                    "TenTrangThai",
                    "TenTrangThaiThanhToan",
                    "TenTrangThaiDuyet",
                    "TenTrangThaiKy",
                    "TinhTrangNo",
                    "TrangThaiText"
                ],
            StringComparer.OrdinalIgnoreCase);

        foreach (DataGridViewColumn col in dgv.Columns)
        {
            if ((!string.IsNullOrEmpty(col.DataPropertyName) && targetCols.Contains(col.DataPropertyName)) ||
                (!string.IsNullOrEmpty(col.Name) && targetCols.Contains(col.Name)))
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        dgv.CellPainting -= DgvStatusBadge_CellPainting;
        dgv.CellPainting += DgvStatusBadge_CellPainting;

        void DgvStatusBadge_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null)
                return;

            var col = dgv.Columns[e.ColumnIndex];
            bool isBadgeCol = (!string.IsNullOrEmpty(col.DataPropertyName) && targetCols.Contains(col.DataPropertyName)) ||
                              (!string.IsNullOrEmpty(col.Name) && targetCols.Contains(col.Name));
            if (!isBadgeCol)
                return;

            string text = e.FormattedValue?.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(text))
                return;

            // Vẽ nền dòng (bao gồm màu chọn dòng hoặc màu xen kẽ) và đường kẻ ngang
            e.PaintBackground(e.CellBounds, true);

            var (bgColor, borderColor, foreColor) = ResolveBadgeColors(text);

            Graphics g = e.Graphics;
            SmoothingMode oldSmooth = g.SmoothingMode;
            TextRenderingHint oldHint = g.TextRenderingHint;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using var badgeFont = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            SizeF textSize = g.MeasureString(text, badgeFont);

            int pillWidth = Math.Min(e.CellBounds.Width - 12, Math.Max(84, (int)Math.Ceiling(textSize.Width) + 22));
            int pillHeight = Math.Min(e.CellBounds.Height - 10, 24);
            int pillX = e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2;
            int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;

            var pillRect = new Rectangle(pillX, pillY, pillWidth, pillHeight);
            using (GraphicsPath path = CreateRoundedRectPath(pillRect, pillHeight / 2))
            using (var fillBrush = new SolidBrush(bgColor))
            using (var borderPen = new Pen(borderColor, 1F))
            {
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);
            }

            using (var textBrush = new SolidBrush(foreColor))
            {
                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };
                g.DrawString(text, badgeFont, textBrush, pillRect, sf);
            }

            g.SmoothingMode = oldSmooth;
            g.TextRenderingHint = oldHint;
            e.Handled = true;
        }
    }

    private static (Color Bg, Color Border, Color Fore) ResolveBadgeColors(string statusText)
    {
        string s = statusText.Trim().ToLowerInvariant();

        // Nhóm Xanh lá: Đang hoạt động / Đã thu / Đã duyệt / Đang dùng / Đang cấp nước / Đang mở / Đang áp dụng / Tiền mặt / PASS
        if (s.Contains("đang hoạt động") || s.Contains("đã thu") || s.Contains("đã duyệt") ||
            s.Contains("đang dùng") || s.Contains("đang cấp") || s.Contains("đang mở") ||
            s.Contains("đang áp dụng") || (s.Contains("hiệu lực") && !s.Contains("hết")) ||
            s.Contains("bình thường") || s.Contains("tiền mặt") || s.Contains("pass"))
        {
            return (Color.FromArgb(220, 252, 231), Color.FromArgb(134, 239, 172), Color.FromArgb(21, 128, 61));
        }

        // Nhóm Xanh dương (Sky): Chuyển khoản ngân hàng
        if (s.Contains("chuyển khoản"))
        {
            return (Color.FromArgb(224, 242, 254), Color.FromArgb(125, 211, 252), Color.FromArgb(3, 105, 161));
        }

        // Nhóm Đỏ: Đã khóa / Quá hạn / Bị hỏng / Đã hủy / FAIL
        if (s.Contains("khóa") || s.Contains("quá hạn") || s.Contains("hỏng") ||
            s.Contains("hủy") || s.Contains("fail"))
        {
            return (Color.FromArgb(254, 226, 226), Color.FromArgb(252, 165, 165), Color.FromArgb(185, 28, 28));
        }

        // Nhóm Cam/Vàng: Chờ duyệt / Chưa thu / Trong hạn (chưa thu) / Cảnh báo / Chưa ghi / Tràn vòng / Thay mới / Vắng nhà
        if (s.Contains("chờ duyệt") || s.Contains("chưa thu") || s.Contains("trong hạn") ||
            s.Contains("cảnh báo") || s.Contains("chưa ghi") || s.Contains("tràn vòng") ||
            (s.Contains("thay") && s.Contains("kỳ")) || s.Contains("vắng nhà"))
        {
            return (Color.FromArgb(254, 243, 199), Color.FromArgb(252, 211, 77), Color.FromArgb(180, 83, 9));
        }

        // Nhóm Xám: Ngừng hoạt động / Ngừng cấp nước / Đã thay thế / Đã chốt / Lịch sử / Mặc định
        return (Color.FromArgb(241, 245, 249), Color.FromArgb(203, 213, 225), Color.FromArgb(71, 85, 105));
    }

    private static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Max(2, radius * 2);
        if (d > rect.Height) d = rect.Height;
        if (d > rect.Width) d = rect.Width;

        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>
    /// Sắp xếp danh sách bất kỳ theo tên thuộc tính (phục vụ bấm tiêu đề cột DataGridView)
    /// </summary>
    public static List<T> SortListByProperty<T>(IReadOnlyList<T> source, string propertyName, bool ascending)
    {
        if (source == null || source.Count == 0 || string.IsNullOrWhiteSpace(propertyName))
            return source?.ToList() ?? new List<T>();

        PropertyInfo? prop = typeof(T).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (prop == null)
            return source.ToList();

        return ascending
            ? source.OrderBy(x => prop.GetValue(x, null)).ToList()
            : source.OrderByDescending(x => prop.GetValue(x, null)).ToList();
    }

    /// <summary>
    /// Xuất TOÀN BỘ danh sách dữ liệu theo bộ lọc hiện tại (không bị giới hạn bởi trang đang xem) ra file CSV UTF-8 BOM
    /// </summary>
    public static void ExportFilteredListToCsv<T>(
        IReadOnlyList<T> fullFilteredItems,
        DataGridView templateGrid,
        string suggestedPrefix)
    {
        if (fullFilteredItems == null || fullFilteredItems.Count == 0)
        {
            UiHelper.ShowWarning("Không có bản ghi nào trong danh sách lọc hiện tại để xuất ra Excel (.csv).");
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Xuất toàn bộ danh sách ra file Excel (.csv chuẩn UTF-8 BOM)",
            Filter = "Excel CSV UTF-8 (*.csv)|*.csv",
            FileName = $"{suggestedPrefix}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var visibleCols = templateGrid.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .Select(c => new
                {
                    Header = c.HeaderText,
                    Format = c.DefaultCellStyle?.Format,
                    Property = !string.IsNullOrWhiteSpace(c.DataPropertyName)
                        ? typeof(T).GetProperty(c.DataPropertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                        : null
                })
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", visibleCols.Select(c => EscapeCsvValue(c.Header))));

            foreach (T item in fullFilteredItems)
            {
                var rowValues = visibleCols.Select(col =>
                {
                    object? raw = col.Property?.GetValue(item);
                    if (raw == null) return string.Empty;

                    string formatted = raw switch
                    {
                        DateTime dt => !string.IsNullOrEmpty(col.Format) ? dt.ToString(col.Format) : dt.ToString("dd/MM/yyyy"),
                        IFormattable formattable when !string.IsNullOrEmpty(col.Format) => formattable.ToString(col.Format, null),
                        bool b => b ? "Có" : "Không",
                        _ => raw.ToString() ?? string.Empty
                    };
                    return EscapeCsvValue(formatted);
                });

                sb.AppendLine(string.Join(",", rowValues));
            }

            // UTF8Encoding(true) ghi BOM 0xEF,0xBB,0xBF để Excel mở trực tiếp hiển thị chuẩn tiếng Việt
            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            if (UiHelper.Confirm(
                    $"Đã xuất thành công toàn bộ {fullFilteredItems.Count:N0} bản ghi ra file:\r\n{sfd.FileName}\r\n\r\nBạn có muốn mở file này ngay không?",
                    "Xuất Excel thành công"))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = sfd.FileName,
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể xuất file Excel (.csv): {ex.Message}");
        }
    }

    private static string EscapeCsvValue(string value)
    {
        string cleaned = value.Replace("\r", " ").Replace("\n", " ").Trim();
        if (cleaned.Contains(',') || cleaned.Contains('"') || cleaned.Contains(';'))
        {
            return $"\"{cleaned.Replace("\"", "\"\"")}\"";
        }
        return cleaned;
    }

    /// <summary>
    /// Đặt UseMnemonic = false đệ quy cho toàn bộ Label / Button / CheckBox / RadioButton trên Form để hiển thị đầy đủ dấu '&amp;'
    /// </summary>
    public static void DisableMnemonicsRecursive(Control root)
    {
        if (root is Label lbl)
        {
            lbl.UseMnemonic = false;
        }
        else if (root is ButtonBase btnBase)
        {
            btnBase.UseMnemonic = false;
        }

        foreach (Control child in root.Controls)
        {
            DisableMnemonicsRecursive(child);
        }
    }

    /// <summary>
    /// Lấy an toàn bản ghi đang chọn từ cả CurrentRow hoặc SelectedRows[0] (tránh lỗi CurrentRow null sau phân trang)
    /// </summary>
    public static T? GetSelectedItem<T>(DataGridView dgv) where T : class
    {
        if (dgv.CurrentRow?.DataBoundItem is T cur)
            return cur;

        if (dgv.SelectedRows.Count > 0 && dgv.SelectedRows[0].DataBoundItem is T sel)
            return sel;

        return null;
    }

    /// <summary>
    /// Chọn lại dòng theo chỉ mục và đồng bộ CurrentCell để phím/nút Sửa luôn nhận đúng dòng
    /// </summary>
    public static void SelectRowSafe(DataGridView dgv, int rowIndex)
    {
        if (dgv.Rows.Count == 0)
            return;

        int idx = Math.Clamp(rowIndex, 0, dgv.Rows.Count - 1);
        dgv.ClearSelection();

        DataGridViewCell? firstVisibleCell = dgv.Rows[idx].Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
        if (firstVisibleCell != null)
        {
            dgv.CurrentCell = firstVisibleCell;
        }

        dgv.Rows[idx].Selected = true;
    }

    /// <summary>
    /// Cập nhật biểu tượng mũi tên sắp xếp trên tiêu đề cột
    /// </summary>
    public static void ApplySortGlyphs(DataGridView dgv, string sortProperty, bool ascending)
    {
        foreach (DataGridViewColumn col in dgv.Columns)
        {
            if (col.SortMode == DataGridViewColumnSortMode.NotSortable)
                continue;

            col.HeaderCell.SortGlyphDirection =
                string.Equals(col.DataPropertyName, sortProperty, StringComparison.OrdinalIgnoreCase)
                    ? (ascending ? SortOrder.Ascending : SortOrder.Descending)
                    : SortOrder.None;
        }
    }

    /// <summary>
    /// Tự động điều chỉnh chiều cao hộp thoại Modal xếp dọc theo kích thước thật sau khi scale DPI (100%–175%)
    /// </summary>
    public static void FitVerticalDialogHeight(Form dialog, Control header, Control body, Control innerLayout, Control footer)
    {
        header.PerformLayout();
        footer.PerformLayout();
        innerLayout.PerformLayout();
        body.PerformLayout();

        int desiredBodyHeight = innerLayout.PreferredSize.Height + body.Padding.Vertical + 10;
        int totalClientHeight = header.Height + desiredBodyHeight + footer.Height;

        Rectangle workingArea = Screen.FromControl(dialog).WorkingArea;
        int maxClientHeight = workingArea.Height - 72;

        dialog.ClientSize = new Size(dialog.ClientSize.Width, Math.Min(totalClientHeight, maxClientHeight));
    }
}
