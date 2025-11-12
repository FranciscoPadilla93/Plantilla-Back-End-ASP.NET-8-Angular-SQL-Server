using System.Data.SqlClient;

namespace Data.Extensions
{
    public static class DataReaderExtensions
    {
        /// <summary>
        /// Obtiene un valor string del DataReader, retornando string.Empty si es DBNull
        /// </summary>
        public static string GetStringOrEmpty(this SqlDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }

        /// <summary>
        /// Obtiene un valor string del DataReader, retornando null si es DBNull
        /// </summary>
        public static string? GetStringOrNull(this SqlDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }

        /// <summary>
        /// Obtiene un valor del DataReader, retornando el valor por defecto del tipo si es DBNull
        /// </summary>
        public static T GetValueOrDefault<T>(this SqlDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? default(T)! : (T)reader.GetValue(ordinal);
        }

        /// <summary>
        /// Obtiene un valor del DataReader, retornando un valor personalizado si es DBNull
        /// </summary>
        public static T GetValueOrDefault<T>(this SqlDataReader reader, string columnName, T defaultValue)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? defaultValue : (T)reader.GetValue(ordinal);
        }

        /// <summary>
        /// Obtiene un valor int del DataReader, retornando 0 si es DBNull
        /// </summary>
        public static int GetInt32OrDefault(this SqlDataReader reader, string columnName, int defaultValue = 0)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? defaultValue : reader.GetInt32(ordinal);
        }

        /// <summary>
        /// Obtiene un valor bool del DataReader, retornando false si es DBNull
        /// </summary>
        public static bool GetBooleanOrDefault(this SqlDataReader reader, string columnName, bool defaultValue = false)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? defaultValue : reader.GetBoolean(ordinal);
        }

        /// <summary>
        /// Obtiene un valor DateTime del DataReader, retornando DateTime.MinValue si es DBNull
        /// </summary>
        public static DateTime GetDateTimeOrDefault(this SqlDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? DateTime.MinValue : reader.GetDateTime(ordinal);
        }

        /// <summary>
        /// Obtiene un valor DateTime nullable del DataReader, retornando null si es DBNull
        /// </summary>
        public static DateTime? GetDateTimeOrNull(this SqlDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
        }

        /// <summary>
        /// Obtiene un valor decimal del DataReader, retornando 0 si es DBNull
        /// </summary>
        public static decimal GetDecimalOrDefault(this SqlDataReader reader, string columnName, decimal defaultValue = 0)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? defaultValue : reader.GetDecimal(ordinal);
        }

        /// <summary>
        /// Obtiene un valor Guid del DataReader, retornando Guid.Empty si es DBNull
        /// </summary>
        public static Guid GetGuidOrDefault(this SqlDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? Guid.Empty : reader.GetGuid(ordinal);
        }
    }
}