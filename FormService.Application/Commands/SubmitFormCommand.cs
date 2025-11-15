using MediatR;
using FormService.Application.DTOs;

namespace FormService.Application.Commands
{
    public class SubmitFormCommand : IRequest<FormSubmissionDto>
    {
        public string FormName { get; init; } = string.Empty;
        public string DataJson { get; init; } = "{}";
    }
}