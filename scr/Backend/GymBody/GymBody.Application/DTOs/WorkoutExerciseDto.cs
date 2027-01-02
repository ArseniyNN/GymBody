using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.DTOs
{
    public class WorkoutExerciseDto
    {
        public string Title { get; set; } = "";
        public string? Note { get; set; }
        public int Order { get; set; }
        public List<WorkoutSetDto> WorkoutSets { get; set; } = new List<WorkoutSetDto>();
    }
}
