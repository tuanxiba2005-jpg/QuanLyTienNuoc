using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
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
            WriteFilteredListCsv(sfd.FileName, fullFilteredItems, templateGrid);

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

    internal static void WriteFilteredListCsv<T>(string path, IReadOnlyList<T> items, DataGridView grid)
    {
        var (headers, rows) = BuildExportTable(items, grid);
        using var writer = new StreamWriter(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine(string.Join(",", headers.Select(EscapeCsvValue)));
        foreach (string[] row in rows)
            writer.WriteLine(string.Join(",", row.Select(EscapeCsvValue)));
    }

    internal static (string[] Headers, IEnumerable<string[]> Rows) BuildExportTable<T>(
        IReadOnlyList<T> items, DataGridView grid)
    {
        var columns = grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .OrderBy(c => c.DisplayIndex)
            .Select(c => new
            {
                Header = c.HeaderText,
                Format = c.DefaultCellStyle.Format,
                Property = string.IsNullOrWhiteSpace(c.DataPropertyName) ? null : typeof(T).GetProperty(
                    c.DataPropertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
            })
            .ToArray();

        var rows = items.Select(item => columns.Select(col =>
        {
            var value = col.Property?.GetValue(item);
            return value switch
            {
                DateTime date => date.ToString(string.IsNullOrEmpty(col.Format) ? "dd/MM/yyyy" : col.Format),
                IFormattable formattable when !string.IsNullOrEmpty(col.Format) => formattable.ToString(col.Format, null),
                bool state => state ? "Có" : "Không",
                _ => value?.ToString() ?? string.Empty
            };
        }).ToArray());
        return (columns.Select(col => col.Header).ToArray(), rows);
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

    /// <summary>
    /// Gắn tính năng Tìm kiếm tức thời có trễ chống giật (Live Debounced Search 250ms) cho ô TextBox từ khóa:
    /// - Gõ đến đâu, dừng tay 250ms bảng tự động lọc mượt đến đấy (không cần bấm nút Tìm kiếm)
    /// - Nhấn Enter: Lọc ngay lập tức (0ms)
    /// - Nhấn Esc: Xóa nhanh từ khóa và nạp lại toàn bộ danh sách ngay lập tức
    /// </summary>
    public static void AttachLiveSearch(
        TextBox txt,
        Action onSearchTriggered,
        Func<bool>? shouldIgnore = null,
        int debounceMs = 250)
    {
        var timer = new System.Windows.Forms.Timer { Interval = Math.Max(80, debounceMs) };
        bool internalSuppress = false;

        timer.Tick += (_, _) =>
        {
            timer.Stop();
            if (!txt.IsDisposed && txt.IsHandleCreated && (shouldIgnore == null || !shouldIgnore()))
            {
                onSearchTriggered();
            }
        };

        txt.TextChanged += (_, _) =>
        {
            if (internalSuppress || !txt.IsHandleCreated || (shouldIgnore != null && shouldIgnore()))
                return;

            timer.Stop();
            timer.Start();
        };

        txt.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                timer.Stop();
                if (!e.SuppressKeyPress && !e.Handled)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    onSearchTriggered();
                }
            }
            else if (e.KeyCode == Keys.Escape && !string.IsNullOrEmpty(txt.Text))
            {
                timer.Stop();
                e.Handled = true;
                e.SuppressKeyPress = true;
                internalSuppress = true;
                try
                {
                    txt.Clear();
                }
                finally
                {
                    internalSuppress = false;
                }
                onSearchTriggered();
            }
        };

        txt.Disposed += (_, _) =>
        {
            timer.Stop();
            timer.Dispose();
        };
    }

    // =========================================================================
    // TÌM KIẾM TỨC THỜI (INSTANT SEARCH) CHO COMBOBOX DỮ LIỆU LỚN (>100+ DÒNG)
    // Gõ đến đâu lọc gợi ý đến đấy (hỗ trợ đa từ khóa & bỏ dấu Tiếng Việt)
    // =========================================================================

    private interface ISearchComboController
    {
        bool IsSuppressingChange { get; }
        void Detach();
    }

    private static readonly ConditionalWeakTable<ComboBox, ISearchComboController> _searchComboControllers = new();

    /// <summary>
    /// Kiểm tra xem ComboBox có đang trong quá trình gõ lọc tạm thời hay không
    /// (để các sự kiện SelectedIndexChanged trên Form không chạy truy vấn thừa khi đang gõ dở).
    /// </summary>
    public static bool ShouldIgnoreComboChange(object? sender)
    {
        return sender is ComboBox cbo
            && _searchComboControllers.TryGetValue(cbo, out ISearchComboController? ctrl)
            && ctrl.IsSuppressingChange;
    }

    /// <summary>
    /// Gắn nguồn dữ liệu kèm tính năng tìm kiếm tức thời (gõ đến đâu lọc gợi ý đến đấy, không phân biệt hoa thường &amp; dấu Tiếng Việt).
    /// Tự động khôi phục giá trị hợp lệ khi rời ô nếu người dùng gõ dở dang không khớp mục nào.
    /// </summary>
    public static void BindSearchableComboBox<T>(
        ComboBox cbo,
        IReadOnlyList<T> items,
        string valueMember,
        string displayMember,
        object? selectedValue = null) where T : class
    {
        if (_searchComboControllers.TryGetValue(cbo, out ISearchComboController? existing))
        {
            existing.Detach();
            _searchComboControllers.Remove(cbo);
        }

        cbo.AutoCompleteMode = AutoCompleteMode.None;
        cbo.AutoCompleteSource = AutoCompleteSource.None;
        cbo.DropDownStyle = ComboBoxStyle.DropDown;
        cbo.IntegralHeight = false;
        cbo.MaxDropDownItems = 12;

        var controller = new SearchComboController<T>(cbo, items, valueMember, displayMember, selectedValue);
        _searchComboControllers.Add(cbo, controller);
    }

    public static string NormalizeVietnamese(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        string decomposed = input.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (char ch in decomposed)
        {
            UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat != UnicodeCategory.NonSpacingMark)
            {
                char mapped = ch switch
                {
                    'đ' or 'Đ' => 'd',
                    _ => char.ToLowerInvariant(ch)
                };
                sb.Append(mapped);
            }
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private sealed class SearchComboController<T> : ISearchComboController where T : class
    {
        private sealed record IndexedEntry(T Item, object? Value, string Display, string NormalizedDisplay);

        private readonly ComboBox _cbo;
        private readonly string _valueMember;
        private readonly string _displayMember;
        private readonly List<T> _allRawItems;
        private readonly List<IndexedEntry> _indexedItems;

        private T? _lastCommittedItem;
        private int _currentBoundCount;
        private bool _isInternalUpdating;
        private bool _isUncommittedTyping;
        private bool _isFilteringDropdown;
        private bool _selectAllOnMouseUp;

        public bool IsSuppressingChange => _isInternalUpdating || _isUncommittedTyping;

        public SearchComboController(
            ComboBox cbo,
            IReadOnlyList<T> items,
            string valueMember,
            string displayMember,
            object? selectedValue)
        {
            _cbo = cbo;
            _valueMember = valueMember;
            _displayMember = displayMember;
            _allRawItems = items?.ToList() ?? new List<T>();

            PropertyInfo? valProp = typeof(T).GetProperty(valueMember, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            PropertyInfo? dispProp = typeof(T).GetProperty(displayMember, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            _indexedItems = _allRawItems.Select(item =>
            {
                object? val = valProp?.GetValue(item);
                string disp = dispProp?.GetValue(item)?.ToString() ?? item.ToString() ?? string.Empty;
                return new IndexedEntry(item, val, disp, NormalizeVietnamese(disp));
            }).ToList();

            _isInternalUpdating = true;
            try
            {
                BindList(_allRawItems);
                if (selectedValue != null)
                {
                    IndexedEntry? match = _indexedItems.FirstOrDefault(x => ValuesEqual(x.Value, selectedValue));
                    if (match != null)
                        _cbo.SelectedItem = match.Item;
                }
                else if (_allRawItems.Count > 0)
                {
                    _cbo.SelectedIndex = 0;
                }

                _lastCommittedItem = _cbo.SelectedItem as T;
            }
            finally
            {
                _isInternalUpdating = false;
            }

            _cbo.TextUpdate += OnTextUpdate;
            _cbo.SelectionChangeCommitted += OnSelectionChangeCommitted;
            _cbo.SelectedIndexChanged += OnSelectedIndexChanged;
            _cbo.KeyDown += OnKeyDown;
            _cbo.Leave += OnLeave;
            _cbo.DropDown += OnDropDown;
            _cbo.Enter += OnEnter;
            _cbo.MouseUp += OnMouseUp;
        }

        public void Detach()
        {
            _cbo.TextUpdate -= OnTextUpdate;
            _cbo.SelectionChangeCommitted -= OnSelectionChangeCommitted;
            _cbo.SelectedIndexChanged -= OnSelectedIndexChanged;
            _cbo.KeyDown -= OnKeyDown;
            _cbo.Leave -= OnLeave;
            _cbo.DropDown -= OnDropDown;
            _cbo.Enter -= OnEnter;
            _cbo.MouseUp -= OnMouseUp;
        }

        private void BindList(List<T> source)
        {
            _cbo.DisplayMember = _displayMember;
            _cbo.ValueMember = _valueMember;
            _cbo.DataSource = source;
            _currentBoundCount = source.Count;
        }

        private static bool ValuesEqual(object? a, object? b)
        {
            if (Equals(a, b)) return true;
            if (a == null || b == null) return false;
            return string.Equals(a.ToString(), b.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        private void OnEnter(object? sender, EventArgs e)
        {
            _selectAllOnMouseUp = true;
        }

        private void OnMouseUp(object? sender, MouseEventArgs e)
        {
            // Cho phép click 1 lần vào vùng chữ của ComboBox sẽ bôi đen toàn bộ để gõ tìm mới ngay lập tức,
            // nhưng không can thiệp khi người dùng bấm nút mũi tên xổ xuống ở cạnh phải.
            if (_selectAllOnMouseUp)
            {
                _selectAllOnMouseUp = false;
                int arrowButtonWidth = SystemInformation.VerticalScrollBarWidth + 4;
                if (e.X < _cbo.Width - arrowButtonWidth && !_cbo.DroppedDown && _cbo.SelectionLength == 0)
                {
                    _cbo.SelectAll();
                }
            }
        }

        private void OnDropDown(object? sender, EventArgs e)
        {
            Cursor.Current = Cursors.Default;
            if (!_isFilteringDropdown && !_isUncommittedTyping && _currentBoundCount != _allRawItems.Count)
            {
                _isInternalUpdating = true;
                try
                {
                    BindList(_allRawItems);
                    if (_lastCommittedItem != null)
                        _cbo.SelectedItem = _lastCommittedItem;
                }
                finally
                {
                    _isInternalUpdating = false;
                }
            }
        }

        private void OnSelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isInternalUpdating && !_isUncommittedTyping && _cbo.SelectedItem is T cur)
            {
                _lastCommittedItem = cur;
            }
        }

        private void OnTextUpdate(object? sender, EventArgs e)
        {
            if (_isInternalUpdating)
                return;

            string typed = _cbo.Text ?? string.Empty;
            int caret = _cbo.SelectionStart;

            string normQuery = NormalizeVietnamese(typed);
            string[] tokens = normQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            List<T> matched = tokens.Length == 0
                ? _allRawItems.ToList()
                : _indexedItems
                    .Where(x => tokens.All(tok => x.NormalizedDisplay.Contains(tok, StringComparison.Ordinal)))
                    .Select(x => x.Item)
                    .ToList();

            _isInternalUpdating = true;
            _isUncommittedTyping = true;
            try
            {
                if (matched.Count == 0)
                {
                    if (_cbo.DroppedDown)
                        _cbo.DroppedDown = false;
                    _cbo.SelectedIndex = -1;
                    _cbo.Text = typed;
                    _cbo.SelectionStart = Math.Clamp(caret, 0, typed.Length);
                    _cbo.SelectionLength = 0;
                }
                else
                {
                    _isFilteringDropdown = true;
                    BindList(matched);
                    if (!_cbo.DroppedDown && _cbo.IsHandleCreated && _cbo.Visible)
                    {
                        _cbo.DroppedDown = true;
                    }
                    Cursor.Current = Cursors.Default;
                    _cbo.SelectedIndex = -1;
                    _cbo.Text = typed;
                    _cbo.SelectionStart = Math.Clamp(caret, 0, typed.Length);
                    _cbo.SelectionLength = 0;
                }
            }
            finally
            {
                _isFilteringDropdown = false;
                _isInternalUpdating = false;
            }
        }

        private void OnSelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (_isInternalUpdating)
                return;

            if (_cbo.SelectedItem is T picked)
            {
                bool wasTypingOrFiltered = _isUncommittedTyping || _currentBoundCount != _allRawItems.Count;
                if (wasTypingOrFiltered)
                {
                    CommitSelection(picked);
                }
                else
                {
                    _lastCommittedItem = picked;
                }
            }
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && (_isUncommittedTyping || _cbo.DroppedDown))
            {
                T? chosen = (_cbo.SelectedItem as T) ?? ResolveBestMatchFromText(_cbo.Text);
                if (chosen != null)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    if (_cbo.DroppedDown)
                        _cbo.DroppedDown = false;
                    CommitSelection(chosen);
                }
            }
            else if (e.KeyCode == Keys.Escape && _isUncommittedTyping)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (_cbo.DroppedDown)
                    _cbo.DroppedDown = false;
                CommitSelection(_lastCommittedItem ?? _allRawItems.FirstOrDefault());
            }
        }

        private void OnLeave(object? sender, EventArgs e)
        {
            _selectAllOnMouseUp = false;
            if (_isUncommittedTyping || _cbo.SelectedIndex < 0 || _currentBoundCount != _allRawItems.Count)
            {
                T? chosen = (_cbo.SelectedItem as T)
                    ?? ResolveBestMatchFromText(_cbo.Text)
                    ?? _lastCommittedItem
                    ?? _allRawItems.FirstOrDefault();

                CommitSelection(chosen);
            }
        }

        private T? ResolveBestMatchFromText(string? rawText)
        {
            string norm = NormalizeVietnamese(rawText);
            if (string.IsNullOrEmpty(norm))
                return _lastCommittedItem ?? _allRawItems.FirstOrDefault();

            IndexedEntry? exact = _indexedItems.FirstOrDefault(x => string.Equals(x.NormalizedDisplay, norm, StringComparison.Ordinal));
            if (exact != null)
                return exact.Item;

            string[] tokens = norm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            IndexedEntry? firstMatch = _indexedItems.FirstOrDefault(x =>
                tokens.All(tok => x.NormalizedDisplay.Contains(tok, StringComparison.Ordinal)));

            return firstMatch?.Item;
        }

        private void CommitSelection(T? target)
        {
            _isInternalUpdating = true;
            try
            {
                if (_currentBoundCount != _allRawItems.Count)
                {
                    BindList(_allRawItems);
                }
                _cbo.SelectedIndex = -1;
            }
            finally
            {
                _isInternalUpdating = false;
                _isUncommittedTyping = false;
            }

            if (target != null)
            {
                _lastCommittedItem = target;
                _cbo.SelectedItem = target;
                _cbo.SelectionStart = _cbo.Text.Length;
                _cbo.SelectionLength = 0;
            }
        }
    }
}
