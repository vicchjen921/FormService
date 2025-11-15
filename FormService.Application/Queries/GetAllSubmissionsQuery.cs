using MediatR;
using FormService.Application.DTOs;

namespace FormService.Application.Queries
{
    public class GetAllSubmissionsQuery : IRequest<IEnumerable<FormSubmissionDto>>
    {
    }
}