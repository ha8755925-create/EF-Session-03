using LearningPlatform.Data;
using LearningPlatform.Entities;
using LearningPlatform.Enums;
using Microsoft.EntityFrameworkCore;

namespace LearningPlatform;

public class Program
{
    #region Main

    //public static void Main()
    //{
    //    try
    //    {
    //        Header("SEED (students + enrollments)");
    //        SeedStudentsAndEnrollments();

    //        Header("CREATE");
    //        AddInstructor("Mona Adel", "mona@learn.com", "Cloud trainer");
    //        int newCourseId = AddCourse("Clean Architecture", "Layers and boundaries", 1000m, CourseLevel.Advanced, instructorId: 1, categoryId: 5);
    //        AddCourse("Ghost Course", null, 100m, CourseLevel.Beginner, instructorId: 999, categoryId: 5);
    //        AddStudents();
    //        EnrollStudent(5, 3);
    //        EnrollStudent(1, 1);
    //        EnrollStudent(2, 5);
    //        EnrollStudent(999, 1);

    //        Header("READ");
    //        FindCourse(1);
    //        FindCourse("EF Core Deep Dive");
    //        FindCourse(999);
    //        FindCourse("No Such Title");
    //        FilterCourses(500m, 1000m);
    //        PrintSubCategories(1);
    //        PrintTopLevelCategories();
    //        PrintRoster(1);

    //        Header("UPDATE");
    //        ChangePrice(2, 650m);
    //        UpdateProgress(1, 1, 85);
    //        UpdateProgress(2, 1, 100);
    //        UpdateProgress(1, 1, 150);
    //        PublishCourse(newCourseId);

    //        Header("DELETE");
    //        Unenroll(3, 4);
    //        Unenroll(3, 4);
    //        DeleteCategoryUnsafe(1);
    //        DeleteCategorySafe(1);
    //        DeleteCategorySafe(7);
    //        DeleteCourse(1);

    //        Header("BULK");
    //        BulkRaisePrice(CourseLevel.Beginner);
    //        BulkDeleteDropped();
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine($"Unexpected error: {ex.Message}");
    //    }
    //}

    //static void Header(string title) => Console.WriteLine($"\n{title} ");

    #endregion


    #region 1-Seeding

    //static void SeedStudentsAndEnrollments()
    //{
    //    using var context = new AppDbContext();

    //    if (!context.Students.Any())
    //    {
    //        context.Students.AddRange(
    //            new Student { FullName = "Ali Mostafa", Email = "ali@mail.com", DateOfBirth = new DateTime(2000, 5, 12) },
    //            new Student { FullName = "Nour Ahmed", Email = "nour@mail.com", DateOfBirth = new DateTime(1999, 8, 3) },
    //            new Student { FullName = "Hana Said", Email = "hana@mail.com", DateOfBirth = new DateTime(2001, 1, 25) },
    //            new Student { FullName = "Youssef Adel", Email = "youssef@mail.com", DateOfBirth = new DateTime(1998, 11, 9) },
    //            new Student { FullName = "Mariam Samy", Email = "mariam@mail.com", DateOfBirth = new DateTime(2002, 4, 17) });
    //        context.SaveChanges();
    //        Console.WriteLine("Seeded 5 students.");
    //    }

    //    if (!context.Enrollments.Any())
    //    {
    //        var s = context.Students.OrderBy(x => x.Id).Take(5).ToList();
    //        if (s.Count < 5) return;

    //        var date = new DateTime(2024, 4, 1);
    //        context.Enrollments.AddRange(
    //            new Enrollment { StudentId = s[0].Id, CourseId = 1, EnrolledAt = date, ProgressPercentage = 40, Status = EnrollmentStatus.Active },
    //            new Enrollment { StudentId = s[0].Id, CourseId = 2, EnrolledAt = date, ProgressPercentage = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.5m },
    //            new Enrollment { StudentId = s[1].Id, CourseId = 1, EnrolledAt = date, ProgressPercentage = 70, Status = EnrollmentStatus.Active },
    //            new Enrollment { StudentId = s[1].Id, CourseId = 3, EnrolledAt = date, ProgressPercentage = 20, Status = EnrollmentStatus.Dropped },
    //            new Enrollment { StudentId = s[2].Id, CourseId = 2, EnrolledAt = date, ProgressPercentage = 100, Status = EnrollmentStatus.Completed, FinalGrade = 85m },
    //            new Enrollment { StudentId = s[2].Id, CourseId = 4, EnrolledAt = date, ProgressPercentage = 10, Status = EnrollmentStatus.Active },
    //            new Enrollment { StudentId = s[3].Id, CourseId = 3, EnrolledAt = date, ProgressPercentage = 5, Status = EnrollmentStatus.Dropped },
    //            new Enrollment { StudentId = s[4].Id, CourseId = 1, EnrolledAt = date, ProgressPercentage = 100, Status = EnrollmentStatus.Completed, FinalGrade = 78m });
    //        context.SaveChanges();
    //        Console.WriteLine("Seeded 8 enrollments.");
    //    }
    //}

