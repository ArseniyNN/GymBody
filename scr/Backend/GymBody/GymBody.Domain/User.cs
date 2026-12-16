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
        public ICollection<PhotoPost> PhotoPosts {  get; set; } = new List<PhotoPost>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<BodyMeasurement> BodyMeasurements { get; set; } = new List<BodyMeasurement>();
        public ICollection<BodyWeightEntry> BodyWeightEntries { get; set; } = new List<BodyWeightEntry>();
        public ICollection<Workout> Workouts { get; set; } = new List<Workout>();

    }
}
