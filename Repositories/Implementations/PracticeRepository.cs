
using RealTimeCollaborativeApp.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class PracticeRepository : BaseRepository<Practice>, IPracticeRepository
{
    public PracticeRepository(PairProgrammingDbContext context, ILogger<Practice> logger) : base(context, logger)
    {
    }

    public override async Task<IEnumerable<Practice>> GetAllAsync()
    {
        return await _dbSet
            .Include(p => p.PracticeTags)
                .ThenInclude(pt => pt.Tag)
            .Include(p => p.PracticeHints)
                .ThenInclude(ph => ph.Hint)
            .Include(p => p.PracticeTestcases)
                .ThenInclude(pt => pt.Testcase)
            .ToListAsync();
    }

    public override async Task<Practice?> GetByIdAsync(object id)
    {
        if (id is Guid guidId)
        {
            return await _dbSet
                .Include(p => p.PracticeTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.PracticeHints)
                    .ThenInclude(ph => ph.Hint)
                .Include(p => p.PracticeTestcases)
                    .ThenInclude(pt => pt.Testcase)
                .FirstOrDefaultAsync(p => p.PracticeId == guidId);
        }
        return await base.GetByIdAsync(id);
    }

    public override async Task<IEnumerable<Practice>> FindAsync(System.Linq.Expressions.Expression<Func<Practice, bool>> predicate)
    {
        return await _dbSet
            .Include(p => p.PracticeTags)
                .ThenInclude(pt => pt.Tag)
            .Include(p => p.PracticeHints)
                .ThenInclude(ph => ph.Hint)
            .Include(p => p.PracticeTestcases)
                .ThenInclude(pt => pt.Testcase)
            .Where(predicate)
            .ToListAsync();
    }
}
