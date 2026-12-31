using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("Job")]
    public class Job
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobId { get; set; }

        [Required]
        [StringLength(100)]
        public string JobTitle { get; set; }

        public string JobDescription { get; set; }

        public int RequiredSkillId { get; set; }

        public int RequiredExperience { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal RequiredMaxSalary { get; set; }

        [ForeignKey("RequiredSkillId")]
        public virtual Skill Skill { get; set; }

        public override string ToString()
        {
            return JobTitle;
        }
    }
}
