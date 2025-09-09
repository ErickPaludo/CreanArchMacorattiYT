using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Web.Application.CasosDeUso.Users.Requests;

namespace Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("cria-usuario")]
        public async Task<IActionResult> Createuser(UserCreateRequest user)
        {
            await _mediator.Send(user);
            return Ok("User Created");
        }
        [HttpGet("retorna-todos-usuarios")]
        public async Task<IActionResult> GetAllUser()
        {
           var users = await _mediator.Send(new UserGetRequest());
            return Ok(users);
        }
    }
}
