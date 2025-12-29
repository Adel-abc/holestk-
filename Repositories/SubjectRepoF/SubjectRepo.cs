using final_revision.ApplicationDbContext;
using final_revision.Models;
using final_revision.Repositories.Generic;

namespace final_revision.Repositories.SubjectRepoF
{
    public class SubjectRepo : GenericRepo<Subject>, ISubjectRepo
    {
        public SubjectRepo(AppDbContext context) : base(context)
        {
        }
    }
}