    #endregion


    #region 2-Create

    //static int AddInstructor(string fullName, string email, string? bio)
    //{
    //    using var context = new AppDbContext();
    //    var instructor = new Instructor { FullName = fullName, Email = email, Bio = bio, JoinedAt = DateTime.Now };
    //    context.Instructors.Add(instructor);
    //    context.SaveChanges();
    //    Console.WriteLine($"Instructor added. Generated Id = {instructor.Id}");
    //    return instructor.Id;
    //}

    //static int AddCourse(string title, string? description, decimal price, CourseLevel level, int instructorId, int categoryId)
    //{
    //    using var context = new AppDbContext();

    //    if (string.IsNullOrWhiteSpace(title) || price < 0)
    //    {
    //        Console.WriteLine("Invalid course data (title is empty or price is negative).");
    //        return 0;
    //    }

    //    if (!context.Instructors.Any(i => i.Id == instructorId))
    //    {
    //        Console.WriteLine($"Instructor {instructorId} does not exist.");
    //        return 0;
    //    }

    //    if (!context.Categories.Any(c => c.Id == categoryId))
    //    {
    //        Console.WriteLine($"Category {categoryId} does not exist.");
    //        return 0;
    //    }

    //    var course = new Course
    //    {
    //        Title = title,
    //        Description = description,
    //        Price = price,
    //        Level = level,
    //        IsPublished = false,
    //        PublishedAt = null,
    //        InstructorId = instructorId,
    //        CategoryId = categoryId
    //    };

    //    context.Courses.Add(course);
    //    context.SaveChanges();
    //    Console.WriteLine($"Course added. Generated Id = {course.Id}");
    //    return course.Id;
    //}

    //static void AddStudents()
    //{
    //    using var context = new AppDbContext();
    //    var students = new List<Student>
    //    {
    //        new() { FullName = "Khaled Samir", Email = "khaled@mail.com", DateOfBirth = new DateTime(2000, 2, 2) },
    //        new() { FullName = "Laila Fathy",  Email = "laila@mail.com",  DateOfBirth = new DateTime(2001, 3, 3) },
    //        new() { FullName = "Tarek Nabil",  Email = "tarek@mail.com",  DateOfBirth = new DateTime(1999, 4, 4) }
    //    };

    //    context.Students.AddRange(students);
    //    context.SaveChanges();
    //    Console.WriteLine("Students added. Ids: " + string.Join(", ", students.Select(s => s.Id)));
    //}

    //static void EnrollStudent(int studentId, int courseId)
    //{
    //    using var context = new AppDbContext();

    //    var student = context.Students.Find(studentId);
    //    if (student is null) { Console.WriteLine($"Refused: student {studentId} not found."); return; }

    //    var course = context.Courses.Find(courseId);
    //    if (course is null) { Console.WriteLine($"Refused: course {courseId} not found."); return; }

    //    if (!course.IsPublished)
    //    {
    //        Console.WriteLine($"Refused: '{course.Title}' is not published yet.");
    //        return;
    //    }

    //    if (context.Enrollments.Find(studentId, courseId) is not null)
    //    {
    //        Console.WriteLine($"Refused: {student.FullName} is already enrolled in '{course.Title}'.");
    //        return;
    //    }

    //    context.Enrollments.Add(new Enrollment
    //    {
    //        StudentId = studentId,
    //        CourseId = courseId,
    //        EnrolledAt = DateTime.Now,
    //        ProgressPercentage = 0,
    //        Status = EnrollmentStatus.Active
    //    });

