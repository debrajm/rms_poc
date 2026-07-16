using System.Linq.Expressions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Utilities.GenericDataProcess
{
    public interface IGeneticDataProcessService
    {
        List<T> FilterListData<T>(List<T> dataList, string searchFieldName, string searchValue, string dataType);

        Expression<Func<T, bool>> GetFilterExpression<T>(string searchFieldName, string? searchValue, string? dataType);

        List<T> UsePagingSortingInData<T>(List<T> dataList, int pageNo, int pageSize, string? orderFieldName, bool orderByFlag);

        List<T> PagingData<T>(List<T> source, int pageNo, int pageSize);

        List<T> SortData<T>(List<T> source, string orderFieldName, bool orderByFlag);

        IQueryable<T> FilterListData<T>(IQueryable<T> dataList, string searchFieldName, string searchValue, string dataType);

        IQueryable<T> UsePagingSortingInData<T>(IQueryable<T> dataList, int pageNo, int pageSize, string orderFieldName, bool orderByFlag);

        IQueryable<T> PagingData<T>(IQueryable<T> source, int pageNo, int pageSize);

        IQueryable<T> SortData<T>(IQueryable<T> source, string orderFieldName, bool orderByFlag);

        byte[] GenerateExcel<T>(List<T> data, string sheetName, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired);

        byte[] GenerateCsv<T>(List<T> data, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired);

        byte[] GenerateExcel<T>(List<T> data, string title, string[] headers, string sheetName, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired);

        byte[] GenerateCsv<T>(List<T> data, string title, string[] headers, Dictionary<string, string>? customHeaderDictionary, bool? isTotalRowRequired);
        byte[] GenerateExcel<T>(List<T> data, string sheetName, Dictionary<string, string>? customHeaderDictionary, int columnNumber);

        Dictionary<string, string> GetExcelHeaderList(string resourceKeyName, string adminHierarchyName, string parentAdminHierarchyName);
        FileResponse CreateFileResponse(byte[] byteArray, string reportNameKey, string exportType);
        List<DateRange> SplitIntoMonthlyRanges(DateTime fromDate, DateTime toDate);
    }
}
