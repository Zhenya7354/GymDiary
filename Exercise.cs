namespace GymDiary
{
    public class Exercise
    {

        public int Id { get; private set; }
        public string Name { get; set; } = string.Empty;
        public int MuscleGroupId { get; set; }
        public required MuscleGroup MuscleGroup { get; set; }
        public List<WorkoutSet> WorkoutSets { get; set; } = new();
    }
}
