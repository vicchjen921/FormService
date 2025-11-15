namespace FormService.Application.DTOs
{
    public class FormSubmissionDto
    {
        public Guid Id { get; set; }
        public string FormName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public string DataJson { get; set; } = string.Empty;
    }
}