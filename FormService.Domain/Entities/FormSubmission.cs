using System;

namespace FormService.Domain.Entities
{
    public class FormSubmission
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FormName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public string DataJson { get; set; } = string.Empty;
    }
}