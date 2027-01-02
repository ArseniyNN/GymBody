using GymBody.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.DTOs
{
    public class WorkoutDto
    {
        public string Title { get; set; } = "";
        public string? Note { get; set; }
        public int? DurationMinutes { get; set; }
        public  List<WorkoutExerciseDto> WorkoutExercises {  get; set; } = new List<WorkoutExerciseDto>();
    }
}
