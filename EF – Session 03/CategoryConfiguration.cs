using LearningPlatform.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace LearningPlatform.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);

        builder.HasOne(c => c.Parent)
               .WithMany(c => c.SubCategories)
               .HasForeignKey(c => c.ParentCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Courses)
               .WithOne(c => c.Category)
               .HasForeignKey(c => c.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Category { Id = 1, Name = "Programming", Description = "All programming topics", ParentCategoryId = null },
            new Category { Id = 2, Name = "Design", Description = null, ParentCategoryId = null },
            new Category { Id = 3, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
            new Category { Id = 4, Name = "Frontend", Description = "Client-side development", ParentCategoryId = 1 },
            new Category { Id = 5, Name = "ASP.NET", Description = "ASP.NET Core", ParentCategoryId = 3 },
            new Category { Id = 6, Name = "UI/UX", Description = null, ParentCategoryId = 2 },
            new Category { Id = 7, Name = "Data Science", Description = "Empty category for the delete demo", ParentCategoryId = null }
        );
    }
}
