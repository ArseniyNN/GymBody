using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Auth
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand , RefreshTokenDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IJwtTokenService _jwtTokenService;
        public RefreshTokenCommandHandler(IApplicationDbContext context, IJwtTokenService jwtTokenService)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
        }
        public async Task<RefreshTokenDto> Handle(RefreshTokenCommand command , CancellationToken cancellationToken)
        {
            var token = await _context.RefreshTokens.Include(u=>u.User).FirstOrDefaultAsync(t => t.Token == command.RefreshToken, cancellationToken);
            if (token == null) { throw new UnauthorizedAccessException(); };
            if (token.ExpiresAt < DateTime.UtcNow) { throw new UnauthorizedAccessException(); }
            if (token.IsRevoked == true) {  throw new UnauthorizedAccessException(); }
            var accessToken = await _jwtTokenService.GenerateAccessTokenAsync(token.User);
            return new RefreshTokenDto
            {
                AccessToken = accessToken
            };
        }
    }
}
