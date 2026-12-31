using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CandidateContext : DbContext
    {
        public CandidateContext()
        {
        }

        public CandidateContext(DbContextOptions<CandidateContext> options) : base(options)
        {
        }

        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<CandidateSkill> CandidateSkills { get; set; }
        public DbSet<Job> Jobs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=Candidates;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Candidate>()
                .Property(c => c.CVNo)
                .HasSentinel(-1);

            modelBuilder.Entity<Candidate>()
                .HasIndex(c => c.EmailAddress)
                .IsUnique();

            modelBuilder.Entity<Skill>()
                .HasIndex(s => s.SkillName)
                .IsUnique();

            modelBuilder.Entity<CandidateSkill>()
                .HasKey(cs => new { cs.CVNo, cs.SkillNo });

            modelBuilder.Entity<CandidateSkill>()
                .Property(cs => cs.CVNo)
                .ValueGeneratedNever()
                .HasSentinel(-1);

            modelBuilder.Entity<CandidateSkill>()
                .Property(cs => cs.SkillNo)
                .ValueGeneratedNever()
                .HasSentinel(-1);

            modelBuilder.Entity<CandidateSkill>()
                .HasOne(cs => cs.Candidate)
                .WithMany(c => c.CandidateSkills)
                .HasForeignKey(cs => cs.CVNo)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CandidateSkill>()
                .HasOne(cs => cs.Skill)
                .WithMany(s => s.CandidateSkills)
                .HasForeignKey(cs => cs.SkillNo)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Job>()
                .HasOne(j => j.Skill)
                .WithMany(s => s.Jobs)
                .HasForeignKey(j => j.RequiredSkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
