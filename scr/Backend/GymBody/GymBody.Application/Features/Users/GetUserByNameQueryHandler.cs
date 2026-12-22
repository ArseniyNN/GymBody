using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Users
{
    public class GetUserByNameQueryHandler : IRequestHandler<GetUserByNameQuery , UserProfileDto>
    {
        private readonly IApplicationDbContext _context;
        public GetUserByNameQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<UserProfileDto> Handle(GetUserByNameQuery request , CancellationToken cancellationToken)
        {
            var profil = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserName == request.UserName, cancellationToken);
            return new UserProfileDto
            {
                UserName = profil?.UserName ?? "",
                Bio = profil?.Bio ?? "",
                AvatarUrl = profil?.AvatarUrl ?? "",
                FollowersCount = profil?.FollowersCount ?? 0,
                FollowingCount = profil?.FollowingCount ?? 0,
                PostCount = profil?.PostsCount ?? 0
            };
        }
    }
}
