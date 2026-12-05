using System.ComponentModel;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Hộp thoại Modal Ban hành Đợt Bảng giá nước mới xếp dọc 1 cột:
/// Tự động kế thừa danh sách 7 bậc thang từ biểu giá gốc đang chọn để Admin chỉnh đơn giá mới nhanh chóng
/// </summary>
public partial class frmBangGiaDialog : Form
{
    private readonly BangGiaNuocBLL _bangGiaBll = new();
    private readonly int _templateMaBangGia;
    private BindingList<ChiTietBacGiaDTO> _dsBacDraft = new();

    public int CreatedMaBangGia { get; private set; }

    public frmBangGiaDialog(int templateMaBangGia = 0)
    {
        _templateMaBangGia = templateMaBangGia;
        InitializeComponent();

        dtpNgayHieuLuc.Value = DateTime.Today;

        UiGridHelper.ApplyEnterpriseStyle(dgvBacMoi, readOnly: false);
        dgvBacMoi.SelectionMode = DataGridViewSelectionMode.CellSelect;
        dgvBacMoi.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        dgvBacMoi.ColumnHeadersHeight = 36;
        dgvBacMoi.RowTemplate.Height = 32;

        UiHelper.StyleButton(btnLuu, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnHuy, UiHelper.NeutralColor);
        UiGridHelper.DisableMnemonicsRecursive(this);

        CauHinhCotBacGia();
    }

    private void CauHinhCotBacGia()
    {
        dgvBacMoi.AutoGenerateColumns = false;
        dgvBacMoi.Columns.Clear();

        dgvBacMoi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.TenNhomDoiTuong),
            HeaderText = "Nhóm đối tượng",
            ReadOnly = true,
            FillWeight = 150
        });
        dgvBacMoi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.BacThu),
            HeaderText = "Bậc",
            ReadOnly = true,
            FillWeight = 52
        });
        dgvBacMoi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.KhoangMucHienThi),
            HeaderText = "Định mức (1 hộ chuẩn)",
            ReadOnly = true,
            FillWeight = 145
        });
        dgvBacMoi.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colDonGia",
            DataPropertyName = nameof(ChiTietBacGiaDTO.DonGia),
            HeaderText = "Đơn giá mới (đ/m³) [Sửa]",
            ReadOnly = false,
            FillWeight = 135,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 105, 161),
                BackColor = Color.FromArgb(240, 249, 255)
            }
        });

        UiGridHelper.ConfigureColumnAlignmentAndSort(
            dgvBacMoi,
            allowSort: false,
            nameof(ChiTietBacGiaDTO.BacThu),
            nameof(ChiTietBacGiaDTO.DonGia));
    }

    private void frmBangGiaDialog_Load(object? sender, EventArgs e)
    {
        List<ChiTietBacGiaDTO> sourceBac;
        try
        {
            sourceBac = _templateMaBangGia > 0
                ? _bangGiaBll.LayChiTietTheoBangGia(_templateMaBangGia)
                    .Select(x => new ChiTietBacGiaDTO
                    {
                        NhomDoiTuong = x.NhomDoiTuong,
                        BacThu = x.BacThu,
                        TuMuc = x.TuMuc,
                        DenMuc = x.DenMuc,
                        DonGia = x.DonGia
                    }).ToList()
                : _bangGiaBll.TaoDanhSachBacMacDinh();
        }
        catch
        {
            sourceBac = _bangGiaBll.TaoDanhSachBacMacDinh();
        }

        if (sourceBac.Count == 0)
            sourceBac = _bangGiaBll.TaoDanhSachBacMacDinh();

        _dsBacDraft = new BindingList<ChiTietBacGiaDTO>(sourceBac);
        dgvBacMoi.DataSource = _dsBacDraft;

        UiGridHelper.FitVerticalDialogHeight(this, pnlHeader, pnlBody, tlpForm, pnlFooter);
        CenterToParent();
        txtTenBangGia.Focus();
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        dgvBacMoi.EndEdit();

        try
        {
            var bgMoi = new BangGiaNuocDTO
            {
                TenBangGia = txtTenBangGia.Text,
                NgayHieuLuc = dtpNgayHieuLuc.Value.Date,
                TyLeVAT = nudTyLeVAT.Value,
                TyLePhiBVMT = nudTyLeBVMT.Value,
                DangApDung = chkApDungNgay.Checked,
                GhiChu = txtGhiChu.Text
            };

            CreatedMaBangGia = _bangGiaBll.ThemBangGiaMoi(bgMoi, _dsBacDraft.ToList());
            UiHelper.ShowInfo($"Đã ban hành đợt Bảng giá mới #{CreatedMaBangGia} thành công!");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
