using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Requests;

namespace Web.Application.CasosDeUso.Users.Validacoes
{
    public class ValidationGetUser : AbstractValidator<UserGetRequest>
    {
        public ValidationGetUser()
        {
        }
    }
}
