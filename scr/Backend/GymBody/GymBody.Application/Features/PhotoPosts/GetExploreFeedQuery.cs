using GymBody.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.PhotoPosts
{
    public class GetExploreFeedQuery : IRequest<List<ExplorePostDto>>
    {
    }
}
