using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.Templates;
using Microsoft.Extensions.Configuration;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System.Collections.Generic;
using System.Globalization;
using PdfSharpCore.Pdf.IO;

namespace EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl
{
    public class PdfGeneratorService : IPdfGeneratorService
    {
        private readonly double _billDueDays;
        public PdfGeneratorService(IConfiguration configuration)
        {
            _billDueDays = Convert.ToDouble(configuration["BillDueDays"] ?? "15");
        }

        public bool SavePdfDocument(PdfDocument document, string filePath)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Invalid file path", nameof(filePath));

            if (document.Pages.Count == 0)
            {
                document.AddPage(); // create at least one page
            }
            document.Save(filePath);
            document.Close();
            return true;
        }

        public PdfDocument DrawPdf<T>(T model, Dictionary<Type, Func<object, IEnumerable<PDFSharpCoreRenderText>>> template, string contentRootPath)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var type = typeof(T);

            if (!template.TryGetValue(type, out var renderFunc))
                return null!;

            var templateData = renderFunc(model);
            return RenderPDF(templateData, contentRootPath);
        }

        public MemoryStream GetPdfDocumentIntoMemoryStream(PdfDocument document)
        {
            var stream = new MemoryStream();
            document.Save(stream, false); // false = keep stream open
            stream.Position = 0;
            document.Dispose(); // Dispose here now that we've saved it
            return stream;
        }

        private PdfDocument RenderPDF(IEnumerable<PDFSharpCoreRenderText> renderTexts, string contentRootPath)
        {
            var document = new PdfDocument(); // do NOT wrap in 'using'

            PdfPage page = document.AddPage();
            page.Width = XUnit.FromPoint(600);   // adjust as needed
            page.Height = XUnit.FromPoint(900);

            using (var gfx = XGraphics.FromPdfPage(page))
            {
                PdfTemplate.DrawLayout(gfx, contentRootPath);

                foreach (var renderText in renderTexts)
                {
                    renderText.Text ??= string.Empty;

                    if (renderText.IsLine)
                    {
                        gfx.DrawLine(new XPen(renderText.LineColor, 0.7),
                                     new XPoint(renderText.X, renderText.Y),
                                     new XPoint(renderText.LineEndX, renderText.Y));
                    }
                    else if (renderText.IsRectangle)
                    {
                        XBrush? brush = renderText.FillColor != default ? new XSolidBrush(renderText.FillColor ?? XColors.Transparent) : null;
                        XPen? pen = renderText.StrokeColor != default && renderText.LineWidth > 0
                                     ? new XPen(renderText.StrokeColor ?? XColors.Transparent, renderText.LineWidth)
                                     : null;

                        if (brush != null && pen != null)
                            gfx.DrawRectangle(pen, brush, renderText.X, renderText.Y, renderText.Width, renderText.Height);
                        else if (pen != null)
                            gfx.DrawRectangle(pen, renderText.X, renderText.Y, renderText.Width, renderText.Height);
                        else if (brush != null)
                            gfx.DrawRectangle(brush, renderText.X, renderText.Y, renderText.Width, renderText.Height);
                    }
                    else if (renderText.IsImage.GetValueOrDefault() && renderText.Image != null)
                    {
                        gfx.DrawImage(renderText.Image, renderText.X, renderText.Y, renderText.Width, renderText.Height);
                    }
                    else
                    {
                        gfx.DrawString(renderText.Text, renderText.Font, renderText.Brush, renderText.Point);
                    }
                }
            }

            return document; // caller is responsible for disposing
        }

    }
    public class PDFSharpCoreRenderText
    {
        public string Text { get; set; }
        public XPoint Point { get; set; }
        public XFont Font { get; set; }
        public XBrush Brush { get; set; }
        public XPoint Position { get; set; }
        public string[] Placeholders { get; set; }
        public double X { get; set; }                 // Start X
        public double Y { get; set; }                 // Start Y

        // Optional line properties
        public bool IsLine { get; set; } = false;
        public double LineEndX { get; set; }
        public double LineEndY { get; set; }
        public double LineThickness { get; set; } = 1;
        public XColor LineColor { get; set; } = XColors.Black;
        public bool IsRectangle { get; set; } = false;
        public bool IsRoundedRectangle { get; set; } = false;
        public double Width { get; set; }                 // Start X
        public double Height { get; set; }
        public XColor? FillColor { get; set; }

        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public XColor? StrokeColor { get; set; }
        public double LineWidth { get; set; }
        public XDashStyle? DashStyle { get; set; }
        public bool? IsImage { get; set; } = false;
        public XImage? Image { get; set; }
        public double? CornerRadius { get; set; }
    }
}

