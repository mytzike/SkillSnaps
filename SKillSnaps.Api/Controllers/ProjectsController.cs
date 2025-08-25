using Microsoft.AspNetCore.Mvc;
using SkillSnaps.Api.Data;
using SkillSnaps.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text.Json;

namespace SkillSnaps.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly SkillSnapsContext _context;
        private readonly IMemoryCache _cache;

        public ProjectsController(SkillSnapsContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }



        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var stopwatch = Stopwatch.StartNew();

            const string cacheKey = "projects";
            List<Project>? projects;

            bool cacheHit = _cache.TryGetValue(cacheKey, out projects);

            if (!cacheHit || projects == null)
            {
                projects = await _context.Projects
                    .AsNoTracking()
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10))
                    .SetPriority(CacheItemPriority.Normal);

                _cache.Set(cacheKey, projects, cacheOptions);
            }

            stopwatch.Stop();
            Console.WriteLine($"[ProjectsController] {(cacheHit ? "Cache HIT" : "Cache MISS")} - Duration: {stopwatch.ElapsedMilliseconds} ms");

            return Ok(projects);
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Project>> AddProject([FromBody] Project project)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("[AddProject] Invalid model state.");
                return BadRequest(ModelState);
            }

            if (project.PortfolioUserId <= 0)
            {
                Console.WriteLine("[AddProject] Missing or invalid PortfolioUserId.");
                return BadRequest("PortfolioUserId is required.");
            }

            Console.WriteLine($"[AddProject] Incoming project for PortfolioUserId: {project.PortfolioUserId}");

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            _cache.Remove("projects"); // Invalidate cache

            return CreatedAtAction(nameof(GetProjects), new { id = project.Id }, project);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProject(int id, Project project)
        {
            var existingProject = await _context.Projects
            .Include(p => p.PortfolioUser)
            .FirstOrDefaultAsync(p => p.Id == id);

            if (existingProject == null)
                return NotFound();

            existingProject.Title = project.Title;
            existingProject.Description = project.Description;
            existingProject.ImageUrl = project.ImageUrl;

            await _context.SaveChangesAsync();
            _cache.Remove("projects"); // Invalidate cache

            return Ok(existingProject);
        }
        
            [HttpDelete("{id}")]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> DeleteProject(int id)
            {
                var project = await _context.Projects.FindAsync(id);
                if (project == null)
                    return NotFound();

                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();

                _cache.Remove("projects"); // Invalidate cache

                return NoContent();
            }
    }
}
