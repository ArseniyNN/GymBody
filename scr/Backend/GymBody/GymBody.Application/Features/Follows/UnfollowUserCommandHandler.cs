using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Follows
{
    public class UnfollowUserCommandHandler: IRequestHandler<UnfollowUserCommand , bool>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        public UnfollowUserCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<bool> Handle (UnfollowUserCommand command , CancellationToken cancellationToken)
        {
            var followerId = _currentUserService.UserId;
            var followingUser = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserName == command.UserName, cancellationToken);
            if(followingUser == null) { throw new KeyNotFoundException(); }
            var follow = await _context.Follows.FirstOrDefaultAsync(f => f.FollowerId == followerId &&
            f.FollowingId == followingUser.UserId, cancellationToken);
            if(follow == null) { throw new KeyNotFoundException(); }
            _context.Follows.Remove(follow);
            followingUser.FollowersCount--;
            var followerUser = await _context.UserProfiles.FirstOrDefaultAsync(u=>u.Id == followerId, cancellationToken);
            if(followerUser == null) { throw new UnauthorizedAccessException();}
            followerUser.FollowingCount--;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
