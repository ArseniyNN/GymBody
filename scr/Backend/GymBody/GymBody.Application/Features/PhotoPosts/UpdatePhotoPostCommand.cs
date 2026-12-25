using GymBody.Application.DTOs;
using GymBody.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.PhotoPosts
{
    public class UpdatePhotoPostCommand : IRequest<PhotoPostDto>
    {
        public Guid Id { get; set; }
        public string Caption { get; set; } = "";
        public PostVisibility Visibility { get; set; } = PostVisibility.Private;
    }
}
