using SkillSnaps.Api.Data;
using SkillSnaps.Shared.Models;

namespace SkillSnaps.Api.Services
{
    public class SkillService
    {
        private readonly SkillSnapsContext _context;

        public SkillService(SkillSnapsContext context)
        {
            _context = context;
        }

        public IEnumerable<Skill> GetAllSkills()
        {
            return _context.Skills.ToList();
        }

        public void AddSkill(Skill skill)
        {
            _context.Skills.Add(skill);
            _context.SaveChanges();
        }
        
    }
}
