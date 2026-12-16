using GymBody.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Interfaces
{
    public interface IJwtTokenService
    {
        Task<string> GenerateAccessTokenAsync(User user);
        Task<RefreshToken> GenerateRefreshTokenAsync(User user);
    }
}
