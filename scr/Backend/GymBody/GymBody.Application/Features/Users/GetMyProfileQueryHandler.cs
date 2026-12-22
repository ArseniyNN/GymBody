using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Users
{
    public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery , UserProfileDto>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IApplicationDbContext _context;
        public GetMyProfileQueryHandler( ICurrentUserService currentUserService, IApplicationDbContext context)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<UserProfileDto> Handle(GetMyProfileQuery query ,CancellationToken cancellationToken)
        {
            var profil = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == _currentUserService.UserId);
            return new UserProfileDto
            {
                UserName = profil?.UserName ?? "",
                Bio = profil?.Bio ?? "",
                FollowersCount = profil?.FollowersCount ?? 0,
                FollowingCount = profil?.FollowingCount ?? 0,
                PostCount = profil?.PostsCount ?? 0
            };
        }
    }
}
