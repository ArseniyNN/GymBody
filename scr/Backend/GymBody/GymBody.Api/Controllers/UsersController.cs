using GymBody.Application.Features.Follows;
using GymBody.Application.Features.PhotoPosts;
using GymBody.Application.Features.Users;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GymBody.Api.Controllers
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
        [HttpGet("{username}")]
        public async Task<IActionResult> GetUserByName(string username)
        {
            GetUserByNameQuery query = new GetUserByNameQuery() { UserName = username };
            var result = await _mediator.Send(query);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command)
        {
            var result = await _mediator.Send(command);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            GetMyProfileQuery query = new GetMyProfileQuery();
            var result = await _mediator.Send(query);
            if(result == null) return NotFound();
            return Ok(result);
        }
        [HttpGet("{username}/photos")]
        public async Task<IActionResult> GetPhotoPostsByName(string username)
        {
            var request = new GetPhotoPostsByNameQuery() { UserName = username };
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("{username}/follow")]
        public async Task<IActionResult> FollowUser(string username)
        {
            var command = new FollowUserCommand() { UserName=username };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{username}/unfollow")]
        public async Task<IActionResult> UnfollowUser(string username)
        {
            var command = new UnfollowUserCommand() { UserName=username };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
