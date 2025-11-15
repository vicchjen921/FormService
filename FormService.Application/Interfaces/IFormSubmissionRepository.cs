using FormService.Domain.Entities;

namespace FormService.Application.Interfaces
{
    public interface IFormSubmissionRepository
    {
        Task AddAsync(FormSubmission submission);
        Task<IEnumerable<FormSubmission>> GetAllAsync();
        Task<FormSubmission?> GetByIdAsync(Guid id);
        Task<IEnumerable<FormSubmission>> SearchAsync(string keyword);
    }
}