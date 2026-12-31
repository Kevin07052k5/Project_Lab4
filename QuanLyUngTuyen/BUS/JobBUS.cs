using System.Collections.Generic;
using DAL;
using DAL.Entities;

namespace BUS
{
    public class JobBUS
    {
        private readonly JobDAL jobDAL = new JobDAL();

        public List<Job> GetAll()
        {
            return jobDAL.GetAll();
        }

        public List<Candidate> FindMatchingCandidates(int jobId)
        {
            return jobDAL.FindMatchingCandidates(jobId);
        }

        public void SeedSampleDataIfEmpty()
        {
            jobDAL.SeedSampleDataIfEmpty();
        }
    }
}
