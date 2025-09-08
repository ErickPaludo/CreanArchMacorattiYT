using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Contas;
using Web.Application.CasosDeUso.Contas.Requests;
using Web.Application.CasosDeUso.Contas.Responses;
using Web.Domain;
using Web.Domain.Entidades;
using Web.Domain.Interfaces;


namespace Web.Application.CasosDeUso.Contas.Handler
{
    public class ContaCreateHandle : IRequestHandler<ContaCreateRequest, ContaCreateResponse>
    {
        private readonly IUnityOfWork unityOfWork;
        private readonly IMapper _mapper;

        public ContaCreateHandle(IUnityOfWork unityOfWork, IMapper mapper)
        {
            this.unityOfWork = unityOfWork;
            _mapper = mapper;
        }

        public async Task<ContaCreateResponse> Handle(ContaCreateRequest request, CancellationToken cancellationToken)
        {
            var conta = _mapper.Map<Conta>(request);
            conta.Status = Situacao.Inativo;
            unityOfWork.repositoryConta.Create(conta);
            await unityOfWork.Commit();
            return _mapper.Map<ContaCreateResponse>(conta);
        }
    }
}
