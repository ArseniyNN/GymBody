using GymBody.Application.DTOs;
using GymBody.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.PhotoPosts
{
    public class CreatePhotoPostCommand : IRequest<PhotoPostDto>
    {
        public Stream FileStream { get; set; } = null!;
        public string FileName { get; set; } = "";
        public string Caption { get; set; } = "";
        public PostVisibility Visibility { get; set; } = PostVisibility.Private;
    }
}
