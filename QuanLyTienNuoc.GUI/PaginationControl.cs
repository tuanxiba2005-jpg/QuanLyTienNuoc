namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Thanh phân trang chuẩn doanh nghiệp đặt dưới chân DataGridView:
/// Chọn số dòng mỗi trang (20, 50, 100), nút Trước / Sau, hiển thị "Trang X / Y" và "Hiển thị A–B trên tổng C bản ghi"
/// </summary>
public class PaginationControl : UserControl
{
    private readonly Label _lblRecordInfo;
    private readonly FlowLayoutPanel _flpRight;
    private readonly Label _lblPageSize;
    private readonly ComboBox _cboPageSize;
    private readonly Button _btnPrev;
    private readonly Label _lblPageIndicator;
    private readonly Button _btnNext;

    private bool _suppressEvent;

    public int CurrentPage { get; private set; } = 1;
    public int PageSize { get; private set; } = 20;
    public int TotalRecords { get; private set; }
    public int TotalPages => TotalRecords <= 0 ? 1 : (int)Math.Ceiling(TotalRecords / (double)PageSize);

    public event EventHandler? PageChanged;

    public PaginationControl()
    {
        Height = 46;
        BackColor = Color.White;
        Padding = new Padding(14, 6, 14, 6);
        Dock = DockStyle.Bottom;

        _lblRecordInfo = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.25F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Text = "Hiển thị 0–0 trên tổng 0 bản ghi",
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };

        _flpRight = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0),
            Padding = new Padding(0, 2, 0, 0)
        };

        _lblPageSize = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9.25F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Text = "Số dòng/trang:",
            Margin = new Padding(0, 6, 6, 0),
            UseMnemonic = false
        };

        _cboPageSize = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold),
            Width = 68,
            Margin = new Padding(0, 2, 16, 0)
        };
        _cboPageSize.Items.AddRange(["20", "50", "100"]);
        _suppressEvent = true;
        _cboPageSize.SelectedIndex = 0;
        _suppressEvent = false;
        _cboPageSize.SelectedIndexChanged += CboPageSize_SelectedIndexChanged;

        _btnPrev = new Button
        {
            Text = "◀ Trước",
            Size = new Size(82, 30),
            Margin = new Padding(0, 0, 8, 0),
            UseMnemonic = false
        };
        UiHelper.StyleButton(_btnPrev, Color.FromArgb(241, 245, 249), Color.FromArgb(30, 41, 59));
        _btnPrev.FlatAppearance.BorderSize = 1;
        _btnPrev.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnPrev.Click += BtnPrev_Click;

        _lblPageIndicator = new Label
        {
            AutoSize = false,
            Width = 104,
            Height = 30,
            Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = "Trang 1 / 1",
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 8, 0),
            UseMnemonic = false
        };

        _btnNext = new Button
        {
            Text = "Sau ▶",
            Size = new Size(82, 30),
            Margin = new Padding(0),
            UseMnemonic = false
        };
        UiHelper.StyleButton(_btnNext, Color.FromArgb(241, 245, 249), Color.FromArgb(30, 41, 59));
        _btnNext.FlatAppearance.BorderSize = 1;
        _btnNext.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnNext.Click += BtnNext_Click;

        _flpRight.Controls.Add(_lblPageSize);
        _flpRight.Controls.Add(_cboPageSize);
        _flpRight.Controls.Add(_btnPrev);
        _flpRight.Controls.Add(_lblPageIndicator);
        _flpRight.Controls.Add(_btnNext);

        Controls.Add(_lblRecordInfo);
        Controls.Add(_flpRight);

        Paint += PaginationControl_Paint;
        UpdateUiState();
    }

    private void PaginationControl_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(Color.FromArgb(226, 232, 240), 1F);
        e.Graphics.DrawLine(pen, 0, 0, Width, 0);
    }

    /// <summary>
    /// Cập nhật tổng số bản ghi, tự cắt trang hợp lệ và trả về lát dữ liệu của trang hiện tại
    /// </summary>
    public List<T> ApplyPaging<T>(IReadOnlyList<T> allItems, bool resetToFirstPage = false)
    {
        TotalRecords = allItems?.Count ?? 0;
        if (resetToFirstPage || CurrentPage < 1)
            CurrentPage = 1;

        if (CurrentPage > TotalPages)
            CurrentPage = TotalPages;

        UpdateUiState();

        if (allItems == null || TotalRecords == 0)
            return new List<T>();

        return allItems
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }

    private void UpdateUiState()
    {
        int totalPages = TotalPages;
        _lblPageIndicator.Text = $"Trang {CurrentPage} / {totalPages}";

        if (TotalRecords == 0)
        {
            _lblRecordInfo.Text = "Hiển thị 0–0 trên tổng 0 bản ghi";
        }
        else
        {
            int from = (CurrentPage - 1) * PageSize + 1;
            int to = Math.Min(CurrentPage * PageSize, TotalRecords);
            _lblRecordInfo.Text = $"Hiển thị {from:N0}–{to:N0} trên tổng {TotalRecords:N0} bản ghi";
        }

        _btnPrev.Enabled = CurrentPage > 1;
        _btnNext.Enabled = CurrentPage < totalPages;

        _btnPrev.ForeColor = _btnPrev.Enabled ? Color.FromArgb(30, 41, 59) : Color.FromArgb(148, 163, 184);
        _btnNext.ForeColor = _btnNext.Enabled ? Color.FromArgb(30, 41, 59) : Color.FromArgb(148, 163, 184);
    }

    private void CboPageSize_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressEvent) return;

        if (int.TryParse(_cboPageSize.SelectedItem?.ToString(), out int newSize) && newSize > 0)
        {
            PageSize = newSize;
            CurrentPage = 1;
            UpdateUiState();
            PageChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BtnPrev_Click(object? sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            UpdateUiState();
            PageChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BtnNext_Click(object? sender, EventArgs e)
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            UpdateUiState();
            PageChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
