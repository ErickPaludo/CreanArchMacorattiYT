using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.ContasUsuarios.Requests;
using Web.Domain.Entidades;

namespace Web.Application.CasosDeUso.ContasUsuarios.Validacoes
{
    public class ValidationCreateContaUser : AbstractValidator<ContaUserCreateRequest>
    {
        public ValidationCreateContaUser()
        {
            RuleFor(x => x.IdConta).NotEmpty();
            RuleFor(x => x.IdUsuario).NotEmpty();
            RuleFor(x => x.Acesso).IsInEnum();
        }
    }
}
