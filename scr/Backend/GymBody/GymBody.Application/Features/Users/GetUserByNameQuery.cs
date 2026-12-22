using GymBody.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Users
{
    public class GetUserByNameQuery : IRequest<UserProfileDto>
    {
        public string UserName { get; set; } = "";
    }
}
