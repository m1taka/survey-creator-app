using Microsoft.EntityFrameworkCore;
using SurveyApi.Domain.Entities;
using System.Text.Json;

namespace SurveyApi.Infrastructure.Persistence;

public class SurveyDbContext : DbContext
{
    public SurveyDbContext(DbContextOptions<SurveyDbContext> options) : base(options)
    {
    }

    public DbSet<Survey> Surveys { get; set; }
    public DbSet<Question> Questions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Survey configuration
        modelBuilder.Entity<Survey>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasMany(e => e.Questions)
                  .WithOne()
                  .HasForeignKey(q => q.SurveyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Question configuration
        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Text).IsRequired();
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.Required).IsRequired();
            entity.Property(e => e.Order).IsRequired();
            entity.Property(e => e.SurveyId).IsRequired();

            // Store Options as JSON
            entity.Property(e => e.Options)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<List<QuestionOption>>(v, (JsonSerializerOptions?)null) ?? new List<QuestionOption>()
                  );
        });
    }
}
