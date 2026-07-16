using PdfSharpCore.Drawing;
using QRCoder;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing;
using ZXing.Common;

namespace EsaySoft.Rms.API.Utilities.Helper
{
    public static class CodeImageGenerator
    {
        /// <summary>
        /// Generates a QR code as an XImage (PdfSharp)
        /// </summary>
        public static XImage GenerateQrImage(string payload)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(data);
            byte[] pngBytes = qrCode.GetGraphic(20);

            var ms = new MemoryStream(pngBytes); // DO NOT dispose
            return XImage.FromStream(() => ms);
        }

        /// <summary>
        /// Generates a CODE-128 barcode as an XImage (PdfSharp)
        /// </summary>
        public static XImage GenerateBarcodeImage(string text, int width = 300, int height = 80)
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions
                {
                    Width = width,
                    Height = height,
                    Margin = 2,
                    PureBarcode = true
                }
            };

            var pixelData = writer.Write(text);

            // Create SKBitmap
            using var bitmap = new SKBitmap(pixelData.Width, pixelData.Height, SKColorType.Bgra8888, SKAlphaType.Premul);

            // Copy pixels manually (safe code)
            for (int y = 0; y < pixelData.Height; y++)
            {
                for (int x = 0; x < pixelData.Width; x++)
                {
                    int index = (y * pixelData.Width + x) * 4; // 4 bytes per pixel
                    byte b = pixelData.Pixels[index + 0];
                    byte g = pixelData.Pixels[index + 1];
                    byte r = pixelData.Pixels[index + 2];
                    byte a = pixelData.Pixels[index + 3];

                    bitmap.SetPixel(x, y, new SKColor(r, g, b, a));
                }
            }

            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            var ms = new MemoryStream(data.ToArray()); // DO NOT dispose
            return XImage.FromStream(() => ms);
        }
    }
}
