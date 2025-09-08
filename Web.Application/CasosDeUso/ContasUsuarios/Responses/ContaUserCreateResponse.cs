using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain;

namespace Web.Application.CasosDeUso.ContasUsuarios.Responses
{
    public sealed record ContaUserCreateResponse(Guid Id,Guid IdUsuario, Guid IdConta, AcessosConta Acesso) {}
}
