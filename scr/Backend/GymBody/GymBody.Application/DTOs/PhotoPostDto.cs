using GymBody.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.DTOs
{
    public class PhotoPostDto
    {
        public string Url { get; set; } = "";
        public string Caption { get; set; } = "";
        public PostVisibility Visibility { get; set; } = PostVisibility.Private;
        public DateTime CteatedAt { get; set; } = DateTime.UtcNow;
    }
}
