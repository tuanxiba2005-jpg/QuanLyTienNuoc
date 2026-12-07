using QuanLyTienNuoc.BLL;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Đăng nhập hệ thống tinh gọn, hiện đại
/// </summary>
public partial class frmLogin : Form
{
    private readonly NguoiDungBLL _nguoiDungBll = new();

    public frmLogin()
    {
        InitializeComponent();
        UiHelper.StyleButton(btnDangNhap, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnThoat, Color.FromArgb(148, 163, 184));
        UiGridHelper.DisableMnemonicsRecursive(this);
    }

    private void frmLogin_Load(object? sender, EventArgs e)
    {
        txtTenDangNhap.Focus();
    }

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        txtMatKhau.PasswordChar = chkHienMatKhau.Checked ? '\0' : '●';
    }

    private void btnDangNhap_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        btnDangNhap.Enabled = false;

        try
        {
            _nguoiDungBll.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);

            Hide();
            using var mainForm = new frmMain();
            mainForm.ShowDialog(this);

            if (mainForm.IsLoggingOut)
            {
                txtMatKhau.Clear();
                Show();
                txtTenDangNhap.Focus();
                txtTenDangNhap.SelectAll();
            }
            else
            {
                Close();
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            UiHelper.ShowWarning(ex.Message, "Đăng nhập không thành công");
            txtMatKhau.SelectAll();
            txtMatKhau.Focus();
        }
        catch (ArgumentException ex)
        {
            UiHelper.ShowWarning(ex.Message, "Thiếu thông tin");
        }
        catch (Exception ex)
        {
            if (UiHelper.Confirm(
                    $"Không thể kết nối máy chủ SQL Server:\r\n{ex.Message}\r\n\r\nBạn có muốn mở bảng Cấu hình kết nối SQL Server không?",
                    "Lỗi kết nối CSDL"))
            {
                using var frm = new frmCauHinhKetNoi();
                frm.ShowDialog(this);
            }
        }
        finally
        {
            btnDangNhap.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    private void btnThoat_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }
}
