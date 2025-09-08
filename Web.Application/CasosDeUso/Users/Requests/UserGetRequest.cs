using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Responses;

namespace Web.Application.CasosDeUso.Users.Requests
{
    public sealed record UserGetRequest() : IRequest<List<UserGetResponse>>;
}
