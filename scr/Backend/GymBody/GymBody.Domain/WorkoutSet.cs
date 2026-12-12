using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Domain
{
    public class WorkoutSet
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WorkoutExerciseId { get; set; }
        public int SetNumber { get; set; }
        public int Reps { get; set; }
        public decimal WeightKg { get; set; }
        public WorkoutExercise WorkoutExercise { get; set; } = null!;
    }
}
