using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Auth
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand , Unit>
    {
        private readonly IApplicationDbContext _context;
        public LogoutCommandHandler(IApplicationDbContext context) 
        {
            _context = context;
        }
        public  async Task<Unit> Handle(LogoutCommand command , CancellationToken cancellationToken)
        {
            var token = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == command.RefreshToken , cancellationToken);
            if(token == null) { throw new KeyNotFoundException(); }
            token.IsRevoked = true;
            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
