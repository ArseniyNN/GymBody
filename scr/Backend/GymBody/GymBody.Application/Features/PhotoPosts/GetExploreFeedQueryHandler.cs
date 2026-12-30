using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using GymBody.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace GymBody.Application.Features.PhotoPosts
{
    public class GetExploreFeedQueryHandler : IRequestHandler<GetExploreFeedQuery , List<ExplorePostDto>>
    {
        private readonly IApplicationDbContext _context;
        public GetExploreFeedQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<ExplorePostDto>> Handle(GetExploreFeedQuery request, CancellationToken cancellationToken)
        {
            var posts = await _context.PhotoPosts.Where(p => p.Visibility == PostVisibility.Public)
                .Select(p => new ExplorePostDto
                {
                    Url = p.Url,
                    Caption = p.Caption,
                    CreateAt =p.CreatedAt,
                    Visibility = p.Visibility,
                    UserName = p.User!.UserProfile!.UserName,
                    AvatarUrl = p.User.UserProfile.AvatarUrl
                }).OrderByDescending(p => p.CreateAt).ToListAsync(cancellationToken);
            return posts;
        } 
    }
}
