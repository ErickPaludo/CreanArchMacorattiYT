using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Requests;
using Web.Application.CasosDeUso.Users.Responses;
using Web.Domain.Entidades;
namespace Web.Application.CasosDeUso.Users.Mapeamento
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<UserCreateRequest, User>().ReverseMap();
            CreateMap<User, UserCreateResponse>().ReverseMap();
            CreateMap<User, UserGetResponse>().ReverseMap();
            CreateMap<UserGetRequest, User>().ReverseMap();
        }
    }
}
