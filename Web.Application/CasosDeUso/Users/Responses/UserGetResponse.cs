using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain;

namespace Web.Application.CasosDeUso.Users.Responses
{
    public record UserGetResponse(Guid Id, string? PrimeiroNome, string? SegundoNome, string? Email, string? NumeroTelefone, AcessosConta Status) { }
}
