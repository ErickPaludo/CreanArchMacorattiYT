using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Contas.Requests;

namespace Web.Application.CasosDeUso.Contas.Validacoes
{
    public class ValidationCreateConta : AbstractValidator<ContaCreateRequest>
    {
        public ValidationCreateConta() {
            RuleFor(x => x.Titulo).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DiaFechamentoFatura).InclusiveBetween(1, 31);
            RuleFor(x => x.DiaVencimento).InclusiveBetween(1, 31);
        }
    }
}
