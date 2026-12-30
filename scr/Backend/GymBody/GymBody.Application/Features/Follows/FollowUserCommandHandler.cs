using GymBody.Application.Interfaces;
using GymBody.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Follows
{
    public class FollowUserCommandHandler : IRequestHandler<FollowUserCommand, bool>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IApplicationDbContext _context;
        public FollowUserCommandHandler(ICurrentUserService currentUserService, IApplicationDbContext context)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<bool> Handle(FollowUserCommand command , CancellationToken cancellationToken)
        {
            var followerId = _currentUserService.UserId;
            if(followerId == null) { throw new UnauthorizedAccessException(); }
            var followingUser = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserName == command.UserName , cancellationToken);
            if(followingUser == null) { throw new KeyNotFoundException(); }
            var existingFollow = await _context.Follows.FirstOrDefaultAsync(u=>u.FollowerId == followerId && 
            u.FollowingId == followingUser.UserId, cancellationToken);
            if(existingFollow != null) { throw new InvalidOperationException("Вы уже подписаны на данного пользователя"); }
            var follow = new Follow()
            {
                FollowerId = followerId.Value,
                FollowingId = followingUser.UserId
            };
            var followerUser = await _context.UserProfiles.FirstOrDefaultAsync(u=>u.UserId == followerId.Value , cancellationToken);
            if(followerUser == null) { throw new UnauthorizedAccessException(); }
            await _context.Follows.AddAsync(follow);
            followerUser.FollowingCount++;
            followingUser.FollowersCount++;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
