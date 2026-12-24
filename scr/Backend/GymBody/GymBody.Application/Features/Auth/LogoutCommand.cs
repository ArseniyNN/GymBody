using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Auth
{
    public class LogoutCommand : IRequest<Unit>
    {
        public string RefreshToken { get; set; } = "";
    }
}