    //    context.SaveChanges();
    //    Console.WriteLine($"{student.FullName} enrolled in '{course.Title}'.");
    //}

    #endregion


    #region 3-Read

    //static void FindCourse(int id)
    //{
    //    using var context = new AppDbContext();
    //    var course = context.Courses.Find(id);
    //    Console.WriteLine(course is null ? $"Course with Id {id} not found." : $"Found by Id: {course.Title}");
    //}

    //static void FindCourse(string title)
    //{
    //    using var context = new AppDbContext();
    //    var course = context.Courses.FirstOrDefault(c => c.Title == title);
    //    Console.WriteLine(course is null ? $"Course '{title}' not found." : $"Found by title: {course.Title} (Id {course.Id})");
    //}

    //static void FilterCourses(decimal min, decimal max)
    //{
    //    using var context = new AppDbContext();
    //    var courses = context.Courses
    //        .Where(c => c.Price >= min && c.Price <= max)
    //        .OrderByDescending(c => c.Price)
    //        .Select(c => new { c.Title, c.Level, c.Price })
    //        .ToList();

    //    Console.WriteLine($"Courses priced {min} - {max}:");
    //    foreach (var c in courses)
    //        Console.WriteLine($"  {c.Title} | {c.Level} | {c.Price:F2}");
    //}

    //static void PrintSubCategories(int parentId)
    //{
    //    using var context = new AppDbContext();
    //    var parent = context.Categories.Find(parentId);
    //    if (parent is null) { Console.WriteLine($"Category {parentId} not found."); return; }

    //    var subs = context.Categories.Where(c => c.ParentCategoryId == parentId).ToList();
    //    Console.WriteLine($"Sub-categories of '{parent.Name}':");
    //    if (subs.Count == 0) Console.WriteLine("  (none)");
    //    foreach (var c in subs) Console.WriteLine($"  {c.Id}: {c.Name}");
    //}

    //static void PrintTopLevelCategories()
    //{
    //    using var context = new AppDbContext();
    //    var top = context.Categories.Where(c => c.ParentCategoryId == null).ToList();
    //    Console.WriteLine("Top-level categories:");
    //    foreach (var c in top) Console.WriteLine($"  {c.Id}: {c.Name}");
    //}

    //static void PrintRoster(int courseId)
    //{
    //    using var context = new AppDbContext();
    //    var course = context.Courses.Find(courseId);
    //    if (course is null) { Console.WriteLine($"Course {courseId} not found."); return; }

    //    var studentIds = context.Enrollments
    //        .Where(e => e.CourseId == courseId)
    //        .Select(e => e.StudentId)
    //        .ToList();

    //    var names = context.Students
    //        .Where(s => studentIds.Contains(s.Id))
    //        .Select(s => s.FullName)
    //        .ToList();

    //    Console.WriteLine($"'{course.Title}' has {studentIds.Count} enrolled student(s):");
    //    foreach (var n in names) Console.WriteLine($"  {n}");
    //}

    #endregion


    #region 4-Update

    //static void ChangePrice(int courseId, decimal newPrice)
    //{
    //    using var context = new AppDbContext();
    //    if (newPrice < 0) { Console.WriteLine("Price cannot be negative."); return; }

    //    var course = context.Courses.Find(courseId);
    //    if (course is null) { Console.WriteLine($"Course {courseId} not found."); return; }

    //    decimal old = course.Price;
    //    course.Price = newPrice;
    //    context.SaveChanges();
    //    Console.WriteLine($"'{course.Title}' price changed {old:F2} -> {newPrice:F2}");
    //}

    //static void UpdateProgress(int studentId, int courseId, int progress)
    //{
    //    using var context = new AppDbContext();
    //    if (progress < 0 || progress > 100)
    //    {
    //        Console.WriteLine($"Refused: progress {progress} must be between 0 and 100.");
    //        return;
    //    }

    //    var enrollment = context.Enrollments.Find(studentId, courseId);
    //    if (enrollment is null) { Console.WriteLine("Enrollment not found."); return; }

    //    enrollment.ProgressPercentage = progress;
    //    if (progress == 100) enrollment.Status = EnrollmentStatus.Completed;
    //    context.SaveChanges();
    //    Console.WriteLine($"Progress updated to {progress}% (status: {enrollment.Status}).");
    //}

