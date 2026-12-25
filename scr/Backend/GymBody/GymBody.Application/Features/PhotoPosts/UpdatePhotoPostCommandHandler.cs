using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.PhotoPosts
{
    public class UpdatePhotoPostCommandHandler : IRequestHandler<UpdatePhotoPostCommand , PhotoPostDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        public UpdatePhotoPostCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<PhotoPostDto> Handle(UpdatePhotoPostCommand command , CancellationToken cancellationToken)
        {
            var photo = await _context.PhotoPosts.FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);
            if(photo == null) { throw new KeyNotFoundException(); }
            if(photo.UserId != _currentUserService.UserId) { throw new UnauthorizedAccessException();}
            photo.Caption = command.Caption;
            photo.Visibility = command.Visibility;
            await _context.SaveChangesAsync(cancellationToken);
            return new PhotoPostDto
            {
                Url = photo.Url,
                Caption = photo.Caption,
                Visibility = photo.Visibility,  
                CreatedAt = photo.CreatedAt
            };
        }
    }
}
