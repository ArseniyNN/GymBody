using GymBody.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Domain
{
    public class PhotoPost
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Url { get; set; } = "";
        public string Caption { get; set; } = "";
        public PostVisibility Visibility { get; set; } = PostVisibility.Private;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
