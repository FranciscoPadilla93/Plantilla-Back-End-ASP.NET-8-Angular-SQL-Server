using System.Data.SqlClient;
using System.Data;
using Entities.Models;
using Data.Extensions;

namespace Data.Repository
{
    public class AuthRepository
    {
        private readonly Connection _connection;

        public AuthRepository(Connection connection)
        {
            _connection = connection;
        }

        public async Task<User?> GetUser(string loginUser, string password)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_UserData", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@loginUser", loginUser);
            cmd.Parameters.AddWithValue("@Password", password);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    IdUser = reader.GetInt32OrDefault("IdUser"),
                    Name = reader.GetStringOrEmpty("Name"),
                    loginUser = reader.GetStringOrEmpty("loginUser"),
                    PasswordHash = reader.GetStringOrEmpty("passwordHash"),
                    Status = reader.GetBooleanOrDefault("Status"),
                    dateCreate = reader.GetDateTimeOrDefault("dateCreate"),
                    userCreate = reader.GetStringOrEmpty("userCreate"),
                    dateAlter = reader.GetDateTimeOrDefault("dateAlter"),
                    userAlter = reader.GetStringOrEmpty("userAlter")
                };
            }

            return null;
        }
        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            var response = new LoginResponse();

            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Auth_LoginCliente", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (reader.HasRows)
            {
                // Leemos los datos del cliente
                while (await reader.ReadAsync())
                {
                    response.User = new User
                    {
                        IdUser = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Status = reader.GetBoolean(2)
                    };
                }
            }

            if (await reader.NextResultAsync() && await reader.ReadAsync())
            {
                response.Success = reader.GetBoolean(0);
                response.Message = reader.GetString(1);
            }

            return response;
        }
    }
}
