using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using GymBody.Domain;

namespace GymBody.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<User> Users { get; }
        DbSet<UserProfile> UserProfiles { get; }
        DbSet<Follow> Follows { get; }
        DbSet<PhotoPost> PhotoPosts { get; }
        DbSet<RefreshToken> RefreshTokens { get; }
        DbSet<BodyMeasurement> BodyMeasurements { get; }
        DbSet<BodyWeightEntry> BodyWeightEntries {  get; }
        DbSet<Workout> Workouts { get; }
        DbSet<WorkoutExercise> WorkoutExercises { get; }
        DbSet<WorkoutSet> WorkoutSets { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
