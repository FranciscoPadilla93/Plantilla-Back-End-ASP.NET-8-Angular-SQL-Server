using Entities.Models;
using System.Data.SqlClient;
using System.Data;
using Data.Extensions;

namespace Data.Repository
{
    public class UserRepository
    {
        private readonly Connection _connection;

        public UserRepository(Connection connection)
        {
            _connection = connection;
        }

        public async Task<User?> GetUserById(int idUser)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_UserDataById", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@idUser", idUser);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    IdUser = reader.GetInt32OrDefault("IdUser"),
                    IdRol = reader.GetInt32OrDefault("IdRol"),
                    Name = reader.GetStringOrEmpty("Description"),
                    loginUser = reader.GetStringOrEmpty("loginUser"),
                    PasswordHash = reader.GetStringOrEmpty("PasswordHash"),
                    Status = reader.GetBooleanOrDefault("Status"),
                    dateCreate = reader.GetDateTimeOrDefault("dateCreate"),
                    userCreate = reader.GetStringOrEmpty("userCreate"),
                    dateAlter = reader.GetDateTimeOrDefault("dateAlter"),
                    userAlter = reader.GetStringOrEmpty("userAlter")
                };
            }

            return null;
        }

        public async Task<List<User>> GetAllUsers()
        {
            var list = new List<User>();
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_UserAllData", con);
            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new User
                {
                    IdUser = reader.GetInt32OrDefault("IdUser"),
                    IdRol = reader.GetInt32OrDefault("IdRol"),
                    Name = reader.GetStringOrEmpty("Name"),
                    loginUser = reader.GetStringOrEmpty("loginUser"),
                    PasswordHash = reader.GetStringOrEmpty("PasswordHash"),
                    Status = reader.GetBooleanOrDefault("Status"),
                    dateCreate = reader.GetDateTimeOrDefault("dateCreate"),
                    userCreate = reader.GetStringOrEmpty("userCreate"),
                    dateAlter = reader.GetDateTimeOrDefault("dateAlter"),
                    userAlter = reader.GetStringOrEmpty("userAlter")
                });
            }
            return list;
        }

        public async Task<(bool Success, string Message, int? Id)> CreateUser(User user)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("Stp_Set_UserCreate", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@IdRol", user.IdRol);
            cmd.Parameters.AddWithValue("@Name", user.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@loginUser", user.loginUser ?? string.Empty);
            cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash ?? string.Empty);
            cmd.Parameters.AddWithValue("@userCreate", user.userCreate);

            var idParam = new SqlParameter("@idUser", SqlDbType.Int) { Direction = ParameterDirection.Output };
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

        public async Task<(bool Success, string Message)> UpdateUser(User user)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("Stp_Set_UserUpdate", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@idUser", user.IdUser);
            cmd.Parameters.AddWithValue("@idRol", user.IdRol);
            cmd.Parameters.AddWithValue("@Name", user.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@loginUser", user.loginUser ?? string.Empty);
            cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash ?? string.Empty);
            cmd.Parameters.AddWithValue("@Status", user.Status);
            cmd.Parameters.AddWithValue("@userAction", user.userAlter);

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
            using var cmd = new SqlCommand("Stp_Set_UserDelete", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdUser", id);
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
