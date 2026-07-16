using System.Globalization;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using CsvHelper;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl
{
    public class GenericDataProcessService : IGeneticDataProcessService
    {

        private readonly IStringLocalizer<SharedResource> _localizer;
        public GenericDataProcessService(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;
        }

        public List<T> FilterListData<T>(List<T> dataList, string searchFieldName, string? searchValue, string? dataType)
        {
            var predicate = GetFilterExpression<T>(searchFieldName, searchValue, dataType);

            var _data = dataList.AsQueryable().Where(predicate).ToList();

            return _data;
        }

        public Expression<Func<T, bool>> GetFilterExpression<T>(string searchFieldName, string? searchValue, string? dataType)
        {
            var entity = Expression.Parameter(typeof(T), "entity");
            var property = Expression.Property(entity, searchFieldName);
            Expression constant = Expression.Constant(searchValue);

            switch (dataType?.ToLower())
            {
                case "int":
                    constant = Expression.Constant(Convert.ToInt32(searchValue));
                    break;
                case "long":
                    constant = Expression.Constant(Convert.ToInt64(searchValue));
                    break;
                case "smallint":
                    constant = Expression.Constant(Convert.ToInt16(searchValue));
                    break;
                case "bool":
                    constant = Expression.Constant(Convert.ToBoolean(searchValue));
                    break;
                case "date":
                case "datetime":
                    constant = Expression.Constant(Convert.ToDateTime(searchValue));
                    break;
                case "decimal":
                    constant = Expression.Constant(Convert.ToDecimal(searchValue));
                    break;
                case "double":
                    constant = Expression.Constant(Convert.ToDouble(searchValue));
                    break;
                case "string":
                    var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
                    var isNullOrEmptyMethod = typeof(string).GetMethod("IsNullOrEmpty", new[] { typeof(string) });

                    var isPropertyNullOrEmpty = Expression.Call(isNullOrEmptyMethod, property);

                    var toLowerProperty = Expression.Condition(
                        isPropertyNullOrEmpty,
                        Expression.Constant(string.Empty),
                        Expression.Call(property, toLowerMethod)
                    );

                    var toLowerSearchValue = searchValue.ToLower();
                    constant = Expression.Constant(toLowerSearchValue);

                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

                    return Expression.Lambda<Func<T, bool>>(
                        Expression.AndAlso(
                            Expression.Not(isPropertyNullOrEmpty),
                            Expression.Call(toLowerProperty, containsMethod, constant)
                        ),
                        entity
                    );

                default:
                    throw new NotSupportedException($"The data type '{dataType}' is not supported.");
            }

            var expr = Expression.Equal(property, constant);
            return Expression.Lambda<Func<T, bool>>(expr, entity);
        }

        public List<T> UsePagingSortingInData<T>(List<T> dataList, int pageNo, int pageSize, string? orderFieldName, bool orderByFlag)
        {
            if (pageNo >= 0 && pageSize > 0)
                dataList = this.PagingData<T>(dataList, pageNo, pageSize);
            if (!string.IsNullOrEmpty(orderFieldName))
                return this.SortData<T>(dataList, orderFieldName, orderByFlag);
            else
                return dataList;
        }

        public List<T> PagingData<T>(List<T> source, int pageNo, int pageSize)
        {
            return source.Skip(pageNo * pageSize).Take(pageSize).ToList();
        }

        public List<T> SortData<T>(List<T> source, string orderFieldName, bool orderByFlag)
        {
            var parameter = Expression.Parameter(typeof(T), orderFieldName);

            var property = Expression.Property(parameter, orderFieldName);

            var lambda = Expression.Lambda<Func<T, object>>(Expression.Convert(property, typeof(object)), parameter);

            return orderByFlag ? source.AsEnumerable().OrderBy(lambda.Compile()).ToList() : source.AsEnumerable().OrderByDescending(lambda.Compile()).ToList();
        }
        public IQueryable<T> FilterListData<T>(IQueryable<T> dataList, string searchFieldName, string searchValue, string dataType)
        {
            var predicate = GetFilterExpression<T>(searchFieldName, searchValue, dataType);

            var _data = dataList.AsQueryable().Where(predicate);

            return _data;
        }

        public IQueryable<T> UsePagingSortingInData<T>(IQueryable<T> dataList, int pageNo, int pageSize, string orderFieldName, bool orderByFlag)
        {
            if (!string.IsNullOrEmpty(orderFieldName))
                dataList = this.SortData<T>(dataList, orderFieldName, orderByFlag);
            if (pageNo >= 0 && pageSize > 0)
                return this.PagingData<T>(dataList, pageNo, pageSize);
            else
                return dataList;
        }

        public IQueryable<T> PagingData<T>(IQueryable<T> source, int pageNo, int pageSize)
        {
            return source.Skip(pageNo * pageSize).Take(pageSize);
        }

        public IQueryable<T> SortData<T>(IQueryable<T> source, string orderFieldName, bool orderByFlag)
        {
            var parameter = Expression.Parameter(typeof(T), orderFieldName);

            var property = Expression.Property(parameter, orderFieldName);

            var lambda = Expression.Lambda<Func<T, object>>(Expression.Convert(property, typeof(object)), parameter);

            return orderByFlag ? source.OrderBy(lambda) : source.OrderByDescending(lambda);
        }

        public byte[] GenerateExcel<T>(List<T> data, string sheetName, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);
            var properties = typeof(T).GetProperties();

            //Customize or exclude header
            if (customHeaderDictionary != null && customHeaderDictionary.Count > default(int))
            {
                //Header Row
                int headColIndex = 0;
                int headPointer = 0;
                while (headPointer < properties.Length)
                {
                    if (customHeaderDictionary.TryGetValue(properties[headPointer].Name, out string? value))
                    {
                        worksheet.Cell(1, headColIndex + 1).Value = value;
                        worksheet.Cell(1, headColIndex + 1).Style.Font.Bold = true;
                        worksheet.Cell(1, headColIndex + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        headColIndex++;
                    }
                    headPointer++;
                }

                //Data Rows
                if (data != null && data.Count > default(int))
                {
                    for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
                    {
                        int colIndex = 0;
                        int pointer = 0;
                        var item = data[rowIndex];
                        while (pointer < properties.Length)
                        {
                            if (customHeaderDictionary.ContainsKey(properties[pointer].Name))
                            {
                                XLCellValue cellValue = XLCellValue.FromObject(properties[pointer].GetValue(item));
                                worksheet.Cell(rowIndex + 2, colIndex + 1).Value = cellValue;
                                colIndex++;
                            }
                            pointer++;
                        }
                    }
                }
            }
            else //Consider all headers as it is
            {
                //Header Row
                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = properties[i].Name;
                    worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                    worksheet.Cell(1, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                //Data Rows
                if (data != null && data.Count > default(int))
                {
                    for (int row = 0; row < data.Count; row++)
                    {
                        var item = data[row];
                        for (int col = 0; col < properties.Length; col++)
                        {
                            XLCellValue value = XLCellValue.FromObject(properties[col].GetValue(item));
                            worksheet.Cell(row + 2, col + 1).Value = value;
                        }
                    }
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateCsv<T>(List<T> data, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired)
        {
            using MemoryStream memoryStream = new();
            using (StreamWriter writer = new(memoryStream, Encoding.UTF8, leaveOpen: true))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                //Customize or exclude header
                if (customHeaderDictionary != null && customHeaderDictionary.Count > default(int))
                {
                    var properties = typeof(T).GetProperties();

                    //Header Row
                    int headPointer = 0;
                    while (headPointer < properties.Length)
                    {
                        if (customHeaderDictionary.TryGetValue(properties[headPointer].Name, out string? value))
                        {
                            csv.WriteField(value);
                        }
                        headPointer++;
                    }

                    //Data Rows
                    if (data != null && data.Count > default(int))
                    {
                        int rowIndex = 0;
                        while (rowIndex < data.Count)
                        {
                            csv.NextRecord();
                            int colIndex = 0;
                            var item = data[rowIndex];
                            while (colIndex < properties.Length)
                            {
                                if (customHeaderDictionary.ContainsKey(properties[colIndex].Name))
                                {
                                    csv.WriteField(properties[colIndex].GetValue(item));
                                }
                                colIndex++;
                            }
                            rowIndex++;
                        }
                    }
                }
                else //Consider all headers as it is
                {
                    csv.WriteRecords(data);
                }
            }

            memoryStream.Position = 0;
            return memoryStream.ToArray();
        }

        public byte[] GenerateExcel<T>(List<T> data, string title, string[] headers, string sheetName, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);
            var properties = typeof(T).GetProperties();
            int rowIdx = 1;

            worksheet.Cell(rowIdx++, 1).Value = title;
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(rowIdx, i + 1).Value = headers[i];
            }

            //Customize or exclude header
            if (customHeaderDictionary != null && customHeaderDictionary.Count > default(int))
            {
                //Header Row
                rowIdx++;
                int headColIndex = 0;
                int headPointer = 0;
                while (headPointer < properties.Length)
                {
                    if (customHeaderDictionary.TryGetValue(properties[headPointer].Name, out string? value))
                    {
                        worksheet.Cell(rowIdx, headColIndex + 1).Value = value;
                        worksheet.Cell(rowIdx, headColIndex + 1).Style.Font.Bold = true;
                        worksheet.Cell(rowIdx, headColIndex + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        headColIndex++;
                    }
                    headPointer++;
                }

                //Data Rows
                for (int temp = 0; temp < data.Count; temp++)
                {
                    rowIdx++;
                    int colIndex = 0;
                    int pointer = 0;
                    var item = data[temp];
                    while (pointer < properties.Length)
                    {
                        if (customHeaderDictionary.ContainsKey(properties[pointer].Name))
                        {
                            XLCellValue cellValue = XLCellValue.FromObject(properties[pointer].GetValue(item));
                            worksheet.Cell(rowIdx, colIndex + 1).Value = cellValue;
                            colIndex++;
                        }
                        pointer++;
                    }
                }

            }
            else //Consider all headers as it is
            {
                rowIdx++;
                //Header Row
                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cell(rowIdx, i + 1).Value = properties[i].Name;
                    worksheet.Cell(rowIdx, i + 1).Style.Font.Bold = true;
                    worksheet.Cell(rowIdx, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                //Data Rows
                for (int row = 0; row < data.Count; row++)
                {
                    rowIdx++;
                    var item = data[row];
                    for (int col = 0; col < properties.Length; col++)
                    {
                        XLCellValue value = XLCellValue.FromObject(properties[col].GetValue(item));
                        worksheet.Cell(rowIdx, col + 1).Value = value;
                    }
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateCsv<T>(List<T> data, string title, string[] headers, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired)
        {
            using MemoryStream memoryStream = new();
            using (StreamWriter writer = new(memoryStream, Encoding.UTF8, leaveOpen: true))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteField(title);
                csv.NextRecord();
                foreach (var header in headers)
                {
                    csv.WriteField(header);
                }
                csv.NextRecord();

                //Customize or exclude header
                if (customHeaderDictionary != null && customHeaderDictionary.Count > default(int))
                {
                    var properties = typeof(T).GetProperties();

                    //Header Row
                    int headPointer = 0;
                    while (headPointer < properties.Length)
                    {
                        if (customHeaderDictionary.TryGetValue(properties[headPointer].Name, out string? value))
                        {
                            csv.WriteField(value);
                        }
                        headPointer++;
                    }

                    //Data Rows
                    if (data != null && data.Count > default(int))
                    {
                        int rowIndex = 0;
                        while (rowIndex < data.Count)
                        {
                            csv.NextRecord();
                            int colIndex = 0;
                            var item = data[rowIndex];
                            while (colIndex < properties.Length)
                            {
                                if (customHeaderDictionary.ContainsKey(properties[colIndex].Name))
                                {
                                    csv.WriteField(properties[colIndex].GetValue(item));
                                }
                                colIndex++;
                            }
                            rowIndex++;
                        }
                    }
                }
                else //Consider all headers as it is
                {
                    csv.WriteRecords(data);
                }
            }

            memoryStream.Position = 0;
            return memoryStream.ToArray();
        }

        public byte[] GenerateExcel<T>(List<T> data, string sheetName, Dictionary<string, string>? customHeaderDictionary, int columnNumber)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);
            var properties = typeof(T).GetProperties();
            int rowNumber = 1;

            //Customize or exclude header
            if (customHeaderDictionary != null && customHeaderDictionary.Count > default(int))
            {
                //Header Row
                int headColIndex = 0;
                int headPointer = 0;
                while (headPointer < properties.Length)
                {
                    if (customHeaderDictionary.TryGetValue(properties[headPointer].Name, out string? value))
                    {
                        worksheet.Cell(rowNumber, headColIndex + 1).Value = value;
                        worksheet.Cell(rowNumber, headColIndex + 1).Style.Font.Bold = true;
                        worksheet.Cell(rowNumber, headColIndex + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        headColIndex++;
                    }
                    headPointer++;
                }
                rowNumber++;

                //Data Rows
                if (data != null && data.Count > default(int))
                {
                    string? startAddress = worksheet.Cell(rowNumber, columnNumber).Address.ToString();
                    int rowIndex = 0;
                    while (rowIndex < data.Count)
                    {
                        int colIndex = 1;
                        int pointer = 0;
                        var item = data[rowIndex];
                        while (pointer < properties.Length)
                        {
                            if (customHeaderDictionary.ContainsKey(properties[pointer].Name))
                            {
                                XLCellValue cellValue = XLCellValue.FromObject(properties[pointer].GetValue(item));
                                worksheet.Cell(rowNumber, colIndex).Value = cellValue;
                                colIndex++;
                            }
                            pointer++;
                        }
                        rowIndex++;
                        rowNumber++;
                    }

                    //Total
                    string? endAddress = worksheet.Cell(rowNumber - 1, columnNumber).Address.ToString();
                    worksheet.Cell(rowNumber, 1).Value = "Total";
                    var totalCell = worksheet.Cell(rowNumber, columnNumber);
                    totalCell.FormulaA1 = $"=SUM({startAddress}:{endAddress})";
                    totalCell.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                }
            }
            else //Consider all headers as it is
            {
                //Header Row
                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = properties[i].Name;
                    worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                    worksheet.Cell(1, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                //Data Rows
                if (data != null && data.Count > default(int))
                {
                    for (int row = 0; row < data.Count; row++)
                    {
                        var item = data[row];
                        for (int col = 0; col < properties.Length; col++)
                        {
                            XLCellValue value = XLCellValue.FromObject(properties[col].GetValue(item));
                            worksheet.Cell(row + 2, col + 1).Value = value;
                        }
                    }
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        /// <summary>
        /// Method for Get Excel Header List
        /// </summary>
        /// <param name="resourceKeyName"></param>
        /// <param name="adminHierarchyName"></param>
        /// <param name="parentAdminHierarchyName"></param>
        /// <returns></returns>
        public Dictionary<string, string> GetExcelHeaderList(string resourceKeyName, string adminHierarchyName, string parentAdminHierarchyName)
        {
            string json = _localizer[resourceKeyName];
            json = json.Replace("Division", "ParentAdminHierarchy");
            json = json.Replace("Subdivision", "AdminHierarchy");
            json = json.Replace("DivName", adminHierarchyName);
            json = json.Replace("SubDivName", parentAdminHierarchyName);
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }

        /// <summary>
        /// Creates a FileResponse object for report export
        /// </summary>
        /// <param name="byteArray">The exported file content as byte array</param>
        /// <param name="reportNameKey">The localization key for the report name</param>
        /// <param name="exportType">The export type (Excel or CSV)</param>
        /// <returns>FileResponse object with appropriate content type and extension</returns>
        public FileResponse CreateFileResponse(byte[] byteArray, string reportNameKey, string exportType)
        {
            var isExcel = exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower());

            return new FileResponse
            {
                ByteArray = byteArray,
                FileName = _localizer[reportNameKey],
                ContentType = _localizer[isExcel ? "ContentTypeExcel" : "ContentTypeCsv"],
                Extension = _localizer[isExcel ? "ExtensionExcel" : "ExtensionCsv"]
            };
        }

        public List<DateRange> SplitIntoMonthlyRanges(DateTime fromDate, DateTime toDate)
        {
            var ranges = new List<DateRange>();
            var displayStart = fromDate;
            var currentStart = fromDate;

            if (currentStart.Day != 1)
            {
                currentStart = new DateTime(currentStart.Year, currentStart.Month, 1);
                currentStart = DateTime.SpecifyKind(currentStart, DateTimeKind.Utc);
            }

            while (currentStart <= toDate)
            {
                var monthEnd = new DateTime(currentStart.Year, currentStart.Month, DateTime.DaysInMonth(currentStart.Year, currentStart.Month));
                monthEnd = DateTime.SpecifyKind(monthEnd, DateTimeKind.Utc).AddDays(1).AddTicks(-1);

                if (monthEnd > toDate)
                    monthEnd = toDate;

                ranges.Add(new DateRange { StartDisplay = displayStart, Start = currentStart, End = monthEnd });

                currentStart = monthEnd.AddTicks(1);
                displayStart = currentStart;
            }

            return ranges;
        }

    }
}
