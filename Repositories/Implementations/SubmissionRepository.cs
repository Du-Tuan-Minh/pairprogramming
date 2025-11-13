
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Repositories.Implementations;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using RealTimeCollaborativeApp.Data;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class SubmissionRepository : BaseRepository<Submission>, ISubmissionRepository
{
    public SubmissionRepository(PairProgrammingDbContext context, ILogger<Submission> logger) : base(context, logger)
    {
    }



    public async Task<Submission?> GetDetailAsync(Guid id)
    {
        return await _dbSet
            .Include(s => s.PracticeSubmission)
                .ThenInclude(ps => ps.Practice)
            .Include(s => s.CodeLanguage)
            .Include(s => s.PracticeSubmission)
            .Include(s => s.QuestionSubmissions)
                .ThenInclude(qs => qs.Question)
            .Include(s => s.SubmissionTags)
                .ThenInclude(st => st.Tag)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.SubmissionId == id);
    }


    public async Task<List<Submission>> GetPracticeSubmissionsBySessionAndUserAsync(Guid sessionId, Guid userId)
    {
        return await _dbSet
            .Include(s => s.PracticeSubmission)
                .ThenInclude(ps => ps.Practice)
            .Where(s => s.SessionId == sessionId &&
                       s.UserId == userId &&
                       s.PracticeSubmission != null)
            .OrderByDescending(s => s.SubmitTime)
            .AsNoTracking()
            .ToListAsync();
    }
}
