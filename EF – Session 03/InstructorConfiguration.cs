using LearningPlatform.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace LearningPlatform.Configurations;
public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.FullName).IsRequired().HasMaxLength(100);
        builder.Property(i => i.Email).IsRequired().HasMaxLength(150);
        builder.Property(i => i.Bio).HasMaxLength(500);
        builder.Property(i => i.JoinedAt).IsRequired();

        builder.HasMany(i => i.Courses)
               .WithOne(c => c.Instructor)
               .HasForeignKey(c => c.InstructorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Instructor { Id = 1, FullName = "Ahmed Hassan", Email = "ahmed@learn.com", Bio = "Senior backend developer", JoinedAt = new DateTime(2023, 1, 15) },
            new Instructor { Id = 2, FullName = "Sara Mohamed", Email = "sara@learn.com", Bio = "Database and EF Core trainer", JoinedAt = new DateTime(2023, 3, 10) },
            new Instructor { Id = 3, FullName = "Omar Khaled", Email = "omar@learn.com", Bio = null, JoinedAt = new DateTime(2023, 6, 1) }
        );
    }
}
