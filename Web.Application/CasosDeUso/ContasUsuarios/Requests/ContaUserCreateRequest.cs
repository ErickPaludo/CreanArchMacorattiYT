using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades;
using Web.Domain;
using System.Security.Cryptography;
using MediatR;
using Web.Application.CasosDeUso.ContasUsuarios.Responses;

namespace Web.Application.CasosDeUso.ContasUsuarios.Requests
{
    public sealed record ContaUserCreateRequest(Guid IdUsuario, Guid IdConta, AcessosConta Acesso) : IRequest<ContaUserCreateResponse>{}
}
    
