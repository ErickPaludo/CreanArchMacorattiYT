using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Contas.Requests;

namespace Web.Application.CasosDeUso.Contas.Validacoes
{
    public class ValidationGetAllConta : AbstractValidator<ContaGetAllRequest>
    {
        public ValidationGetAllConta() { }
    }
}
