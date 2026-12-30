using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Follows
{
    public class UnfollowUserCommand : IRequest<bool>
    {
        public string UserName { get; set; } = "";
    }
}
