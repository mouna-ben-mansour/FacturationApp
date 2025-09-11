using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infociel.Models
{
    public class UserModel
    {
        public string? Id { get; set; } = string.Empty;
        public string? Username { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public string? FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public int Status { get; set; }     
        public DateTime? Connected { get; set; }
        public DateTime? Created { get; set; }
        public string? Country { get; set; }
    }
}
