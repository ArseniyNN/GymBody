using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using GymBody.Domain;
using GymBody.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.PhotoPosts
{
    public class GetPhotoPostsByNameQueryHandler: IRequestHandler<GetPhotoPostsByNameQuery , List<PhotoPostDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        public GetPhotoPostsByNameQueryHandler(IApplicationDbContext context , ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
            _context = context;
        }
        public async Task<List<PhotoPostDto>> Handle(GetPhotoPostsByNameQuery request ,CancellationToken cancellationToken)
        {
            var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserName == request.UserName, cancellationToken);
            if(user == null) { return new List<PhotoPostDto>(); }
            var thisId = _currentUserService.UserId;
            bool isFriend = false;
            var follow = await _context.Follows.FirstOrDefaultAsync(f => f.FollowerId == thisId && f.FollowingId == user.UserId,
                cancellationToken);
            var following = await _context.Follows.FirstOrDefaultAsync(f => f.FollowerId == user.UserId && f.FollowingId == thisId,
                cancellationToken);
            if(following != null && follow != null)
            {
                isFriend = true;
            }
            List<PhotoPost> photoPost = new();
            if(user.UserId == thisId)
            {
                photoPost = await _context.PhotoPosts.Where(p => p.UserId == user.UserId).ToListAsync(cancellationToken);
            }
            else if (!isFriend)
            {
                photoPost = await _context.PhotoPosts.Where(p => p.UserId == user.UserId && p.Visibility == PostVisibility.Public).ToListAsync(cancellationToken);
            }
            else
            {
                photoPost = await _context.PhotoPosts.Where(p => p.UserId == user.UserId && p.Visibility == PostVisibility.Public
               || p.Visibility == PostVisibility.Friends).ToListAsync(cancellationToken);
            }
            var photos = photoPost.Select(p => new PhotoPostDto
            {
                Url = p.Url,
                Caption = p.Caption,
                Visibility = p.Visibility,
                CreatedAt = p.CreatedAt
            }) .ToList();
            return photos;
        }
    }
}
