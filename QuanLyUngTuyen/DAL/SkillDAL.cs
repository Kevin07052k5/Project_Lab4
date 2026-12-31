using System.Collections.Generic;
using System.Linq;
using DAL.Entities;

namespace DAL
{
    public class SkillDAL
    {
        public List<Skill> GetAll()
        {
            using (var db = new CandidateContext())
            {
                return db.Skills.OrderBy(s => s.SkillNo).ToList();
            }
        }

        public Skill GetById(int skillNo)
        {
            using (var db = new CandidateContext())
            {
                return db.Skills.FirstOrDefault(s => s.SkillNo == skillNo);
            }
        }
    }
}
