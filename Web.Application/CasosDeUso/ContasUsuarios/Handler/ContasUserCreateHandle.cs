using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.ContasUsuarios.Requests;
using Web.Application.CasosDeUso.ContasUsuarios.Responses;
using Web.Domain;
using Web.Domain.Entidades;
using Web.Domain.Interfaces;

namespace Web.Application.CasosDeUso.ContasUsuarios.Handler
{
    public class ContasUserCreateHandle : IRequestHandler<ContaUserCreateRequest, ContaUserCreateResponse>
    {
        private readonly IUnityOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ContasUserCreateHandle(IUnityOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ContaUserCreateResponse> Handle(ContaUserCreateRequest request, CancellationToken cancellationToken)
        {
            var contaUser = _mapper.Map<ContaUser>(request);

            if (await _unitOfWork.repositoryUser.GetById(x => x.Id.Equals(contaUser.IdUsuario) && x.Status == Situacao.Ativo) == null 
                || await _unitOfWork.repositoryConta.GetById(x => x.Id.Equals(contaUser.IdConta) && x.Status == Situacao.Ativo) is null)
                return null;

            _unitOfWork.repositoryContaUsuario.Create(contaUser);
            await _unitOfWork.Commit();
            return _mapper.Map<ContaUserCreateResponse>(contaUser);
        }
    }
}
