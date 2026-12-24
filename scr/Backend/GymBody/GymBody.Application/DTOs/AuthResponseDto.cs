using GymBody.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.DTOs
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
        public string UserName { get; set; } = "";
    }
}
