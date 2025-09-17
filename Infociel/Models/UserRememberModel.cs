using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infociel.Models
{
    public class UserRememberModel
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime ValidUntil { get; set; }
        public bool RememberMe { get; set; }
    }
}
