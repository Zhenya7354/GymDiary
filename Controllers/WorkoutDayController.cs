using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GymDiary.Data;
using Microsoft.EntityFrameworkCore;

namespace GymDiary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkoutDayController(GymDbContext context) : ControllerBase
    {
        private readonly GymDbContext _context = context;
        [HttpGet]
        public async Task<ActionResult<WorkoutDay>> GetWorkoutDay()
        {
            var workoutDay = await _context.workoutDays.Include(wd => wd.Exercises).ThenInclude(e => e.MuscleGroup).Include(wd => wd.Exercises).ThenInclude(e => e.WorkoutSets).ToListAsync();
            return Ok(workoutDay);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkoutDay>> GetWorkoutDayById(int id)
        {
            var workoutDay = await _context.workoutDays.Include(wd => wd.Exercises).ThenInclude(e => e.MuscleGroup).Include(wd => wd.Exercises).ThenInclude(e => e.WorkoutSets).FirstOrDefaultAsync(wd => wd.Id == id);
            if (workoutDay == null)
            {
                return NotFound();
            }
            return Ok(workoutDay);
        }
        [HttpPost]
        public async Task<ActionResult<WorkoutDay>> AddWorkoutDay(WorkoutDay workoutDay)
        {
            if (workoutDay == null)
            {
                return BadRequest();
            }
            MuscleGroup? existingMuscleGroup = new MuscleGroup();
            Exercise? existingExercise = new Exercise { MuscleGroup = existingMuscleGroup };
            for (int i = 0; i < workoutDay.Exercises.Count; i++)
            {
                var exercise = workoutDay.Exercises[i];
                existingExercise = await _context.exercises.Include(e => e.MuscleGroup).FirstOrDefaultAsync(e => e.Name.ToLower() == exercise.Name.ToLower());

                if (existingExercise != null)
                {
                    exercise.Name = existingExercise.Name;
                    exercise.MuscleGroupId = existingExercise.MuscleGroupId;
                    exercise.MuscleGroup = existingExercise.MuscleGroup;
                }
                else
                {
                    existingMuscleGroup = await _context.muscleGroups.FirstOrDefaultAsync(mg => mg.Name.ToLower() == exercise.MuscleGroup.Name.ToLower());
                    if (existingMuscleGroup != null)
                    {

                        exercise.MuscleGroup = existingMuscleGroup;
                    }
                    else
                    {
                        exercise.MuscleGroup.Id = 0;
                    }
                }


            }
            _context.workoutDays.Add(workoutDay);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(AddWorkoutDay), new { Id = workoutDay.Id }, workoutDay);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkoutDay(int id, WorkoutDay workoutDay)
        {
            var workoutDayToUpdate = await _context.workoutDays.Include(wd => wd.Exercises).ThenInclude(e => e.MuscleGroup).Include(wd => wd.Exercises).ThenInclude(e => e.WorkoutSets).FirstOrDefaultAsync(wd => wd.Id == id);
            if (workoutDayToUpdate == null)
            {
                return NotFound();
            }
            workoutDayToUpdate.Date = workoutDay.Date;
            MuscleGroup? existingMuscleGroup = new MuscleGroup();
            Exercise? existingExercise = new Exercise { MuscleGroup = existingMuscleGroup };
            for (int i = 0; i < workoutDay.Exercises.Count; i++)
            {
                var exercise = workoutDay.Exercises[i];
                existingExercise = await _context.exercises.Include(e => e.MuscleGroup).FirstOrDefaultAsync(e => e.Name.ToLower() == exercise.Name.ToLower());

                if (existingExercise != null)
                {
                    workoutDayToUpdate.Exercises[i].Name = existingExercise.Name;
                    workoutDayToUpdate.Exercises[i].MuscleGroupId = existingExercise.MuscleGroupId;
                    workoutDayToUpdate.Exercises[i].MuscleGroup = existingExercise.MuscleGroup;
                }
                else
                {
                    existingMuscleGroup = await _context.muscleGroups.FirstOrDefaultAsync(mg => mg.Name.ToLower() == exercise.MuscleGroup.Name.ToLower());
                    if (existingMuscleGroup != null)
                    {

                        workoutDayToUpdate.Exercises[i].MuscleGroup = existingMuscleGroup;
                    }
                    else
                    {
                        workoutDayToUpdate.Exercises[i].MuscleGroup.Id = 0;
                    }
                }
                foreach(var ex in workoutDay.Exercises)
                {
                    workoutDayToUpdate.Exercises[i].WorkoutSets = ex.WorkoutSets;
                }


            }
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkoutDay(int id)
        {
            var workoutDayToDelete = await _context.workoutDays.Include(wd => wd.Exercises).ThenInclude(e => e.MuscleGroup).Include(wd => wd.Exercises).ThenInclude(e => e.WorkoutSets).FirstOrDefaultAsync(wd => wd.Id == id);
            if (workoutDayToDelete == null)
            {
                return NotFound();
            }
            _context.workoutDays.Remove(workoutDayToDelete);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
