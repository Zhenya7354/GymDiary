namespace GymDiary
{
    public class WorkoutDay
    {
        public int Id { get;private set; }
        public DateTime Date { get; set; }
        public List<Exercise> Exercises { get; set; } = new();


    }
}
