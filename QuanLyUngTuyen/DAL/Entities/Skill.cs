using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("Skill")]
    public class Skill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SkillNo { get; set; }

        [Required]
        [StringLength(100)]
        public string SkillName { get; set; }

        public virtual ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();

        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

        public override string ToString()
        {
            return SkillName;
        }
    }
}
