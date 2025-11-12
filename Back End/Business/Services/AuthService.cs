using Data.Repository;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class AuthService
    {
        private readonly AuthRepository _authRepository;

        public AuthService(AuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<LoginResponse> LoginAsync(string loginUser, string password)
        {
            var user = await _authRepository.GetUser(loginUser, password);

            if (user == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Credenciales incorrectas o usuario no encontrado."
                };
            }

            return new LoginResponse
            {
                Success = true,
                Message = "Inicio de sesión exitoso.",
                User = user
            };
        }
    }
}
