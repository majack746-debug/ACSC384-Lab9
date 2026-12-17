using ContosoUniversity.Models;

namespace ContosoUniversity.Data;

public static class DbInitializer
{
    public static void Initialize(SchoolContext context)
    {
        context.Database.EnsureCreated();

        if (context.Students.Any())
            return;

        using var transaction = context.Database.BeginTransaction();

        Student MakeStudent(string first, string last, int year) => new()
        {
            FirstMidName = first,
            LastName = last,
            EnrollmentDate = new DateTime(year, 9, 1)
        };

        var students = new Student[]
        {
            MakeStudent("Carson", "Alexander", 2005),
            MakeStudent("Meredith", "Alonso", 2002),
            MakeStudent("Arturo", "Anand", 2003),
            MakeStudent("Gytis", "Barzdukas", 2002),
            MakeStudent("Yan", "Li", 2002),
            MakeStudent("Peggy", "Justice", 2001),
            MakeStudent("Laura", "Norman", 2003),
            MakeStudent("Nino", "Olivetto", 2005)
        };

        context.Students.AddRange(students);
        context.SaveChanges();

        var courses = new Course[]
        {
            new() { CourseID = 1050, Title = "Chemistry", Credits = 3 },
            new() { CourseID = 4022, Title = "Microeconomics", Credits = 3 },
            new() { CourseID = 4041, Title = "Macroeconomics", Credits = 3 },
            new() { CourseID = 1045, Title = "Calculus", Credits = 4 },
            new() { CourseID = 3141, Title = "Trigonometry", Credits = 4 },
            new() { CourseID = 2021, Title = "Composition", Credits = 3 },
            new() { CourseID = 2042, Title = "Literature", Credits = 4 }
        };

        context.Courses.AddRange(courses);
        context.SaveChanges();

        Enrollment Enroll(int student, int course, Grade? grade) => new()
        {
            StudentID = students[student].ID,
            CourseID = course,
            Grade = grade
        };

        var enrollments = new Enrollment[]
        {
            Enroll(0, 1050, Grade.A),
            Enroll(0, 4022, Grade.C),
            Enroll(0, 4041, Grade.B),
            Enroll(1, 1045, Grade.B),
            Enroll(1, 3141, Grade.F),
            Enroll(1, 2021, Grade.F),
            Enroll(2, 1050, null),
            Enroll(3, 1050, null),
            Enroll(3, 4022, Grade.F),
            Enroll(4, 4041, Grade.C),
            Enroll(5, 1045, null),
            Enroll(6, 3141, Grade.A)
        };

        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();
        transaction.Commit();
    }
}