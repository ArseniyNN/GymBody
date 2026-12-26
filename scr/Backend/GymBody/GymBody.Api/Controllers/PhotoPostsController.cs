using GymBody.Application.Features.PhotoPosts;
using GymBody.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymBody.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhotoPostsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PhotoPostsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePhotoPost([FromForm ] IFormFile file, string caption , PostVisibility postVisibility)
        {
             CreatePhotoPostCommand command = new CreatePhotoPostCommand() 
             {
                 FileStream = file.OpenReadStream() ,
                 FileName = file.FileName ,
                 Caption = caption ,
                 Visibility = postVisibility 
             };
            var result = await _mediator.Send(command);
            if (result == null) { return NotFound(); }
            return Ok(result); 
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhotoPost(Guid id)
        {
            var command = new DeletePhotoPostCommand() { Id = id };
            var result = await _mediator.Send(command);
            return NoContent();
            
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePhotoPost([FromBody] UpdatePhotoPostCommand command ,Guid id)
        {
            command.Id = id;
            var result = _mediator.Send(command);
            return Ok(result);
        }
        [HttpGet("explore")]
        public async Task<IActionResult> GetExploreFeed()
        {
            var explore = new GetExploreFeedQuery();
            var result = await _mediator.Send(explore);
            return Ok(result);
        }
    }
}
