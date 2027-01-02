using GymBody.Application.Interfaces;
using GymBody.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Features.Workouts
{
    public class CreateWorkoutCommandHandler : IRequestHandler<CreateWorkoutCommand , Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        public CreateWorkoutCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<Unit> Handle(CreateWorkoutCommand command , CancellationToken cancellationToken)
        {
            if(_currentUserService.UserId == null) { throw new UnauthorizedAccessException(); };
            var workout = new Workout() { UserId =_currentUserService.UserId.Value , Title = command.Title, Note = command.Note ,
                DurationMinutes = command.DuretionMinutes};
            await _context.Workouts.AddAsync(workout);
            foreach(var w in command.WorkoutExercises)
            {
                var workoutExercise = new WorkoutExercise() { WorkoutId = workout.Id, Title = w.Title, Note = w.Note, Order = w.Order };
                await _context.WorkoutExercises.AddAsync(workoutExercise);
                foreach(var ws in w.WorkoutSets)
                {
                    var workoutSet = new WorkoutSet() {WorkoutExerciseId = workoutExercise.Id , SetNumber = ws.SetNumber 
                        , Reps = ws.Reps , WeightKg = ws.WeightKg};
                    await _context.WorkoutSets.AddAsync(workoutSet);
                }
            }
            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
