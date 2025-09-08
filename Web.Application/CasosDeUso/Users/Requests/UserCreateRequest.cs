using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Responses;
using Web.Domain;

namespace Web.Application.CasosDeUso.Users.Requests
{
    public sealed record UserCreateRequest(
        string? PrimeiroNome = null,
        string? SegundoNome = null,
        string? Email = null,
        string? NumeroTelefone = null,
        Situacao Status = Situacao.Ativo
    ) : IRequest<UserCreateResponse>;
}
