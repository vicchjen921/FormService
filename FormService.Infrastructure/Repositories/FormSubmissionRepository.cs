using FormService.Application.Interfaces;
using FormService.Domain.Entities;
using FormService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FormService.Infrastructure.Repositories
{
    public class FormSubmissionRepository : IFormSubmissionRepository
    {
        private readonly FormDbContext _db;
        public FormSubmissionRepository(FormDbContext db) => _db = db;

        public async Task AddAsync(FormSubmission submission)
        {
            _db.Submissions.Add(submission);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<FormSubmission>> GetAllAsync()
        {
            return await _db.Submissions
                .OrderByDescending(s => s.SubmittedAt)
                .ToListAsync();
        }

        public async Task<FormSubmission?> GetByIdAsync(Guid id)
        {
            return await _db.Submissions.FindAsync(id);
        }

        public async Task<IEnumerable<FormSubmission>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return await GetAllAsync();

            var q = keyword.Trim();

            
            return await _db.Submissions
                .Where(s => s.FormName.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || s.DataJson.Contains(q, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(s => s.SubmittedAt)
                .ToListAsync();
        }
    }
}