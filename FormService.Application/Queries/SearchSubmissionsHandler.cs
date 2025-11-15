using FormService.Application.DTOs;
using FormService.Application.Interfaces;
using MediatR;

namespace FormService.Application.Queries
{
    public class SearchSubmissionsHandler : IRequestHandler<SearchSubmissionsQuery, IEnumerable<FormSubmissionDto>>
    {
        private readonly IFormSubmissionRepository _repo;
        public SearchSubmissionsHandler(IFormSubmissionRepository repo) => _repo = repo;

        public async Task<IEnumerable<FormSubmissionDto>> Handle(SearchSubmissionsQuery request, CancellationToken cancellationToken)
        {
            var found = await _repo.SearchAsync(request.Keyword ?? string.Empty);
            return found.Select(s => new FormSubmissionDto
            {
                Id = s.Id,
                FormName = s.FormName,
                SubmittedAt = s.SubmittedAt,
                DataJson = s.DataJson
            }).ToList();
        }
    }
}