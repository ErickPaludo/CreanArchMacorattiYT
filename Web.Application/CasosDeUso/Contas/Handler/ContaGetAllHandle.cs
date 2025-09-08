using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Contas.Requests;
using Web.Application.CasosDeUso.Contas.Responses;
using Web.Domain.Interfaces;

namespace Web.Application.CasosDeUso.Contas.Handler
{
    public class ContaGetAllHandle : IRequestHandler<ContaGetAllRequest, List<ContaGetAllResponse>>
    {
        private readonly IUnityOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ContaGetAllHandle(IUnityOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<List<ContaGetAllResponse>> Handle(ContaGetAllRequest request, CancellationToken cancellationToken)
        {
            return _mapper.Map<List<ContaGetAllResponse>>(await _unitOfWork.repositoryConta.GetAll());
        }
    }
}
