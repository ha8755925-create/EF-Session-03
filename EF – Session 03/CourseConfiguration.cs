using LearningPlatform.Entities;
using LearningPlatform.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace LearningPlatform.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Description).HasMaxLength(1000);
        builder.Property(c => c.Price).HasPrecision(10, 2);
        builder.Property(c => c.Level).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.IsPublished).IsRequired();

        builder.HasMany(c => c.Enrollments)
               .WithOne(e => e.Course)
               .HasForeignKey(e => e.CourseId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new Course { Id = 1, Title = "ASP.NET Core Web API", Description = "Build REST APIs", Price = 1200m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedAt = new DateTime(2024, 2, 1), InstructorId = 1, CategoryId = 5 },
            new Course { Id = 2, Title = "C# Fundamentals", Description = "Start with C#", Price = 600m, Level = CourseLevel.Beginner, IsPublished = true, PublishedAt = new DateTime(2024, 1, 10), InstructorId = 1, CategoryId = 1 },
            new Course { Id = 3, Title = "EF Core Deep Dive", Description = null, Price = 900m, Level = CourseLevel.Advanced, IsPublished = true, PublishedAt = new DateTime(2024, 3, 15), InstructorId = 2, CategoryId = 5 },
            new Course { Id = 4, Title = "HTML and CSS Basics", Description = "Web basics", Price = 400m, Level = CourseLevel.Beginner, IsPublished = true, PublishedAt = new DateTime(2024, 2, 20), InstructorId = 3, CategoryId = 4 },
            new Course { Id = 5, Title = "Advanced Design Patterns", Description = null, Price = 1500m, Level = CourseLevel.Advanced, IsPublished = false, PublishedAt = null, InstructorId = 2, CategoryId = 3 },
            new Course { Id = 6, Title = "Figma for Designers", Description = "UI design", Price = 700m, Level = CourseLevel.Intermediate, IsPublished = false, PublishedAt = null, InstructorId = 3, CategoryId = 6 }
        );
    }
}
