using FormService.Application.DTOs;
using FormService.Application.Interfaces;
using FormService.Domain.Entities;
using MediatR;

namespace FormService.Application.Commands
{
    public class SubmitFormHandler : IRequestHandler<SubmitFormCommand, FormSubmissionDto>
    {
        private readonly IFormSubmissionRepository _repo;

        public SubmitFormHandler(IFormSubmissionRepository repo) => _repo = repo;

        public async Task<FormSubmissionDto> Handle(SubmitFormCommand request, CancellationToken cancellationToken)
        {
            var entity = new FormSubmission
            {
                FormName = request.FormName ?? string.Empty,
                DataJson = request.DataJson ?? "{}"
            };

            await _repo.AddAsync(entity);

            return new FormSubmissionDto
            {
                Id = entity.Id,
                FormName = entity.FormName,
                SubmittedAt = entity.SubmittedAt,
                DataJson = entity.DataJson
            };
        }
    }
}