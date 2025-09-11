using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Infociel.Models
{
    public class ClientModel
    {
        public string? ClientId { get; set; }
        public string? ClientCode { get; set; }
        public string? Libelle { get; set; }
        public string? Address { get; set; }
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? Siret { get; set; }
        public string? Telephone { get; set; }
        public string? Phone { get; set; }
        public string? Representative { get; set; }
        public string? Modifiedby { get; set; }

    }
}
