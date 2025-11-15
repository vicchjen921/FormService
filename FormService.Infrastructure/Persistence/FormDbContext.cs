using FormService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FormService.Infrastructure.Persistence
{
    public class FormDbContext : DbContext
    {
        public FormDbContext(DbContextOptions<FormDbContext> options) : base(options) { }
        public DbSet<FormSubmission> Submissions { get; set; } = null!;
    }
}