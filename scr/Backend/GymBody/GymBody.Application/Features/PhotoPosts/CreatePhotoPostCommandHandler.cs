using GymBody.Application.DTOs;
using GymBody.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using GymBody.Domain;
using Microsoft.EntityFrameworkCore;

namespace GymBody.Application.Features.PhotoPosts
{
    public class CreatePhotoPostCommandHandler : IRequestHandler<CreatePhotoPostCommand , PhotoPostDto>
    {
        private const string PhotoPosts = "photos"; 
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileStorageService _fileStorageService;
        public CreatePhotoPostCommandHandler(IApplicationDbContext context, 
            ICurrentUserService currentUserService, IFileStorageService fileStorageService)
        {
            _context = context;
            _currentUserService = currentUserService;
            _fileStorageService = fileStorageService;
        }
        
        public async Task<PhotoPostDto> Handle(CreatePhotoPostCommand command , CancellationToken cancellationToken)
        {
            var filePath = await _fileStorageService.SaveFileAsync(command.FileStream, command.FileName,PhotoPosts,cancellationToken);
            var post = new PhotoPost
            {
                Id = Guid.NewGuid(),
                Url = filePath,
                Caption = command.Caption,
                Visibility = command.Visibility,
                UserId = _currentUserService?.UserId ?? throw new UnauthorizedAccessException(),
                CreatedAt = DateTime.UtcNow
            };
            var user = await _context.UserProfiles.FirstOrDefaultAsync(u=>u.UserId == _currentUserService.UserId,cancellationToken);
            if (user != null) { user.PostsCount++; }
            await _context.PhotoPosts.AddAsync(post);
            await _context.SaveChangesAsync(cancellationToken);
            return new PhotoPostDto
            {
                Url = filePath,
                Caption = command.Caption,
                Visibility = command.Visibility,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
