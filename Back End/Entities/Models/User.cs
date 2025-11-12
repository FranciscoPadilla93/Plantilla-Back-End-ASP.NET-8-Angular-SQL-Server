using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public int IdRol { get; set; }
        public string Name { get; set; } = string.Empty;
        public string loginUser { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool Status { get; set; }
        public DateTime dateCreate { get; set; }
        public string userCreate { get; set; } = string.Empty;
        public DateTime dateAlter { get; set; }
        public string userAlter { get; set; } = string.Empty;
        public DateTime dateDelete { get; set; }
        public string userDelete { get; set; } = string.Empty;
        public string systemComments { get; set; } = string.Empty;
    }
}
