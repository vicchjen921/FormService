using FormService.Application.DTOs;
using MediatR;

namespace FormService.Application.Queries
{
    public class SearchSubmissionsQuery : IRequest<IEnumerable<FormSubmissionDto>>
    {
        public string Keyword { get; init; } = string.Empty;
    }
}