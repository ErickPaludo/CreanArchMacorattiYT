using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Requests;
using Web.Application.CasosDeUso.Users.Responses;
using Web.Domain.Interfaces;

namespace Web.Application.CasosDeUso.Users.Handler
{
    public class UserGetAllHandler : IRequestHandler<UserGetRequest, List<UserGetResponse>>
    {
        private readonly IUnityOfWork _unityOfWork;
        private readonly IMapper _mapper;
        public UserGetAllHandler(IUnityOfWork unityOfWork, IMapper mapper)
        {
            _unityOfWork = unityOfWork;
            _mapper = mapper;
        }
        public async Task<List<UserGetResponse>> Handle(UserGetRequest request, CancellationToken cancellationToken)
        {
            var users = await _unityOfWork.repositoryUser.GetAll();
            return _mapper.Map<List<UserGetResponse>>(users);
        }
    }
}
