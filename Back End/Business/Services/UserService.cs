using Data.Repository;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class UserService
    {
        private readonly UserRepository _repository;

        public UserService(UserRepository userRepository)
        {
            _repository = userRepository;
        }

        public async Task<List<User>> GetAll() => await _repository.GetAllUsers();
        public async Task<User?> GetById(int id) => await _repository.GetUserById(id);
        public async Task<(bool Success, string Message, int? Id)> Create(User user)
            => await _repository.CreateUser(user);

        public async Task<(bool Success, string Message)> Update(User user)
           => await _repository.UpdateUser(user);

        public async Task<(bool Success, string Message)> Delete(int id, string userAction)
            => await _repository.DeleteRol(id, userAction);
    }
}
