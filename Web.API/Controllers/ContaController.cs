using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
using Web.Application.CasosDeUso.Contas.Requests;
using Web.Application.CasosDeUso.ContasUsuarios.Requests;
using Web.Domain.Interfaces;

namespace Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContaController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnityOfWork _unityOfWork;
        public ContaController(IMediator mediator, IUnityOfWork unityOfWork)
        {
            _mediator = mediator;
            _unityOfWork = unityOfWork;
        }
        [HttpPost("criar-conta")]
        public async Task<IActionResult> CreateConta(ContaCreateRequest conta)
        {
           var contaGerada = await _mediator.Send(conta);
            return Ok(contaGerada);
        }
        [HttpPost("associar-usuario")]
        public async Task<IActionResult> AssociarUsuario(ContaUserCreateRequest contaUser)
        {
           var contaGerada = await _mediator.Send(contaUser);
            return Ok(contaGerada);
        } 
        [HttpGet("retorna-contas-associadas")]
        public async Task<IActionResult> RetornaContas()
        {
           var contaGerada = await _unityOfWork.repositoryContasUsuarioView.GetAll();
            return Ok(contaGerada);
        }
        [HttpGet("retorna-todas-contas")]
        public async Task<IActionResult> RetornaTodasContas()
        {
            var contaGerada = await _mediator.Send(new ContaGetAllRequest());
            return Ok(contaGerada);
        }
    }
}
