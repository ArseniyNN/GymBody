using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.DTOs
{
    public class UserProfileDto
    {
        public string UserName { get; set; } = "";
        public string Bio { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public int PostCount { get; set; }
    }
}
