using GymBody.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Workouts
{
    public class CreateWorkoutCommand : IRequest<Unit>
    {
        public string Title { get; set; } = "";
        public string? Note { get; set;  }
        public int DuretionMinutes { get; set; }
        public List<WorkoutExerciseDto> WorkoutExercises { get; set; } = new List<WorkoutExerciseDto>();

    }
}
