using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Google.Apis.Auth;
using GymBody.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Auth
{
    public class GoogleloginCommandHandler : IRequestHandler<GoogleLoginCommand , AuthResponseDto>
    {
        private readonly IApplicationDbContext _context ;
        private readonly IJwtTokenService _jwtTokenService;
        public GoogleloginCommandHandler(IApplicationDbContext context, IJwtTokenService jwtTokenService)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
        }
        public async Task<AuthResponseDto> Handle (GoogleLoginCommand command , CancellationToken cancellationToken)
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(command.GoogleToken);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.GoogleSubject == payload.Subject);
            if(user == null)
            {
                var profile = new UserProfile()
                {
                   UserName = payload.Name,
                   AvatarUrl = payload.Picture
                };
                user = new User()
                {
                    GoogleSubject = payload.Subject,
                    Email = payload.Email,
                    UserProfile = profile
                };
                await _context.Users.AddAsync(user);
                await _context.UserProfiles.AddAsync(profile);
                await _context.SaveChangesAsync(cancellationToken);
            }
            var accessToken = await _jwtTokenService.GenerateAccessTokenAsync(user);
            var refreshToken = await _jwtTokenService.GenerateRefreshTokenAsync(user);
            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync(cancellationToken);
            return new AuthResponseDto
            {
                UserName = user.UserProfile?.UserName ?? "",
                AvatarUrl = user.UserProfile?.AvatarUrl ?? "",
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
    }
}
