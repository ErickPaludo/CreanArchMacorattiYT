using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.ContasUsuarios.Requests;
using Web.Application.CasosDeUso.ContasUsuarios.Responses;
using Web.Domain.Entidades;

namespace Web.Application.CasosDeUso.ContasUsuarios.Mapeamento
{
    public class ContaUserMapper : Profile
    {
        public ContaUserMapper()
        {
            CreateMap<ContaUserCreateRequest,ContaUser>().ReverseMap();
            CreateMap<ContaUser,ContaUserCreateResponse>().ReverseMap();
            CreateMap<ContaUserCreateRequest, ContaUserCreateResponse>().ReverseMap();
        }
    }
}
