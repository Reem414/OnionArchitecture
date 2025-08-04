using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Dto;
using DAL.Data;

namespace BL.Service.SkillService
{
    public class SkillService : ISkillService
    { private readonly ApplicationDbContext _context;
        public SkillService(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<SkillDto> GetAll()
        {
            var data = _context.Skills
                .Select(s => new SkillDto(s))
                .ToList();
            return data ?? new List<SkillDto>();
        }
    }
}
