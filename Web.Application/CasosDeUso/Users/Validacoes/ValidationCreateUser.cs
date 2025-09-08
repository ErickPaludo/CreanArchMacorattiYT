using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Requests;
using Web.Domain;

namespace Web.Application.CasosDeUso.Users.Validacoes
{
    public class ValidationCreateUser : AbstractValidator<UserCreateRequest>
    {
        public ValidationCreateUser()
        {
            RuleFor(x => x.PrimeiroNome).NotEmpty().MinimumLength(3).MaximumLength(50);
            RuleFor(x => x.SegundoNome).NotEmpty().MinimumLength(3).MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
            RuleFor(x => x.Status).IsInEnum();
        }
    }
}
