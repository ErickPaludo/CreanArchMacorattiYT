using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades;

namespace Web.Domain.Interfaces
{
    public interface IUser 
    {
        public string? PrimeiroNome { get; set; }
        public string? SegundoNome { get; set; }
        public string? Email { get; set; }
        public string? NumeroTelefone { get; set; }
        public Situacao Status { get; set; }

    }
}