    //static void PublishCourse(int courseId)
    //{
    //    using var context = new AppDbContext();
    //    var course = context.Courses.Find(courseId);
    //    if (course is null) { Console.WriteLine($"Course {courseId} not found."); return; }
    //    if (course.IsPublished) { Console.WriteLine($"'{course.Title}' is already published."); return; }

    //    course.IsPublished = true;
    //    course.PublishedAt = DateTime.Now;
    //    context.SaveChanges();
    //    Console.WriteLine($"'{course.Title}' published on {course.PublishedAt:yyyy-MM-dd}.");
    //}

    #endregion


    #region  5-Delete

    //static void Unenroll(int studentId, int courseId)
    //{
    //    using var context = new AppDbContext();
    //    var enrollment = context.Enrollments.Find(studentId, courseId);
    //    if (enrollment is null) { Console.WriteLine("Enrollment not found, nothing to delete."); return; }

    //    context.Enrollments.Remove(enrollment);
    //    context.SaveChanges();
    //    Console.WriteLine($"Student {studentId} unenrolled from course {courseId}.");
    //}

    //static void DeleteCategoryUnsafe(int id)
    //{
    //    using var context = new AppDbContext();
    //    var category = context.Categories.Find(id);
    //    if (category is null) { Console.WriteLine($"Category {id} not found."); return; }

    //    try
    //    {
    //        context.Categories.Remove(category);
    //        context.SaveChanges();
    //        Console.WriteLine("Category deleted.");
    //    }
    //    catch (DbUpdateException ex)
    //    {
    //        Console.WriteLine("Delete failed: " + (ex.InnerException?.Message ?? ex.Message));
    //    }
    //}

    //static void DeleteCategorySafe(int id)
    //{
    //    using var context = new AppDbContext();
    //    var category = context.Categories.Find(id);
    //    if (category is null) { Console.WriteLine($"Category {id} not found."); return; }

    //    if (context.Categories.Any(c => c.ParentCategoryId == id))
    //    {
    //        Console.WriteLine($"Refused: '{category.Name}' still has sub-categories.");
    //        return;
    //    }

    //    if (context.Courses.Any(c => c.CategoryId == id))
    //    {
    //        Console.WriteLine($"Refused: '{category.Name}' still has courses.");
    //        return;
    //    }

    //    context.Categories.Remove(category);
    //    context.SaveChanges();
    //    Console.WriteLine($"Category '{category.Name}' deleted.");
    //}

    //static void DeleteCourse(int courseId)
    //{
    //    using var context = new AppDbContext();
    //    var course = context.Courses.Find(courseId);
    //    if (course is null) { Console.WriteLine($"Course {courseId} not found."); return; }

    //    int before = context.Enrollments.Count(e => e.CourseId == courseId);
    //    Console.WriteLine($"Enrollments before delete: {before}");

    //    context.Courses.Remove(course);
    //    context.SaveChanges();

    //    // The enrollments were removed because Enrollment -> Course is a REQUIRED relationship
    //    // (CourseId is a non-nullable part of the key), and for required relationships EF Core's
    //    // default (and our explicit OnDelete(Cascade)) is cascade delete: the database deletes
    //    // the child rows automatically when the parent course row is deleted.
    //    int after = context.Enrollments.Count(e => e.CourseId == courseId);
    //    Console.WriteLine($"Enrollments after delete: {after}");
    //}

    #endregion


    #region 6- Bulk Operations

    //static void BulkRaisePrice(CourseLevel level)
    //{
    //    using var context = new AppDbContext();
    //    int rows = context.Courses
    //        .Where(c => c.IsPublished && c.Level == level)
    //        .ExecuteUpdate(s => s.SetProperty(c => c.Price, c => c.Price * 1.10m));
    //    Console.WriteLine($"Bulk price raise (+10%) for published {level} courses: {rows} row(s) affected.");
    //}

    //static void BulkDeleteDropped()
    //{
    //    using var context = new AppDbContext();
    //    int rows = context.Enrollments
    //        .Where(e => e.Status == EnrollmentStatus.Dropped)
    //        .ExecuteDelete();
    //    Console.WriteLine($"Bulk delete of Dropped enrollments: {rows} row(s) affected.");
    //}

    #endregion
}
