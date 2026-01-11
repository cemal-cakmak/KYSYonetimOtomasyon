using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace KYSYonetimOtomasyonWebUI.Helpers
{
    public static class QrCodeHelper
    {
        /// <summary>
        /// Metin için QR kod oluşturur ve byte array olarak döndürür
        /// </summary>
        /// <param name="text">QR kod içeriği</param>
        /// <param name="pixelsPerModule">QR kod piksel boyutu (varsayılan: 20)</param>
        /// <returns>PNG formatında QR kod byte array</returns>
        public static byte[] GenerateQrCode(string text, int pixelsPerModule = 20)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    using (Bitmap qrCodeImage = qrCode.GetGraphic(pixelsPerModule))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            qrCodeImage.Save(ms, ImageFormat.Png);
                            return ms.ToArray();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// QR kod için Base64 string oluşturur (HTML'de direkt kullanım için)
        /// </summary>
        /// <param name="text">QR kod içeriği</param>
        /// <param name="pixelsPerModule">QR kod piksel boyutu (varsayılan: 20)</param>
        /// <returns>Base64 formatında QR kod string</returns>
        public static string GenerateQrCodeBase64(string text, int pixelsPerModule = 20)
        {
            byte[] qrCodeBytes = GenerateQrCode(text, pixelsPerModule);
            return Convert.ToBase64String(qrCodeBytes);
        }

        /// <summary>
        /// QR kod için data URI oluşturur (img src'de direkt kullanım için)
        /// </summary>
        /// <param name="text">QR kod içeriği</param>
        /// <param name="pixelsPerModule">QR kod piksel boyutu (varsayılan: 20)</param>
        /// <returns>Data URI formatında QR kod string</returns>
        public static string GenerateQrCodeDataUri(string text, int pixelsPerModule = 20)
        {
            string base64 = GenerateQrCodeBase64(text, pixelsPerModule);
            return $"data:image/png;base64,{base64}";
        }
    }
}

