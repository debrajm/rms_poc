namespace EsaySoft.Rms.API.DataAccessLayer.Helper
{
    public interface ISqlQueryExecutor
    {
        /// <summary>
        /// Executes a SQL SELECT and maps each row to <typeparamref name="T"/> by matching column names to property names (case-insensitive).
        /// </summary>
        Task<List<T>> ExecuteAsync<T>(string sql, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default) where T : new();

        /// <summary>
        /// Backwards-compatible: executes SQL and returns a list of dynamic rows (ExpandoObject).
        /// </summary>
        Task<List<dynamic>> ExecuteAsync(string sql, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Method to execute Insert/Update/Delete SQL commands
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<int> ExecuteNonQueryAsync(string sql, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default);
    }
}
