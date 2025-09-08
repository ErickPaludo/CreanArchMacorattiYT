using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Requests;
using Web.Application.CasosDeUso.Users.Responses;
using Web.Domain.Entidades;
using Web.Domain.Interfaces;

namespace Web.Application.CasosDeUso.Users.Handler
{
    public class UserCreateHandler : IRequestHandler<UserCreateRequest, UserCreateResponse>
    {
        private readonly IUnityOfWork _unityOfWork;
        private readonly IMapper _mapper;

        public UserCreateHandler(IRepositoryUser userRepository, IUnityOfWork unityOfWork, IMapper mapper)
        {
            _unityOfWork = unityOfWork;
            _mapper = mapper;
        }

        public async Task<UserCreateResponse> Handle(UserCreateRequest request, CancellationToken cancellationToken)
        {
            var user = _mapper.Map<User>(request);
            _unityOfWork.repositoryUser.Create(user);
            await _unityOfWork.Commit();
            return _mapper.Map<UserCreateResponse>(user);
        }
    }
}
