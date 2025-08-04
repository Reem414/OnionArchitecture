using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace BL.Dto
{
    public class SkillDto
    {
        public int Id { get; set; }
        public string Name { get; set; }


        public SkillDto()
        {
            
        }
        public SkillDto(Skill skill)
        {

            {
                Id = skill.Id;
                Name = skill.Name;
               
            }
            ;
        }


        public Skill convertToModel(SkillDto Dto)
        {
            var skill = new Skill();
            {
                Id = Dto.Id;
                Name = Dto.Name;


            }
            return skill;
        }
       
    }
}

