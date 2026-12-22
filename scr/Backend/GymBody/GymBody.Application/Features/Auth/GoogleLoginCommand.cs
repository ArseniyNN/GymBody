using GymBody.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Auth
{
    public class GoogleLoginCommand : IRequest<AuthResponseDto>
    {
        public string GoogleToken { get; set; } = "";
    }
}
