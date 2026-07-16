using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;
using EsaySoft.Rms.API.Utilities.Helper;
using PdfSharpCore.Drawing;
using System.Runtime.InteropServices;

namespace EsaySoft.Rms.API.Utilities.Templates
{

    public static class PdfTemplate
    {
        public static void DrawLayout(XGraphics renderer, string contentRootPath)
        {
            var path = Path.Combine(contentRootPath, "InternalAssets", "PDF", "Images");
            //Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "InternalAssets", "PDF", "Images");
            if (File.Exists($"{path}//BackgroundLayer_ultra.jpg"))
                renderer.DrawImage(PdfSharpCore.Drawing.XImage.FromFile($"{path}//BackgroundLayer_ultra.jpg"), 35, 205, 542, 631.5);
            //if (File.Exists($"{path}//BlueRectangle_ultra.jpg"))
            //    renderer.DrawImage(PdfSharpCore.Drawing.XImage.FromFile($"{path}//BlueRectangle_ultra.jpg"), 10, 120, 575, 155);

            var logoPath = $"{path}//AzeriLogo_ultra.jpg";
            if (File.Exists(logoPath))
            {
                using var logo = PdfSharpCore.Drawing.XImage.FromFile(logoPath);

                double logoWidth = 160; // desired width
                double ratio = logo.PixelHeight / (double)logo.PixelWidth;
                double logoHeight = logoWidth * ratio;

                renderer.DrawImage(
                    logo,
                    415,
                    60,
                    logoWidth,
                    logoHeight
                );
            }
        }

