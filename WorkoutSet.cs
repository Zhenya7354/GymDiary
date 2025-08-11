namespace GymDiary
{
    public class WorkoutSet
    {
        public int Id { get; private set; }
        public int ExerciseId { get; set; }
        public double Weight { get; set; }
        public int Reps { get; set; }

    }
}
