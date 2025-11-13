using RealTimeCollaborativeApp.Models;

namespace RealTimeCollaborativeApp.Repositories.Interfaces;

public interface ISubmissionRepository : IRepository<Submission>
{

    Task<Submission?> GetDetailAsync(Guid id);
    Task<List<Submission>> GetPracticeSubmissionsBySessionAndUserAsync(Guid sessionId, Guid userId);
}