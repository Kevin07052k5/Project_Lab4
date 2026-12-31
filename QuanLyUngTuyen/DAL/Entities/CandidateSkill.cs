using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("CandidateSkill")]
    public class CandidateSkill
    {
        public int CVNo { get; set; } = -1;

        public int SkillNo { get; set; } = -1;

        [ForeignKey("CVNo")]
        public virtual Candidate Candidate { get; set; }

        [ForeignKey("SkillNo")]
        public virtual Skill Skill { get; set; }
    }
}
