using Data.Repository;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class RolService
    {
        private readonly RolRepository _rolRepository;

        public RolService(RolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        public async Task<List<Rol>> GetAll() => await _rolRepository.GetAllRoles();
        public async Task<Rol?> GetById(int id) => await _rolRepository.GetRolById(id);
        public async Task<(bool Success, string Message, int? Id)> Create(Rol rol)
            => await _rolRepository.CreateRol(rol);

        public async Task<(bool Success, string Message)> Update(Rol rol)
           => await _rolRepository.UpdateRol(rol);

        public async Task<(bool Success, string Message)> Delete(int id, string userAction)
            => await _rolRepository.DeleteRol(id, userAction);
    }
}
