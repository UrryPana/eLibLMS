using QRCoder;

namespace eLibrary.Services;

public interface IQrCodeService
{
    string GenerateQrCodeBase64(string payload);
}

public class QrCodeService : IQrCodeService
{
    public string GenerateQrCodeBase64(string payload)
    {
        if (string.IsNullOrWhiteSpace(payload)) return string.Empty;

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrCodeData);
        byte[] qrCodeBytes = qrCode.GetGraphic(20);
        return Convert.ToBase64String(qrCodeBytes);
    }
}
