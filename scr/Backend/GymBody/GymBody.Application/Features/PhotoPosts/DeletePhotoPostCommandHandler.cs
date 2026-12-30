using GymBody.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.PhotoPosts
{
    public class DeletePhotoPostCommandHandler : IRequestHandler<DeletePhotoPostCommand , bool>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileStorageService _fileStorageService;
        public DeletePhotoPostCommandHandler(IApplicationDbContext applicationDbContext,
            ICurrentUserService currentUserService, IFileStorageService fileStorageService)
        {
            _context = applicationDbContext;
            _currentUserService = currentUserService;
            _fileStorageService = fileStorageService;
        }
        public async Task<bool> Handle(DeletePhotoPostCommand command , CancellationToken cancellationToken)
        {
            var post = await _context.PhotoPosts.FirstOrDefaultAsync(p => p.Id == command.Id);
            if(post == null) 
            { 
                throw new KeyNotFoundException("Данного фото не существует в системе");
            }
            if(post.UserId != _currentUserService.UserId)
            {
                throw new UnauthorizedAccessException("Вы не можете удалять чужие посты");
            }
            await _fileStorageService.DeleteFileAsync(post.Url, cancellationToken);
            _context.PhotoPosts.Remove(post);
            var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == _currentUserService.UserId, cancellationToken);
            if(user != null) { user.PostsCount--; }
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
