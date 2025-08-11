using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace GymDiary.Data
{
    public class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options)
    {
        public DbSet<Exercise> exercises => Set<Exercise>();
        public DbSet<MuscleGroup> muscleGroups => Set<MuscleGroup>();
        public DbSet<WorkoutDay> workoutDays => Set<WorkoutDay>();
        public DbSet<WorkoutSet> workoutSets => Set<WorkoutSet>();
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Exercise>()
                .HasMany(ws => ws.WorkoutSets)
                .WithOne()
                .HasForeignKey(ws => ws.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
