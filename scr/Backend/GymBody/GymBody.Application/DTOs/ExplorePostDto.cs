using GymBody.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.DTOs
{
    public class ExplorePostDto
    {
        public string Url { get; set; } = "";
        public string Caption { get; set; } = "";
        public DateTime CreateAt {  get; set; } = DateTime.UtcNow;
        public PostVisibility Visibility { get; set; } = PostVisibility.Private;
        public string UserName { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
    } 
}
