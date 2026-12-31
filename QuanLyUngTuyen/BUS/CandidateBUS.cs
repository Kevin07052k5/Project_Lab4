using System;
using System.Collections.Generic;
using DAL;
using DAL.Entities;

namespace BUS
{
    public class CandidateBUS
    {
        private readonly CandidateDAL candidateDAL = new CandidateDAL();

        public List<Candidate> GetAll()
        {
            return candidateDAL.GetAll();
        }

        public Candidate GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }
            return candidateDAL.GetByEmail(email);
        }

        public List<int> GetSkillIdsByCandidate(int cvNo)
        {
            return candidateDAL.GetSkillIdsByCandidate(cvNo);
        }

        public bool SaveOrUpdate(Candidate c, List<int> skillIds)
        {
            if (c == null)
            {
                throw new Exception("Dữ liệu ứng viên không hợp lệ!");
            }

            if (string.IsNullOrWhiteSpace(c.FullName))
            {
                throw new Exception("Vui lòng nhập họ tên ứng viên!");
            }

            if (string.IsNullOrWhiteSpace(c.EmailAddress) || !c.EmailAddress.Contains("@"))
            {
                throw new Exception("Vui lòng nhập địa chỉ Email hợp lệ!");
            }

            if (c.WorkExperienceYear != null && c.WorkExperienceYear < 0)
            {
                throw new Exception("Số năm kinh nghiệm không được nhỏ hơn 0!");
            }

            if (c.ExpectedSalary != null && c.ExpectedSalary < 0)
            {
                throw new Exception("Mức lương mong muốn không được nhỏ hơn 0!");
            }

            return candidateDAL.SaveOrUpdate(c, skillIds);
        }

        public bool Delete(int cvNo)
        {
            return candidateDAL.Delete(cvNo);
        }
    }
}
