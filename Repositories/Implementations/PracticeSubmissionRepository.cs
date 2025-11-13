
using RealTimeCollaborativeApp.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class PracticeSubmissionRepository : BaseRepository<PracticeSubmission>, IPracticeSubmissionRepository
{
    public PracticeSubmissionRepository(PairProgrammingDbContext context, ILogger<PracticeSubmission> logger) : base(context, logger)
    {
    }
}
