using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades.Padrão;

namespace Web.Domain.Entidades
{
    public sealed class User : Base
    {
        public string? PrimeiroNome { get; set; }
        public string? SegundoNome { get; set; }
        public string? Email { get; set; }   
        public string? NumeroTelefone { get; set; }
    }
}
