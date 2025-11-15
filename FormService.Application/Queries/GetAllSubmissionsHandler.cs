using FormService.Application.DTOs;
using FormService.Application.Interfaces;
using MediatR;

namespace FormService.Application.Queries
{
    public class GetAllSubmissionsHandler : IRequestHandler<GetAllSubmissionsQuery, IEnumerable<FormSubmissionDto>>
    {
        private readonly IFormSubmissionRepository _repo;
        public GetAllSubmissionsHandler(IFormSubmissionRepository repo) => _repo = repo;

        public async Task<IEnumerable<FormSubmissionDto>> Handle(GetAllSubmissionsQuery request, CancellationToken cancellationToken)
        {
            var all = await _repo.GetAllAsync();
            return all.Select(s => new FormSubmissionDto
            {
                Id = s.Id,
                FormName = s.FormName,
                SubmittedAt = s.SubmittedAt,
                DataJson = s.DataJson
            }).ToList();
        }
    }
}