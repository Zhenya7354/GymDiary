using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymDiary.Data;

namespace GymDiary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExercisesController(GymDbContext context) : ControllerBase
    {
        private readonly GymDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<List<Exercise>>> GetExercises()
        {
            return Ok(await _context.exercises.Include(e => e.MuscleGroup).Include(e => e.WorkoutSets).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Exercise>> GetExerciseById(int id)
        {
            var exercise = await _context.exercises.Include(e => e.MuscleGroup).Include(e => e.WorkoutSets).FirstOrDefaultAsync(e => e.Id == id);
            if (exercise == null) return NotFound();
            return Ok(exercise);
        }

        [HttpPost]
        public async Task<ActionResult<Exercise>> AddExercise(Exercise exercise)
        {
            if (exercise is null) return BadRequest();
            var muscleGroupInDb = await _context.muscleGroups.FirstOrDefaultAsync(e => e.Name.ToLower() == exercise.MuscleGroup.Name.ToLower());
            if (muscleGroupInDb != null)
            {
                exercise.MuscleGroupId = muscleGroupInDb.Id;
                exercise.MuscleGroup = null;
            }
            else
            {
                exercise.MuscleGroup.Id = 0;
                _context.muscleGroups.Add(exercise.MuscleGroup);
                await _context.SaveChangesAsync();
            }
            foreach (var set in exercise.WorkoutSets)
            {
                set.ExerciseId = exercise.Id;
            }

                _context.exercises.Add(exercise);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(AddExercise), new {Id = exercise.Id}, exercise);  
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExercise(int id,Exercise exercise)
        {
            var exerciseToUpdate = await _context.exercises.FindAsync(id);
            var muscleGroupInDb = await _context.muscleGroups.FirstOrDefaultAsync(e => e.Name.ToLower() == exercise.MuscleGroup.Name.ToLower());

            if (exerciseToUpdate == null) return NotFound();

            if (muscleGroupInDb == null)
                muscleGroupInDb = exercise.MuscleGroup;

            if(exercise.Name != "" ) { exerciseToUpdate.Name = exercise.Name; }
            else if(exercise.MuscleGroup.Name != "") {  exerciseToUpdate.MuscleGroupId = muscleGroupInDb.Id; }
            else if(exercise.WorkoutSets.Count > 0)
            {
                exerciseToUpdate.WorkoutSets = exercise.WorkoutSets;
                foreach (var set in exerciseToUpdate.WorkoutSets)
                {
                    set.ExerciseId = id;
                }
            }
                await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExercise(int id)
        {
            var toDelete =await _context.exercises.FindAsync(id);
            if (toDelete == null) return NotFound();
            _context.exercises.Remove(toDelete);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