        public static Dictionary<Type, Func<object, IEnumerable<PDFSharpCoreRenderText>>> RenderGasBillTemplate = new()
        {
            {
                typeof(BillingModel), obj =>
                {
                    var billModel = (BillingModel)obj;
                    var dateFormat = billModel.CompanySetting?.DateFormat ?? "dd/MM/yyyy";
                    var culture = CurrencyCultureHelper.GetCultureForCurrency(string.Empty);
                    var currencySymbol = billModel.CompanySetting?.Currency?.CurrencySymbol ?? "";

                    // ================= QR CODE and BAR Code genration =================
                    string qrPayload =
                                $"{billModel.BillingHeader?.ConsumerNo}|" +
                                $"{billModel.BillingHeader?.BillNo}|" +
                                $"{billModel.BillingHeader?.TotalPayableAmount:N3}|" +
                                $"{billModel.BillingHeader?.BillDueDate:dd/MM/yyyy}";
                    XImage qrImage = CodeImageGenerator.GenerateQrImage(qrPayload);

                    XImage barcode = CodeImageGenerator.GenerateBarcodeImage("123456789012");
                    // ================= FONTS =================
                    XFont F(double s, bool b = false)
                    {
                        string fontName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "Arial" : "Liberation Sans";
                        return new XFont(fontName, s, b ? XFontStyle.Bold : XFontStyle.Regular);
                    }

                    var f7b = F(7, true);
                    var f8 = F(8);
                    var f8b = F(8, true);
                    var f9b = F(9, true);
                    var f10 = F(10);
                    var f10b = F(10, true);
                    var f11b = F(11, true);
                    var f14b = F(14, true);
                    var f17b = F(17, true);

                    // ================= BRUSHES =================
                    var dark = XBrushes.DarkSlateGray;
                    var blue = XBrushes.SteelBlue;
                    var white = XBrushes.White;
                    var black = XBrushes.Black;

                    var measure = XGraphics.CreateMeasureContext(
                        new XSize(1000, 1000),
                        XGraphicsUnit.Point,
                        XPageDirection.Downwards);

                    PDFSharpCoreRenderText Txt(string t, XFont f, XBrush b, double x, double y, string[]? p = null)
                        => new() { Text = t, Font = f, Brush = b, Point = new XPoint(x, y), Placeholders = p };

                    PDFSharpCoreRenderText TxtR(string t, XFont f, XBrush b, double rx, double y)
                    {
                        var w = measure.MeasureString(t, f).Width;
                        return Txt(t, f, b, rx - w, y);
                    }

                    IEnumerable<PDFSharpCoreRenderText> TxtWrap(string text,XFont font,XBrush brush, double x,double y, double maxWidth,double lineHeight)
                    {
                        if (string.IsNullOrWhiteSpace(text))
                            yield break;

                        var words = text.Split(' ');
                        var line = string.Empty;

                        foreach (var word in words)
                        {
                            var testLine = string.IsNullOrEmpty(line) ? word : line + " " + word;
                            var size = measure.MeasureString(testLine, font);

                            if (size.Width <= maxWidth)
                            {
                                line = testLine;
                            }
                            else
                            {
                                yield return Txt(line, font, brush, x, y);
                                y += lineHeight;
                                line = word;
                            }
                        }

                        if (!string.IsNullOrEmpty(line))
                            yield return Txt(line, font, brush, x, y);
                    }

                    PDFSharpCoreRenderText Rect(double x,double y,double w,double h,XColor? fill = null,XColor? stroke = null,double? radius = 0)
                        => new(){IsRectangle = true,IsRoundedRectangle = radius > 0,CornerRadius = radius,X = x,Y = y, Width = w,Height = h,FillColor = fill,StrokeColor = stroke,LineWidth = stroke != null ? 1 : 0};

                    PDFSharpCoreRenderText Line(double x1,double y1,double x2,double y2,XColor? stroke = null,double lineWidth = 1,XDashStyle? dashStyle = XDashStyle.Solid)
                        => new(){IsLine = true,X1 = x1,Y1 = y1,X2 = x2,Y2 = y2,StrokeColor = stroke,LineWidth = stroke != null ? lineWidth : 0, DashStyle = dashStyle };

                    string BL(string k) => Resources.Gas.GasBill.ResourceManager.GetString(k, new System.Globalization.CultureInfo("en")) ?? k;

                    var L = new List<PDFSharpCoreRenderText>();
                    // ======================================================
                    // HEADER
                    // ======================================================
                    L.Add(Txt($"{BL("InvoiceNo")}:", f10b, dark, 20, 30));
                    L.Add(Txt($"{billModel.BillingHeader?.BillNo}", f9b, dark, 80, 30));

                    L.Add(Txt($"{BL("InvoiceDate")}:", f10b, dark, 20, 45));
                    L.Add(Txt(billModel.BillingHeader?.BillDate?.ToString(dateFormat) ?? "", f9b, dark, 90, 45));

                    L.Add(Txt($"{BL("Period")}:", f10b, dark, 150, 45));
                    L.Add(Txt($"{billModel.ConsumerMeterInfo?.PreviousReadingDate:dd/MM/yyyy}  {BL("To")}  {billModel.ConsumerMeterInfo?.CurrentReadingDate:dd/MM/yyyy}",f9b, dark, 190, 45));
                    // Barcode
                    L.Add(new PDFSharpCoreRenderText { IsImage = true, Image = barcode, X = 400, Y = 20, Width = 180,  Height = 20 });

                    L.Add(Txt(BL("GasConsumptionInvoice"), f17b, blue, 20, 70));

                    // TollFreeText Info
                     L.Add(Txt(BL("TollFreeText"), f9b, black, 20, 85));
                    //Txt(BL("TollFreeNumber"), f9b, black, 250, 95);
                     L.Add(Txt(BL("CompanySite"), f9b, black, 20, 95));

                    // ======================================================
                    // CONSUMER SUMMARY (BLUE PANEL – 3x3 GRID)
                    // ======================================================
                    L.Add(Rect(15, 110, 560, 140, XColor.FromArgb(30, 90, 160),radius: 8));

                    int c1 = 25, c2 = 210, c3 = 395;
                    int r1 = 130, r2 = 165, r3 = 200;

                    // Row 1
                    L.Add(Txt(BL("Name"), f9b, white, c1, r1));
                    L.Add(Txt(BL("ConsumerType"), f9b, white, c2, r1));
                    L.Add(Txt(BL("ConsumerNumber"), f9b, white, c3, r1));
                    L.Add(Txt(billModel.BillingHeader?.ConsumerName ?? "", f8b, white, c1, r1 + 15));
                    L.Add(Txt(billModel.TariffCategorySupplyType?.Classification ?? "", f8b, white, c2, r1 + 15));
                    L.Add(Txt(billModel.BillingHeader?.ConsumerNo ?? "", f8b, white, c3, r1 + 15));

                    // Row 2
                    L.Add(Txt(BL("ConnectionDate"), f9b, white, c1, r2));
                    L.Add(Txt(BL("MobileNumber"), f9b, white, c2, r2));
                    L.Add(Txt(BL("AmountDue"), f9b, white, c3, r2));
                    L.Add(Txt(billModel.TariffCategorySupplyType?.ServiceStartDate?.ToString(dateFormat) ?? "",f8b, white, c1, r2 + 15));
                    L.Add(Txt(billModel.BillingHeader?.PhoneNumber ?? "", f8b, white, c2, r2 + 15));
                    L.Add(Txt((billModel.BillingHeader?.TotalPayableAmount ?? 0M).ToString("N3", culture),f8b, white, c3, r2 + 15));

                    // Row 3
                    L.Add(Txt(BL("Address"), f9b, white, c1, r3));
                    L.Add(Txt(BL("BillingPostCode"), f9b, white, c2, r3));
                    L.Add(Txt(BL("AmountDueDate"), f9b, white, c3, r3));
                    L.AddRange(TxtWrap(billModel.BillingHeader?.ConsumerAddress ?? "",f8,white, c1, r3 + 15, 160, 12));
                    L.Add(Txt(billModel.BillingHeader?.BillingPostCode ?? "", f8b, white, c2, r3 + 15));
                    L.Add(Txt(billModel.BillingHeader?.BillDueDate?.ToString(dateFormat) ?? "", f8b, white, c3, r3 + 15));

                    // ======================================================
                    // METER & BILLING DETAILS (3x3 GRID)
                    // ======================================================
                    int mY = 275;
                    // Header
                    L.Add(Txt(BL("MeterAndBillingDetail"), f9b, black, 25, mY - 12));
                    L.Add(Rect(15, mY - 5, 560, 110, stroke: XColors.Blue,radius: 8)); 

                    // Row 1
                    L.Add(Txt(BL("MeterNo"), f8b, black, c1, mY + 5));
                    L.Add(Txt(BL("TariffName"), f8b, black, c2, mY + 5));
                    L.Add(Txt(BL("MeterStatus"), f8b, black, c3, mY + 5));

                    L.Add(Txt(billModel.ConsumerMeterInfo?.MeterNo ?? "", f9b, blue, c1, mY + 20));
                    L.Add(Txt(billModel.TariffCategorySupplyType?.TariffCategoryDesc ?? "", f9b, blue, c2, mY + 20));
                    L.Add(Txt(billModel.ConsumerMeterInfo?.Status ?? "", f9b, blue, c3, mY + 20));

                    // Row 2
                    L.Add(Txt(BL("CurrentReading"), f8b, black, c1, mY + 40));
                    L.Add(Txt(BL("PreviousReading"), f8b, black, c2, mY + 40));
                    L.Add(Txt($"{BL("Consumption")} (m³)", f8b, black, c3, mY + 40));

                    L.Add(Txt($"{billModel.ConsumerMeterInfo?.CurrentReading}", f9b, dark, c1, mY + 55));
                    L.Add(Txt($"{billModel.ConsumerMeterInfo?.PreviousReading}", f9b, dark, c2, mY + 55));
                    L.Add(Txt($"{billModel.BillingHeader?.TotalConsumtionUnit}", f9b, dark, c3, mY + 55));

                    // Row 3
                    L.Add(Txt(BL("CurrentReadingDate"), f8b, black, c1, mY + 75));
                    L.Add(Txt(BL("PreviousReadingDate"), f8b, black, c2, mY + 75));
                    L.Add(Txt(BL("MultiplicationFactor"), f8b, black, c3, mY + 75));

                    L.Add(Txt(billModel.ConsumerMeterInfo?.CurrentReadingDate?.ToString(dateFormat) ?? "", f9b, dark, c1, mY + 90));
                    L.Add(Txt(billModel.ConsumerMeterInfo?.PreviousReadingDate?.ToString(dateFormat) ?? "", f9b, dark, c2, mY + 90));
                    L.Add(Txt((billModel.ConsumerMeterInfo?.Cf ?? 0m).ToString("N3"), f9b, dark, c3, mY + 90));

                    // ======================================================
                    // Current Billing Charges and Total Perticulars
                    // ======================================================
                    // Left table: Current Billing Charges
                    int startX = 15;
                    int startY = mY + 115;
                    int tableWidth = 280;
                    int rowHeight = 16;
                    int headerHeight = 18;

                    // Header background
                    L.Add(Rect(startX, startY,tableWidth,headerHeight, fill: XColors.LightBlue, stroke: XColors.Blue,radius: 8));

                    // Header text
                    L.Add(Txt(BL("CurrentBillingCharges"), f9b, dark, startX + 5, startY + 13));
                    L.Add(TxtR($"{BL("Amount")} {currencySymbol}", f9b, dark, startX + tableWidth - 5, startY + 13));

                    // Move Y below header
                    int y = startY + headerHeight;

                    // Calculate table height dynamically
                    int tableHeight = headerHeight + (billModel.BillingHeader!.BillingDetails!.Count * rowHeight);

                    // Outer border
                    L.Add(Rect(startX,startY,tableWidth,tableHeight,stroke: XColors.Blue, radius : 8));

                    // Table rows
                    foreach (var d in billModel.BillingHeader.BillingDetails)
                    {
                        // Left column – description
                        L.Add(Txt(d.TariffComponentShortDesc ?? "",f8,black,startX + 5, y + 12));

                        // Right column – amount (right-aligned)
                        L.Add(TxtR($"{d.TotalPrice:N3}",f8,black,startX + tableWidth - 5,y + 12));

                        y += rowHeight;
                    }

                    //Right table: Total Particulars (match image)
                    int startXR = 310;
                    int startYR = mY + 115;
                    int tableWidthR = 265;
                    int headerHeightR = 18;
                    int rowHeightR = 16;

                    // Header background
                    L.Add(Rect(startXR,startYR,tableWidthR,headerHeightR,fill: XColors.LightBlue,stroke: XColors.Blue, radius : 8));

                    // Header text
                    L.Add(Txt(BL("Particulars"), f9b, dark, startXR + 5, startYR + 13));
                    L.Add(TxtR($"{BL("BillAmount")} ({currencySymbol})", f9b, dark, startXR + tableWidthR - 5, startYR + 13));

                    // Row start Y
                    int y1 = startYR + headerHeightR;

                    // Outer border
                    int tableHeightR = headerHeightR + (6 * rowHeightR) + 10;
                    L.Add(Rect(startXR,startYR,tableWidthR,tableHeightR,stroke: XColors.Blue, radius : 8));

                    // ===== Rows =====
                    void AddRow(string label, string value, bool bold = false)
                    {
                        var lf = bold ? f9b : f8;
                        var rf = bold ? f9b : f8;

                        L.Add(Txt(label, lf, black, startXR + 5, y1 + 12));
                        L.Add(TxtR(value, rf, black, startXR + tableWidthR - 5, y1 + 12));

                        y1 += rowHeightR;
                    }

                    // Normal rows
                    AddRow(BL("TotalEnergyCharge"), $"{billModel.BillingHeader?.TotalEnergyCharge:N3}");
                    AddRow(BL("TotalTaxAmount"), $"{billModel.BillingHeader?.TotalTaxAmount:N3}");
                    AddRow(BL("TotalRebateAmount"), $"{billModel.BillingHeader?.TotalRebateAmount:N3}");
                    AddRow(BL("TotalArrears"), $"{billModel.BillingHeader?.ArrearAmount:N3}");
                    AddRow(BL("LastPaidAmount"), $"{billModel.PaymentCollection?.Paidamount:N3}");

                    // Dotted separator
                    L.Add(Line(startXR + 5,y1 + 2,startXR + tableWidthR - 5,y1 + 2,stroke: XColors.Gray,lineWidth: 0.5,dashStyle: XDashStyle.Dot));

                    y1 += 6;

                    // Final total (bold)
                    AddRow(BL("TotalBillAmount"),$"{billModel.BillingHeader?.TotalPayableAmount:N3} {currencySymbol}", bold: true);

                    // ======================================================
                    // PAYMENT SUMMARY TABLE (MATCH IMAGE)
                    // ======================================================
                    int bX = 15;
                    int bY = Math.Max(y, y1) + 20;

                    int headerH = 22;
                    int rowH = 26;
                    int boxWidth = 400;

                    // Column widths (sum = boxWidth)
                    int[] colWidths = { 100, 100, 100, 100 };

                    // Calculate column X positions
                    int[] colX = new int[colWidths.Length + 1];
                    colX[0] = bX;
                    for (int i = 0; i < colWidths.Length; i++)
                        colX[i + 1] = colX[i] + colWidths[i];

                    // Colors
                    var borderColor = XColors.SteelBlue;
                    var headerFill = XColors.Transparent; //XColor.FromArgb(235, 242, 250);

                    // OUTER BORDER
                    L.Add(Rect(bX,bY,boxWidth,headerH + rowH,stroke: borderColor, radius : 8));

                    // HEADER BACKGROUND
                    L.Add(Rect(bX,bY,boxWidth, headerH,fill: headerFill, radius : 8));

                    // VERTICAL LINES
                    //for (int i = 1; i < colX.Length - 1; i++)
                    //{
                    //    L.Add(Line(colX[i],bY, colX[i],bY + headerH + rowH,borderColor));
                    //}

                    // HORIZONTAL LINE BELOW HEADER
                    L.Add(Line(bX,bY + headerH,bX + boxWidth,bY + headerH));

                    // HEADER TEXT
                    string[] headers ={BL("ConsumerNumber"),BL("TotalBillAmount"),BL("AmountDueDate"),BL("AmountAfterDueDate")};
                    for (int i = 0; i < headers.Length; i++)
                    {
                        L.Add(Txt(headers[i],f8b,dark,colX[i] + 6,bY + 15));
                    }

                    // DATA ROW
                    int dataY = bY + headerH;
                    L.Add(Txt(billModel.BillingHeader?.ConsumerNo ?? "",f7b,black,colX[0] + 6,dataY + 17));
                    L.Add(Txt($"{billModel.BillingHeader?.TotalPayableAmount:N3}",f7b,black,colX[1] + 6,dataY + 17));
                    L.Add(Txt(billModel.BillingHeader?.BillDueDate?.ToString(dateFormat) ?? "",f7b,black,colX[2] + 6,dataY + 17));
                    L.Add(Txt($"{billModel.BillingHeader?.TotalPayableAmount:N3}",f7b,black,colX[3] + 6, dataY + 17));

                    // ================= QR (RIGHT ALIGNED) =================
                    int pageRight = 15 + 560;
                    int qrSize = 85;

                    int qrX = pageRight - qrSize;
                    int qrY = bY;

                    L.Add(new PDFSharpCoreRenderText
                    {
                        IsImage = true,
                        Image = qrImage,
                        X = qrX,
                        Y = qrY,
                        Width = qrSize,
                        Height = qrSize
                    });

                    var qrLabel = BL("ScanToPayBill");
                    var qw = measure.MeasureString(qrLabel, f8).Width;
                    L.Add(Txt(qrLabel, f8, black, qrX + (qrSize - qw) / 2, qrY + qrSize + 12));


                    // ================= FOOTER =================
                    int footerX = 15;
                    int footerWidth = 560;
                    int fY = bY + 110;

                    var topFooter = BL("FooterTopText");
                    var tw = measure.MeasureString(topFooter, f8).Width;
                    L.Add(Txt(topFooter, f8, black, footerX + (footerWidth - tw) / 2, fY));

                    int midY = fY + 8;
                    L.Add(Rect(footerX, midY, footerWidth, 18, XColor.FromArgb(30, 60, 140), radius:8));

                    var midText = BL("FooterMiddleText");
                    var mw = measure.MeasureString(midText, f8).Width;
                    L.Add(Txt(midText, f8, white, footerX + (footerWidth - mw) / 2, midY + 13));

                    L.AddRange(TxtWrap(
                        BL("FooterDownText"),
                        f8, black,
                        footerX,
                        midY + 30,
                        footerWidth,
                        12));

                    return L;
                }
            }
        };
    }
}

