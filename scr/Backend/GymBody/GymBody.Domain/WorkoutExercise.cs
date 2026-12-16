using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Domain
{
    public class WorkoutExercise
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WorkoutId { get; set; }
        public string Title { get; set; } = "";
        public string? Note { get; set; }
        public int Order { get; set; }
        public ICollection<WorkoutSet > WorkoutSets { get; set; } = new List<WorkoutSet>();
        public Workout Workout { get; set; } = null!;

    }
}
