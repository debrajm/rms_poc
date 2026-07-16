using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;
using PdfSharpCore.Pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.GenericDataProcess
{
    public interface IPdfGeneratorService
    {
        PdfDocument DrawPdf<T>(T model, Dictionary<Type, Func<object, IEnumerable<PDFSharpCoreRenderText>>> template, string contentRootPath);
        bool SavePdfDocument(PdfDocument document, string filePath);
        MemoryStream GetPdfDocumentIntoMemoryStream(PdfDocument document);
    }
}
