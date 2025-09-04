using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanMacoratti.Application.UseCases.CreateUser
{
    public sealed record CreateUserResponse(Guid Id, string? Name, string? Email) { }
}
