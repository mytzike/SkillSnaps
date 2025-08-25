// SkillSnaps.Api/Controllers/SkillsController.cs
using Microsoft.AspNetCore.Mvc;
using SkillSnaps.Api.Data;
using SkillSnaps.Shared.Models;
using Microsoft.AspNetCore.Authorization;

namespace SkillSnaps.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillsController : ControllerBase
    {
        private readonly SkillSnapsContext _context;

        public SkillsController(SkillSnapsContext context)
        {
            _context = context;
        }

        // GET: api/skills
        [HttpGet]
        public ActionResult<IEnumerable<Skill>> GetSkills()
        {
            var skills = _context.Skills.ToList();
            return Ok(skills);
        }

        // POST: api/skills
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult<Skill> AddSkill(Skill skill)
        {
            _context.Skills.Add(skill);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetSkills), new { id = skill.Id }, skill);
        }

        // PUT: api/skills/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSkill(int id, Skill skill)
        {
            var existingSkill = await _context.Skills.FindAsync(id);
            if (existingSkill == null)
                return NotFound();

            existingSkill.Name = skill.Name;
            existingSkill.Level = skill.Level;

            await _context.SaveChangesAsync();
            return Ok(existingSkill);
        }

        // DELETE: api/skills/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null)
                return NotFound();

            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
