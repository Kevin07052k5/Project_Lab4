using System.Collections.Generic;
using System.Linq;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class JobDAL
    {
        public List<Job> GetAll()
        {
            using (var db = new CandidateContext())
            {
                return db.Jobs
                    .Include(j => j.Skill)
                    .OrderBy(j => j.JobId)
                    .ToList();
            }
        }

        public List<Candidate> FindMatchingCandidates(int jobId)
        {
            using (var db = new CandidateContext())
            {
                var job = db.Jobs.FirstOrDefault(j => j.JobId == jobId);
                if (job == null)
                {
                    return new List<Candidate>();
                }

                var dsCVCoSkill = db.CandidateSkills
                    .Where(cs => cs.SkillNo == job.RequiredSkillId)
                    .Select(cs => cs.CVNo)
                    .ToList();

                var ketQua = db.Candidates
                    .Where(c => dsCVCoSkill.Contains(c.CVNo)
                             && c.WorkExperienceYear != null
                             && c.WorkExperienceYear >= job.RequiredExperience
                             && c.ExpectedSalary != null
                             && c.ExpectedSalary <= job.RequiredMaxSalary)
                    .OrderBy(c => c.CVNo)
                    .ToList();

                return ketQua;
            }
        }

        public void SeedSampleDataIfEmpty()
        {
            using (var db = new CandidateContext())
            {
                db.Database.EnsureCreated();

                if (!db.Skills.Any())
                {
                    db.Database.OpenConnection();
                    try
                    {
                        db.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Skill] ON");
                        db.Database.ExecuteSqlRaw(@"
                            INSERT INTO [dbo].[Skill] ([SkillNo], [SkillName]) VALUES
                            (9, N'C#'),
                            (10, N'Java'),
                            (11, N'Spring Boot (Java)'),
                            (12, N'Python'),
                            (13, N'HTML, CSS, Javascript'),
                            (14, N'AI'),
                            (15, N'Data Analysis'),
                            (16, N'iOS app development (Swift)'),
                            (17, N'Android app development (Kotlin)')");
                        db.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Skill] OFF");
                    }
                    finally
                    {
                        db.Database.CloseConnection();
                    }
                }

                if (!db.Candidates.Any())
                {
                    db.Database.OpenConnection();
                    try
                    {
                        db.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Candidate] ON");
                        db.Database.ExecuteSqlRaw(@"
                            INSERT INTO [dbo].[Candidate] ([CVNo], [FullName], [EmailAddress], [WorkExperienceYear], [ExpectedSalary]) VALUES
                            (0, N'Nguyễn Văn A', N'a@gmail.com', 2, 5000.00),
                            (1, N'Nguyễn Văn B', N'b@gmail.com', 3, 6000.00),
                            (2, N'Nguyễn Văn C', N'c@gmail.com', 5, 6000.00),
                            (3, N'Nguyễn Văn D', N'd@gmail.com', 4, 3000.00),
                            (4, N'Nguyễn Văn E', N'e@gmail.com', NULL, NULL)");
                        db.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Candidate] OFF");
                    }
                    finally
                    {
                        db.Database.CloseConnection();
                    }
                }

                bool jobTrong = !db.Jobs.Any();
                bool kyNangUVTrong = !db.CandidateSkills.Any();

                if (!jobTrong)
                {
                    return;
                }

                var dsSkill = db.Skills.ToList();
                if (dsSkill.Count == 0)
                {
                    return;
                }

                var skCSharp = dsSkill.FirstOrDefault(s => s.SkillName == "C#") ?? dsSkill[0];
                var skJava = dsSkill.FirstOrDefault(s => s.SkillName == "Java") ?? dsSkill[0];
                var skAI = dsSkill.FirstOrDefault(s => s.SkillName == "AI") ?? dsSkill[0];
                var skWeb = dsSkill.FirstOrDefault(s => s.SkillName.Contains("HTML")) ?? dsSkill[0];

                db.Jobs.Add(new Job
                {
                    JobTitle = "Lập trình viên C# .NET",
                    JobDescription = "Phát triển ứng dụng WinForms và hệ thống quản lý trên nền tảng .NET.",
                    RequiredSkillId = skCSharp.SkillNo,
                    RequiredExperience = 2,
                    RequiredMaxSalary = 6500m
                });

                db.Jobs.Add(new Job
                {
                    JobTitle = "Lập trình viên Java Backend",
                    JobDescription = "Xây dựng và bảo trì hệ thống dịch vụ backend bằng ngôn ngữ Java.",
                    RequiredSkillId = skJava.SkillNo,
                    RequiredExperience = 3,
                    RequiredMaxSalary = 6000m
                });

                db.Jobs.Add(new Job
                {
                    JobTitle = "Kỹ sư Trí tuệ nhân tạo (AI)",
                    JobDescription = "Nghiên cứu, huấn luyện và triển khai mô hình AI vào sản phẩm thực tế.",
                    RequiredSkillId = skAI.SkillNo,
                    RequiredExperience = 4,
                    RequiredMaxSalary = 7000m
                });

                db.Jobs.Add(new Job
                {
                    JobTitle = "Lập trình viên Frontend Web",
                    JobDescription = "Thiết kế và cắt giao diện web tương tác với HTML, CSS, Javascript.",
                    RequiredSkillId = skWeb.SkillNo,
                    RequiredExperience = 1,
                    RequiredMaxSalary = 5500m
                });

                db.SaveChanges();

                if (kyNangUVTrong)
                {
                    var uvA = db.Candidates.FirstOrDefault(c => c.EmailAddress == "a@gmail.com");
                    var uvB = db.Candidates.FirstOrDefault(c => c.EmailAddress == "b@gmail.com");
                    var uvC = db.Candidates.FirstOrDefault(c => c.EmailAddress == "c@gmail.com");
                    var uvD = db.Candidates.FirstOrDefault(c => c.EmailAddress == "d@gmail.com");

                    if (uvA != null)
                    {
                        db.CandidateSkills.Add(new CandidateSkill { CVNo = uvA.CVNo, SkillNo = skCSharp.SkillNo });
                        if (skWeb.SkillNo != skCSharp.SkillNo)
                        {
                            db.CandidateSkills.Add(new CandidateSkill { CVNo = uvA.CVNo, SkillNo = skWeb.SkillNo });
                        }
                    }

                    if (uvB != null)
                    {
                        db.CandidateSkills.Add(new CandidateSkill { CVNo = uvB.CVNo, SkillNo = skCSharp.SkillNo });
                        if (skJava.SkillNo != skCSharp.SkillNo)
                        {
                            db.CandidateSkills.Add(new CandidateSkill { CVNo = uvB.CVNo, SkillNo = skJava.SkillNo });
                        }
                    }

                    if (uvC != null)
                    {
                        db.CandidateSkills.Add(new CandidateSkill { CVNo = uvC.CVNo, SkillNo = skJava.SkillNo });
                        if (skAI.SkillNo != skJava.SkillNo)
                        {
                            db.CandidateSkills.Add(new CandidateSkill { CVNo = uvC.CVNo, SkillNo = skAI.SkillNo });
                        }
                    }

                    if (uvD != null)
                    {
                        db.CandidateSkills.Add(new CandidateSkill { CVNo = uvD.CVNo, SkillNo = skCSharp.SkillNo });
                        if (skAI.SkillNo != skCSharp.SkillNo)
                        {
                            db.CandidateSkills.Add(new CandidateSkill { CVNo = uvD.CVNo, SkillNo = skAI.SkillNo });
                        }
                    }

                    db.SaveChanges();
                }
            }
        }
    }
}
