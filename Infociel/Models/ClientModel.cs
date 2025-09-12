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
        public string? ClientId { get; set; } = string.Empty;
        public string? ClientCode { get; set; } = string.Empty;
        public string? Libelle { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public string? ZipCode { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? Siret { get; set; } = string.Empty;
        public string? Telephone { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public string? Representative { get; set; } = string.Empty;
        public string? Modifiedby { get; set; } = string.Empty;

    }
}
