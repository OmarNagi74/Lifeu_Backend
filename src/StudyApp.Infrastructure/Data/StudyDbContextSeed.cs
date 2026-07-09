using Microsoft.EntityFrameworkCore;
using StudyApp.Domain.Entities;
using StudyApp.Infrastructure.Security;

namespace StudyApp.Infrastructure.Data;

public static class StudyDbContextSeed
{
    public static async Task SeedAsync(StudyDbContext context)
    {
        try
        {
            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync();
            }
            else
            {
                await context.Database.EnsureCreatedAsync();
            }

            int studentUserId = 1;

            // Seed Users first
            if (!await context.Users.AnyAsync())
            {
                var hasher = new PasswordHasher();
                var student = new ApplicationUser
                {
                    Username = "student",
                    Email = "student@example.com",
                    PasswordHash = hasher.HashPassword("Student123!"),
                    Role = "User"
                };
                var admin = new ApplicationUser
                {
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = hasher.HashPassword("Admin123!"),
                    Role = "Admin"
                };

                context.Users.AddRange(student, admin);
                await context.SaveChangesAsync();

                studentUserId = student.Id;
            }
            else
            {
                var student = await context.Users.FirstOrDefaultAsync(u => u.Username == "student");
                if (student != null)
                {
                    studentUserId = student.Id;
                }
            }

            // Seed Tasks
            if (!await context.Tasks.AnyAsync())
            {
                context.Tasks.AddRange(
                    new StudyTask { Title = "Finish Calculus Assignment 4", Priority = "High", Category = "Math", DueDate = "In 2 days", UserId = studentUserId },
                    new StudyTask { Title = "Review Biology Chapter 12 Notes", Priority = "Medium", Category = "Biology", DueDate = "In 4 days", UserId = studentUserId },
                    new StudyTask { Title = "Draft Introduction for History Essay", Priority = "Medium", Category = "History", DueDate = "Next week", UserId = studentUserId },
                    new StudyTask { Title = "Read chapters 4-6 in Textbook", Priority = "Done", IsCompleted = true, Category = "Literature", DueDate = "Completed", UserId = studentUserId }
                );
            }

            // Seed Classes
            if (!await context.Classes.AnyAsync())
            {
                context.Classes.AddRange(
                    new ClassEvent { Name = "Calculus 101", TimeRange = "09:00 AM - 10:30 AM", DayOfWeek = "Mon", Type = "Lecture", UserId = studentUserId },
                    new ClassEvent { Name = "Biology Lab", TimeRange = "09:00 AM - 11:00 AM", DayOfWeek = "Wed", Type = "Lab", UserId = studentUserId },
                    new ClassEvent { Name = "History Seminar", TimeRange = "11:00 AM - 12:30 PM", DayOfWeek = "Tue", Type = "Seminar", UserId = studentUserId }
                );
            }

            // Seed Transactions
            if (!await context.Transactions.AnyAsync())
            {
                context.Transactions.AddRange(
                    new FinanceTransaction { Title = "Used Calculus Textbook", Amount = -45.50, Category = "Books", DateText = "Yesterday", UserId = studentUserId },
                    new FinanceTransaction { Title = "Cafeteria Meal Plan", Amount = -12.00, Category = "Food", DateText = "Today", UserId = studentUserId },
                    new FinanceTransaction { Title = "Part-time Tutor Stipend", Amount = 150.00, Category = "Income", DateText = "2 days ago", UserId = studentUserId }
                );
            }

            // Seed Study Notes
            if (!await context.Notes.AnyAsync())
            {
                context.Notes.AddRange(
                    new StudyNote { Title = "Photosynthesis Overview", Content = "Chlorophyll absorbs red and blue light. Light reactions occur in the thylakoid membranes, while the Calvin cycle occurs in the stroma...", CourseName = "Biology", DateCreated = "Jun 20, 2026", UserId = studentUserId },
                    new StudyNote { Title = "Fundamental Theorem of Calculus", Content = "The fundamental theorem of calculus establishes a connection between differentiation and integration, allowing evaluation of definite integrals easily...", CourseName = "Calculus", DateCreated = "Jun 22, 2026", UserId = studentUserId }
                );
            }

            // Seed Course Grades
            if (!await context.Grades.AnyAsync())
            {
                context.Grades.AddRange(
                    new CourseGrade { CourseName = "Calculus I", GradeLetter = "A", CreditHours = 4, Term = "Fall 2025", UserId = studentUserId },
                    new CourseGrade { CourseName = "General Chemistry", GradeLetter = "A-", CreditHours = 4, Term = "Winter 2026", UserId = studentUserId },
                    new CourseGrade { CourseName = "US History to 1865", GradeLetter = "B+", CreditHours = 3, Term = "Fall 2025", UserId = studentUserId }
                );
            }

            // Seed Study Resources
            if (!await context.Resources.AnyAsync())
            {
                context.Resources.AddRange(
                    new StudyResource { Title = "OpenStax Calculus Volume 1 Textbook", Url = "https://openstax.org/details/books/calculus-volume-1", Category = "Textbooks", Notes = "Free, peer-reviewed textbook covering single-variable calculus functions, limits, derivatives, and integration.", CourseName = "Calculus", DateAdded = "Jun 12, 2026", UserId = studentUserId },
                    new StudyResource { Title = "MIT OpenCourseWare Single Variable Calculus", Url = "https://ocw.mit.edu/courses/18-01sc-single-variable-calculus-fall-2010/", Category = "Study Materials", Notes = "Excellent video lectures, recitation guides, and problem sets with solutions. Highly recommended for exam prep.", CourseName = "Calculus", DateAdded = "Jun 14, 2026", UserId = studentUserId },
                    new StudyResource { Title = "The Calvin Cycle: Light-Independent Reactions Review", Url = "https://www.ncbi.nlm.nih.gov/books/NBK21162/", Category = "Academic Articles", Notes = "Detailed biochemistry explanation of carbon fixation, reduction, and regeneration phases.", CourseName = "Biology", DateAdded = "Jun 15, 2026", UserId = studentUserId }
                );
            }

            // Seed Subjects
            if (!await context.Set<Subject>().AnyAsync())
            {
                context.Set<Subject>().AddRange(
                    new Subject { Name = "Calculus", Code = "MATH101", Color = "#FF7043", UserId = studentUserId },
                    new Subject { Name = "Biology", Code = "BIO201", Color = "#29B6F6", UserId = studentUserId },
                    new Subject { Name = "History", Code = "HIST110", Color = "#9CCC65", UserId = studentUserId }
                );
            }

            // Seed Exams
            if (!await context.Set<Exam>().AnyAsync())
            {
                context.Set<Exam>().AddRange(
                    new Exam { Title = "Calculus Midterm", ExamDate = DateTime.UtcNow.AddDays(10), Location = "Building A - Room 101", SubjectId = 1, Notes = "Covers chapters 1-6", UserId = studentUserId },
                    new Exam { Title = "Biology Lab Final", ExamDate = DateTime.UtcNow.AddDays(20), Location = "Lab 3", SubjectId = 2, Notes = "Practical exam", UserId = studentUserId }
                );
            }

            await context.SaveChangesAsync();
        }
        catch (Exception)
        {
            // Seed error logging can be placed here
        }
    }
}
