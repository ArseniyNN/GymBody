using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.DTOs
{
    public class WorkoutSetDto
    {
        public int SetNumber { get; set; }
        public int Reps { get; set; }
        public decimal WeightKg { get; set; } 
    }
}
