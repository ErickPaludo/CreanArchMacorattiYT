using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain;

namespace Web.Application.CasosDeUso.Contas.Responses
{
    public sealed record ContaCreateResponse(Guid Id,string Titulo, int DiaFechamentoFatura, int DiaVencimento,Situacao Status){}
}
