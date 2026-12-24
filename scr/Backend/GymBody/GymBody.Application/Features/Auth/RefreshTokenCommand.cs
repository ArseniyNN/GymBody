using GymBody.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Auth
{
    public class RefreshTokenCommand : IRequest<RefreshTokenDto>
    {
        public string RefreshToken { get; set; } = "";
    }
}
