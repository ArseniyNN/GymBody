using System;
using System.Collections.Generic;
using System.Text;
using GymBody.Application.DTOs;
using MediatR;

namespace GymBody.Application.Features.Users
{
    public class UpdateProfileCommand : IRequest<UserProfileDto>
    {
        public string UserName { get; set; } = "";
        public string Bio { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
    }
}
