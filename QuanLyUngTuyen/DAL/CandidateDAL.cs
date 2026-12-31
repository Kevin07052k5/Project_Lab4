using System.Collections.Generic;
using System.Linq;
using DAL.Entities;

namespace DAL
{
    public class CandidateDAL
    {
        public List<Candidate> GetAll()
        {
            using (var db = new CandidateContext())
            {
                return db.Candidates.OrderBy(c => c.CVNo).ToList();
            }
        }

        public Candidate GetByEmail(string email)
        {
            using (var db = new CandidateContext())
            {
                string mail = email.Trim().ToLower();
                return db.Candidates.FirstOrDefault(c => c.EmailAddress.ToLower() == mail);
            }
        }

        public List<int> GetSkillIdsByCandidate(int cvNo)
        {
            using (var db = new CandidateContext())
            {
                return db.CandidateSkills
                    .Where(cs => cs.CVNo == cvNo)
                    .Select(cs => cs.SkillNo)
                    .ToList();
            }
        }

        public bool SaveOrUpdate(Candidate c, List<int> skillIds)
        {
            using (var db = new CandidateContext())
            {
                string mail = c.EmailAddress.Trim().ToLower();
                var tonTai = db.Candidates.FirstOrDefault(x => x.EmailAddress.ToLower() == mail);
                bool laThemMoi = false;
                int maUngVien;

                if (tonTai == null)
                {
                    var uvMoi = new Candidate
                    {
                        FullName = c.FullName.Trim(),
                        EmailAddress = c.EmailAddress.Trim(),
                        WorkExperienceYear = c.WorkExperienceYear,
                        ExpectedSalary = c.ExpectedSalary
                    };
                    db.Candidates.Add(uvMoi);
                    db.SaveChanges();
                    maUngVien = uvMoi.CVNo;
                    laThemMoi = true;
                }
                else
                {
                    tonTai.FullName = c.FullName.Trim();
                    tonTai.WorkExperienceYear = c.WorkExperienceYear;
                    tonTai.ExpectedSalary = c.ExpectedSalary;

                    var dsCu = db.CandidateSkills.Where(cs => cs.CVNo == tonTai.CVNo).ToList();
                    if (dsCu.Count > 0)
                    {
                        db.CandidateSkills.RemoveRange(dsCu);
                    }
                    db.SaveChanges();
                    maUngVien = tonTai.CVNo;
                }

                if (skillIds != null && skillIds.Count > 0)
                {
                    foreach (int id in skillIds.Distinct())
                    {
                        db.CandidateSkills.Add(new CandidateSkill
                        {
                            CVNo = maUngVien,
                            SkillNo = id
                        });
                    }
                    db.SaveChanges();
                }

                return laThemMoi;
            }
        }

        public bool Delete(int cvNo)
        {
            using (var db = new CandidateContext())
            {
                var uv = db.Candidates.FirstOrDefault(c => c.CVNo == cvNo);
                if (uv == null)
                {
                    return false;
                }

                var dsKyNang = db.CandidateSkills.Where(cs => cs.CVNo == cvNo).ToList();
                if (dsKyNang.Count > 0)
                {
                    db.CandidateSkills.RemoveRange(dsKyNang);
                }

                db.Candidates.Remove(uv);
                db.SaveChanges();
                return true;
            }
        }
    }
}
