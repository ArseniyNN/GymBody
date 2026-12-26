using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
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
        public GetPhotoPostsByNameQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<PhotoPostDto>> Handle(GetPhotoPostsByNameQuery request ,CancellationToken cancellationToken)
        {
            var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserName == request.UserName, cancellationToken);
            if(user == null) { return new List<PhotoPostDto>(); }
            var photos =  await _context.PhotoPosts.Where(p=> p.UserId == user.UserId && p.Visibility == PostVisibility.Public)
                .Select(p => new PhotoPostDto
                {
                    Url = p.Url,
                    Caption = p.Caption,
                    Visibility = p.Visibility,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync(cancellationToken);
            return photos;
        }
    }
}
