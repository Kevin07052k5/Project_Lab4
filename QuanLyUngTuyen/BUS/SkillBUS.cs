using System.Collections.Generic;
using DAL;
using DAL.Entities;

namespace BUS
{
    public class SkillBUS
    {
        private readonly SkillDAL skillDAL = new SkillDAL();

        public List<Skill> GetAll()
        {
            return skillDAL.GetAll();
        }

        public Skill GetById(int skillNo)
        {
            return skillDAL.GetById(skillNo);
        }
    }
}
