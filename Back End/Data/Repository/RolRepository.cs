using Entities.Models;
using System;
using System.Data.SqlClient;
using System.Data;
using Data.Extensions;

namespace Data.Repository
{
    public class RolRepository
    {
        private readonly Connection _connection;

        public RolRepository(Connection connection)
        {
            _connection = connection;
        }

        public async Task<Rol?> GetRolById(int idRol)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_RolDataById", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@idRol", idRol);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Rol
                {
                    IdRol = reader.GetInt32OrDefault("IdRol"),
                    Name = reader.GetStringOrEmpty("Name"),
                    Description = reader.GetStringOrEmpty("Description"),
                    Status = reader.GetBooleanOrDefault("Status"),
                    dateCreate = reader.GetDateTimeOrDefault("dateCreate"),
                    userCreate = reader.GetStringOrEmpty("userCreate"),
                    dateAlter = reader.GetDateTimeOrDefault("dateAlter"),
                    userAlter = reader.GetStringOrEmpty("userAlter")
                };
            }

            return null;
        }

        public async Task<List<Rol>> GetAllRoles()
        {
            var list = new List<Rol>();
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_RolAllData", con);
            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Rol
                {
                    IdRol = reader.GetInt32OrDefault("IdRol"),
                    Name = reader.GetStringOrEmpty("Name"),
                    Description = reader.GetStringOrEmpty("Description"),
                    Status = reader.GetBooleanOrDefault("Status"),
                    dateCreate = reader.GetDateTimeOrDefault("dateCreate"),
                    userCreate = reader.GetStringOrEmpty("userCreate"),
                    dateAlter = reader.GetDateTimeOrDefault("dateAlter"),
                    userAlter = reader.GetStringOrEmpty("userAlter")
                });
            }
            return list;
        }

        public async Task<(bool Success, string Message, int? Id)> CreateRol(Rol rol)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("Stp_Set_RolCreate", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@Name", rol.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@Description", rol.Description ?? string.Empty);
            cmd.Parameters.AddWithValue("@userCreate", rol.userCreate);

            var idParam = new SqlParameter("@idRol", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };

            cmd.Parameters.Add(idParam);
            cmd.Parameters.Add(successParam);
            cmd.Parameters.Add(messageParam);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            bool success = successParam.Value != DBNull.Value && Convert.ToBoolean(successParam.Value);
            string message = messageParam.Value != DBNull.Value ? messageParam.Value.ToString()! : string.Empty;
            int? newId = idParam.Value != DBNull.Value ? (int?)Convert.ToInt32(idParam.Value) : null;

            return (success, message, newId);
        }

        public async Task<(bool Success, string Message)> UpdateRol(Rol rol)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("Stp_Set_RolUpdate", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@idRol", rol.IdRol);
            cmd.Parameters.AddWithValue("@Name", rol.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@Description", rol.Description ?? string.Empty);
            cmd.Parameters.AddWithValue("@Status", rol.Status);
            cmd.Parameters.AddWithValue("@userAlter", rol.userAlter);

            var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(successParam);
            cmd.Parameters.Add(messageParam);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            bool success = successParam.Value != DBNull.Value && Convert.ToBoolean(successParam.Value);
            string message = messageParam.Value != DBNull.Value ? messageParam.Value.ToString()! : string.Empty;

            return (success, message);
        }

        public async Task<(bool Success, string Message)> DeleteRol(int id, string userAction)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("Stp_Set_RolDelete", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdRol", id);
            cmd.Parameters.AddWithValue("@userAction", userAction);

            var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(successParam);
            cmd.Parameters.Add(messageParam);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            bool success = successParam.Value != DBNull.Value && Convert.ToBoolean(successParam.Value);
            string message = messageParam.Value != DBNull.Value ? messageParam.Value.ToString()! : string.Empty;

            return (success, message);
        }
    }
}
