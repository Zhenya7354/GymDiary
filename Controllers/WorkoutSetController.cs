using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymDiary.Data;

namespace GymDiary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkoutSetController(GymDbContext context) : ControllerBase
    {
        private readonly GymDbContext _context = context;
        [HttpGet]
        public async Task<ActionResult<List<WorkoutSet>>> GetWorkoutSets()
        {
            var workoutSets = await _context.workoutSets
                .ToListAsync();
            return Ok(workoutSets);
        }
        [HttpGet("exercise/{exerciseId}")]
        public async Task<ActionResult<List<WorkoutSet>>> GetExerciseWorkoutSets(int exerciseId)
        {
            var workoutSets = await _context.workoutSets
                .Where(ws => ws.ExerciseId == exerciseId).ToListAsync();
            if (workoutSets == null || workoutSets.Count <= 0)
            {
                return NotFound();
            }
            return Ok(workoutSets);
        }
        [HttpGet("{workoutSetId}")]
        public async Task<ActionResult<WorkoutSet>> GetWorkoutSetById(int workoutSetId)
        {
            var workoutSet = await _context.workoutSets
                .FirstOrDefaultAsync(ws => ws.Id == workoutSetId);
            if (workoutSet == null)
            {
                return NotFound();
            }
            return Ok(workoutSet);
        }
        [HttpGet("{exerciseId}/{workoutSetId}")]
        public async Task<ActionResult<WorkoutSet>> GetExerciseWorkoutSetById(int exerciseId, int workoutSetId)
        {
            var workoutSet = await _context.workoutSets
                .FirstOrDefaultAsync(ws => ws.ExerciseId == exerciseId && ws.Id == workoutSetId);
            if (workoutSet == null)
            {
                return NotFound();
            }
            return Ok(workoutSet);
        }
        [HttpPost]
        public async Task<ActionResult<WorkoutSet>> AddWorkoutSet(WorkoutSet workoutSet)
        {
            if (workoutSet == null)
            {
                return BadRequest();
            }
            var exercise = await _context.exercises.FindAsync(workoutSet.ExerciseId);
            if (exercise == null)
            {
                return NotFound("Exercise not found");
            }
            _context.workoutSets.Add(workoutSet);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(AddWorkoutSet), new { Id = workoutSet.Id }, workoutSet);
        }
        [HttpPut("{workoutSetId}")]
        public async Task<IActionResult> UpdateWorkoutSet(int workoutSetId, WorkoutSet workoutSet)
        {

            var existingWorkoutSet = await _context.workoutSets.FindAsync(workoutSetId);
            if (existingWorkoutSet == null)
            {
                return NotFound();
            }
            existingWorkoutSet.Weight = workoutSet.Weight;
            existingWorkoutSet.Reps = workoutSet.Reps;
            if (workoutSet.ExerciseId > 1)
            {
                existingWorkoutSet.ExerciseId = workoutSet.ExerciseId;
            }
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{workoutSetId}")]
        public async Task<IActionResult> DeleteWorkoutSet(int workoutSetId)
        {
            var setToDelete = await _context.workoutSets.FindAsync(workoutSetId);
            if (setToDelete == null)
            {
                return NotFound();
            }
            _context.workoutSets.Remove(setToDelete);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
