using System;
using System.Collections.Generic;
using System.Text;
using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GymBody.Application.Features.Users
{
    public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, UserProfileDto> 
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        public UpdateProfileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<UserProfileDto> Handle (UpdateProfileCommand request, CancellationToken cancellationToken)
        {
                var profil = await _context.UserProfiles.FirstOrDefaultAsync(a => a.UserId == _currentUserService.UserId  , cancellationToken);
                if(profil != null)
                {
                    profil.UserName = request.UserName;
                    profil.Bio = request.Bio;
                    profil.AvatarUrl = request.AvatarUrl;
                    await _context.SaveChangesAsync(cancellationToken);
                }
                return new UserProfileDto
                {
                    UserName = profil?.UserName ?? "",
                    Bio = profil?.Bio ?? "" ,
                    AvatarUrl = profil?.AvatarUrl ?? "",
                    FollowersCount = profil?.FollowersCount ?? 0,
                    FollowingCount = profil?.FollowingCount ?? 0,
                    PostCount = profil?.PostsCount ?? 0
                };
        }

    }
}
