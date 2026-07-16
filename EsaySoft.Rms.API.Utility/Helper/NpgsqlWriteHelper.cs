using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.Helper
{
    public static class NpgsqlWriteHelper
    {
        public static void WriteValueOrNull<T>(NpgsqlBinaryImporter writer, T? value, NpgsqlTypes.NpgsqlDbType dbType)
            where T : struct
        {
            if (value.HasValue)
            {
                writer.Write(value.Value, dbType);
            }
            else
            {
                writer.WriteNull();
            }
        }
        public static void WriteValueOrNull<T>(NpgsqlBinaryImporter writer, T value, NpgsqlTypes.NpgsqlDbType dbType)
            where T : class
        {
            if (value != null)
            {
                writer.Write(value, dbType);
            }
            else
            {
                writer.WriteNull();
            }
        }
        public static void WriteDateTimeOrNull(NpgsqlBinaryImporter writer, DateTime? value, NpgsqlTypes.NpgsqlDbType dbType)
        {
            if (value.HasValue)
            {
                writer.Write(DateTime.SpecifyKind(value.Value, DateTimeKind.Unspecified), dbType);
            }
            else
            {
                writer.WriteNull();
            }
        }
        public static void WriteDateTime(NpgsqlBinaryImporter writer, DateTime value, NpgsqlTypes.NpgsqlDbType dbType)
        {
            writer.Write(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), dbType);
        }
    }
}
