using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.PhotoPosts
{
    public class DeletePhotoPostCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }
}
