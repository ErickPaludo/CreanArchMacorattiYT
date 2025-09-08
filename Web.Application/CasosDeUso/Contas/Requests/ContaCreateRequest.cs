using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Contas;
using Web.Application.CasosDeUso.Contas.Responses;

namespace Web.Application.CasosDeUso.Contas.Requests
{
    public sealed record ContaCreateRequest(string Titulo, int DiaFechamentoFatura, int DiaVencimento) : IRequest<ContaCreateResponse>{}
}
