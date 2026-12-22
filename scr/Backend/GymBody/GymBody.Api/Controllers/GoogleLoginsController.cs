using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymBody.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoogleLoginsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public GoogleLoginsController(IMediator mediator)
        {
            _mediator = mediator;
        }

    }
}
