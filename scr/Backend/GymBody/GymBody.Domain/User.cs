using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Domain
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Email { get; set; } = "";
        public string GoogleSubject { get; set; } = "";
        public DateTime CreateAt {  get; set; } = DateTime.UtcNow;
        public UserProfile? UserProfile { get; set; }
        public ICollection<Follow> Following { get; set; } = new List<Follow>();
        public ICollection<Follow> Followers { get; set; } = new List<Follow>();

    }
}
