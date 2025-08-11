using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymDiary.Data;

namespace GymDiary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MuscleGroupController(GymDbContext context) : ControllerBase
    {
        private readonly GymDbContext _context = context;
        [HttpGet]
        public async Task<ActionResult<List<MuscleGroup>>> GetMuscleGroups()
        {
            return Ok(await _context.muscleGroups.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MuscleGroup>> GetMuscleGroupById(int id)
        {
            var muscleGroup = await _context.muscleGroups.FindAsync(id);
            if (muscleGroup == null) return NotFound();
            return Ok(muscleGroup);
        }

        [HttpPost]
        public async Task<ActionResult<MuscleGroup>> AddMuscleGroup(MuscleGroup muscleGroup)
        {
            if (muscleGroup is null) return BadRequest();
            muscleGroup.Id = 0; // Ensure the Id is set to 0 for new entries
            _context.muscleGroups.Add(muscleGroup);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(AddMuscleGroup), new { Id = muscleGroup.Id }, muscleGroup);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMuscleGroup(int id, MuscleGroup muscleGroup)
        {
            var muscleGroupToUpdate = await _context.muscleGroups.FindAsync(id);
            if (muscleGroupToUpdate == null) return NotFound();

            muscleGroupToUpdate.Name = muscleGroup.Name;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMuscleGroup(int id)
        {
            var muscleGroupToDelete = await _context.muscleGroups.FindAsync(id);
            if (muscleGroupToDelete == null) return NotFound();
            _context.muscleGroups.Remove(muscleGroupToDelete);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
