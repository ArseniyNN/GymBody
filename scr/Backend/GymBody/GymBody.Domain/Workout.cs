using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Domain
{
    public class Workout
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string Title { get; set; } = "";
        public string? Note { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public int? DurationMinutes {  get; set; }
        public ICollection<WorkoutExercise>? Exercises { get; set; } = new List<WorkoutExercise>();
        public User User { get; set; } = null!;
    }
}
