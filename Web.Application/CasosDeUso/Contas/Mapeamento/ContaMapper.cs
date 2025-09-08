using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades;
using Web.Application.CasosDeUso.Contas.Responses;
using Web.Application.CasosDeUso.Contas.Requests;

namespace Web.Application.CasosDeUso.Contas.Mapeamento
{
    public class ContaMapper : Profile
    {
        public ContaMapper()
        {
            CreateMap<Conta, ContaCreateResponse>().ReverseMap();
            CreateMap<ContaCreateRequest, Conta>().ReverseMap();
            CreateMap<Conta, ContaGetAllRequest>().ReverseMap();
            CreateMap<Conta, ContaGetAllResponse>().ReverseMap();
        }
    }
}
