using System.Security.Cryptography;
using System.Text;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Tiện ích bảo mật:
/// - Kết hợp băm SHA-256 để xác thực đăng nhập và mã hóa đối xứng AES-256 trong cùng cột MatKhauHash (VARCHAR(256))
///   giúp CSDL không bao giờ lưu mật khẩu chữ trần nhưng Quản trị viên (Admin) vẫn giải mã tra cứu được khi cần.
/// - Tương thích ngược 100% với các bản ghi SHA-256 thuần 64 ký tự đã có sẵn trong CSDL.
/// </summary>
public static class SecurityHelper
{
    private static readonly byte[] AesKey = SHA256.HashData(
        Encoding.UTF8.GetBytes("QuanLyTienNuoc_Enterprise_AdminVaultKey_2026_v1"));

    private static readonly Dictionary<string, string> KnownSeedHashes = new(StringComparer.OrdinalIgnoreCase)
    {
        [ComputePureSha256Hex("123456")] = "123456",
        [ComputePureSha256Hex("12345678")] = "12345678",
        [ComputePureSha256Hex("111111")] = "111111",
        [ComputePureSha256Hex("admin")] = "admin",
        [ComputePureSha256Hex("admin123")] = "admin123"
    };

    public static string ComputePureSha256Hex(string plainText)
    {
        if (plainText == null)
            throw new ArgumentNullException(nameof(plainText));

        byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] hashBytes = SHA256.HashData(inputBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    public static string HashPasswordSHA256(string plainText)
    {
        string shaHex = ComputePureSha256Hex(plainText);
        string cipherB64 = EncryptAesBase64(plainText);
        string combined = $"{shaHex}${cipherB64}";
        return combined.Length <= 256 ? combined : shaHex;
    }

    public static bool VerifyPassword(string plainText, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(storedHash))
            return false;

        string trimmed = storedHash.Trim();
        int sepIdx = trimmed.IndexOf('$');
        string shaPart = sepIdx > 0 ? trimmed[..sepIdx] : trimmed;

        string computed = ComputePureSha256Hex(plainText);
        return string.Equals(computed, shaPart, StringComparison.OrdinalIgnoreCase);
    }

    public static bool CanUpgradeHashFormat(string? storedHash)
    {
        return !string.IsNullOrWhiteSpace(storedHash) && !storedHash.Contains('$');
    }

    public static string GiaiMaMatKhauChoAdmin(string? storedHash)
    {
        if (string.IsNullOrWhiteSpace(storedHash))
            return string.Empty;

        string trimmed = storedHash.Trim();
        int sepIdx = trimmed.IndexOf('$');
        if (sepIdx > 0 && sepIdx < trimmed.Length - 1)
        {
            string cipherPart = trimmed[(sepIdx + 1)..];
            string? plain = TryDecryptAesBase64(cipherPart);
            if (!string.IsNullOrEmpty(plain))
                return plain;
        }

        if (KnownSeedHashes.TryGetValue(trimmed, out string? seedPlain))
            return seedPlain;

        return "(Đã băm 1 chiều - Đặt lại MK để xem)";
    }

    private static string EncryptAesBase64(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = AesKey;
        aes.GenerateIV();
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        using ICryptoTransform encryptor = aes.CreateEncryptor();
        byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        byte[] payload = new byte[aes.IV.Length + cipherBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, payload, 0, aes.IV.Length);
        Buffer.BlockCopy(cipherBytes, 0, payload, aes.IV.Length, cipherBytes.Length);
        return Convert.ToBase64String(payload);
    }

    private static string? TryDecryptAesBase64(string base64Payload)
    {
        try
        {
            byte[] payload = Convert.FromBase64String(base64Payload);
            if (payload.Length <= 16)
                return null;

            using var aes = Aes.Create();
            aes.Key = AesKey;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            byte[] iv = new byte[16];
            int cipherLen = payload.Length - 16;
            byte[] cipherBytes = new byte[cipherLen];
            Buffer.BlockCopy(payload, 0, iv, 0, 16);
            Buffer.BlockCopy(payload, 16, cipherBytes, 0, cipherLen);
            aes.IV = iv;

            using ICryptoTransform decryptor = aes.CreateDecryptor();
            byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            return Encoding.UTF8.GetString(plainBytes);
        }
        catch
        {
            return null;
        }
    }
}
