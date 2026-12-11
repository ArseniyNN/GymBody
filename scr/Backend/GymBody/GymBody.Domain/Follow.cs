using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Domain
{
    public class Follow
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid FollowerId { get; set; }
        public Guid FollowingId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public User Follower { get; set; } = null!;
        public User Following { get; set; } = null!;
    }
}
