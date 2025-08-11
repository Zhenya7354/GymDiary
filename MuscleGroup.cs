namespace GymDiary
{
    public class MuscleGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Exercise> exercises = new List<Exercise>();
    }
}
