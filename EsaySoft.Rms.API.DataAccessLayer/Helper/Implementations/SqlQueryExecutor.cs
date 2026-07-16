using EsaySoft.Rms.API.DataAccessLayer.Database;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Dynamic;
using System.Reflection;

namespace EsaySoft.Rms.API.DataAccessLayer.Helper.Implementations
{
    public class SqlQueryExecutor : ISqlQueryExecutor
    {
        private readonly EsaysoftRmsContext _dbContext;

        public SqlQueryExecutor(EsaysoftRmsContext dbContext) => _dbContext = dbContext;

        public Task<List<dynamic>> ExecuteAsync(string sql, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
            => ExecuteAsync<ExpandoObject>(sql, parameters, cancellationToken)
                .ContinueWith(t => {
                    // if T is ExpandoObject the returned list elements are ExpandoObject instances typed as object/dynamic
                    var list = new List<dynamic>();
                    if (t.IsCompletedSuccessfully && t.Result != null)
                    {
                        foreach (var item in t.Result)
                        {
                            list.Add(item);
                        }
                    }
                    return list;
                }, cancellationToken, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Current);

        public async Task<List<T>> ExecuteAsync<T>(string sql, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default) where T : new()
        {
            var results = new List<T>();
            if (string.IsNullOrWhiteSpace(sql)) return results;

            var connection = _dbContext.Database.GetDbConnection();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.CommandType = CommandType.Text;

            if (parameters is not null)
            {
                foreach (var kvp in parameters)
                {
                    var paramName = kvp.Key.StartsWith("@") ? kvp.Key : "@" + kvp.Key;
                    var dbParam = command.CreateParameter();
                    dbParam.ParameterName = paramName;
                    dbParam.Value = kvp.Value ?? DBNull.Value;
                    command.Parameters.Add(dbParam);
                }
            }

            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            }

            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            // Prepare mapping of reader columns to target properties (case-insensitive)
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var propMap = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in props)
            {
                propMap[p.Name] = p;
            }

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                // If T is ExpandoObject, fill dynamic row
                if (typeof(T) == typeof(ExpandoObject))
                {
                    IDictionary<string, object?> row = new ExpandoObject();
                    for (var i = 0; i < reader.FieldCount; i++)
                    {
                        var name = reader.GetName(i);
                        var value = reader.IsDBNull(i) ? null : reader.GetValue(i);

                        if (row.ContainsKey(name))
                        {
                            var uniqueName = name;
                            var suffix = 1;
                            while (row.ContainsKey(uniqueName))
                            {
                                uniqueName = $"{name}_{suffix++}";
                            }
                            row[uniqueName] = value;
                        }
                        else
                        {
                            row[name] = value;
                        }
                    }

                    results.Add((T)row!);
                    continue;
                }

                var instance = new T();

                for (var i = 0; i < reader.FieldCount; i++)
                {
                    var colName = reader.GetName(i);
                    if (!propMap.TryGetValue(colName, out var prop)) continue; // no matching property

                    if (!prop.CanWrite) continue;

                    object? rawValue = reader.IsDBNull(i) ? null : reader.GetValue(i);

                    try
                    {
                        var converted = ConvertValue(rawValue, prop.PropertyType);
                        prop.SetValue(instance, converted);
                    }
                    catch
                    {
                        // ignore property assignment errors to keep mapping resilient
                    }
                }

                results.Add(instance);
            }

            return results;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(sql)) return 0;

            var connection = _dbContext.Database.GetDbConnection();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.CommandType = CommandType.Text;

            if (parameters is not null)
            {
                foreach (var kvp in parameters)
                {
                    var paramName = kvp.Key.StartsWith("@") ? kvp.Key : "@" + kvp.Key;
                    var dbParam = command.CreateParameter();
                    dbParam.ParameterName = paramName;
                    dbParam.Value = kvp.Value ?? DBNull.Value;
                    command.Parameters.Add(dbParam);
                }
            }

            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            }

            return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        private static object? ConvertValue(object? value, Type targetType)
        {
            if (value == null || value == DBNull.Value)
            {
                // for value types that are not nullable, return default
                if (Nullable.GetUnderlyingType(targetType) is null && targetType.IsValueType)
                {
                    return Activator.CreateInstance(targetType);
                }
                return null;
            }

            var underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlying.IsEnum)
            {
                return value is string s
                    ? Enum.Parse(underlying, s)
                    : Enum.ToObject(underlying, Convert.ChangeType(value, Enum.GetUnderlyingType(underlying)));
            }

            if (underlying == typeof(Guid))
            {
                if (value is Guid g) return g;
                return Guid.Parse(value.ToString()!);
            }

            if (underlying == typeof(DateTimeOffset))
            {
                if (value is DateTimeOffset dto) return dto;
                if (value is DateTime dt) return new DateTimeOffset(dt);
                return DateTimeOffset.Parse(value.ToString()!);
            }

            if (underlying == typeof(TimeSpan))
            {
                if (value is TimeSpan ts) return ts;
                return TimeSpan.Parse(value.ToString()!);
            }

            // Direct assignment when already compatible
            if (underlying.IsInstanceOfType(value)) return value;

            // Fallback to ChangeType
            try
            {
                return Convert.ChangeType(value, underlying);
            }
            catch
            {
                // If ChangeType fails, try ToString then convert (covers some DB types)
                var str = value.ToString()!;
                if (underlying == typeof(string)) return str;
                return Convert.ChangeType(str, underlying);
            }
        }
    }
}
