using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain;
using Web.Domain.Interfaces;

namespace Web.Persistence
{
    public class AplicationUser : IdentityUser,IUser
    {
        public string? PrimeiroNome { get; set; }
        public string? SegundoNome { get; set; }
        public string? Email { get; set; }
        public string? NumeroTelefone { get; set; }
        public Situacao Status { get; set; }
    }
}
