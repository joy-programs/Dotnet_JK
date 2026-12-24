#:property PublishAot = false
using System;

class LINQ_Script
{
    static void Main(string[] args)
    {
        var studentService = new StudentService();
        //Query - 1 - Filter
        // Goal: Find all CS Students
        StudentService.FilterData();
    }
}

public class StudentService
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        };
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }


    public List<Student> FilterData()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();
        //q 7: var paginated = [.. students.OrderByDescending(students => students.GPA) // Those two dots (spread operator) at the start  removes the need of .ToList(). 
        //                         .Skip(1)
        //                         .Take(2)];
        //q 8: var result = students.FirstOrDefault<Student>(s => s.Department == "CIVIL");

        //q 9: var result = students.SingleOrDefault(s => s.Id == 2);  // Throws an exception if more than one student has Id ==2
        //q 10: var hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
        //q 10: var isAllAreAdults = students.All(s => s.Age >= 18);   // true
        //q 11: var BasicAggregations = (
        //                              students.Count(s => s.Department == "CS"),
        //                              students.Average(s => s.GPA),
        //                              students.Max(s => s.GPA)
        //                              )

        //public (int totalCsStudents, double averageGpa, double highestGpa) BasicAggrigations()
        //{
        //    int csCount = students.Count(s => s.Department == "CS");
        //    double avgGpa = students.Average(s => s.GPA);
        //    double highestGpa = students.Max(s => s.GPA);

        //    return (csCount, avgGpa, highestGpa);
        //}   
        //q 12: var removeDuplicates = [.. students.Select(s => s.Department).Distinct()];
        // Or in modern .NET:               DistinctBy(s => s.Department);
        //q 13: var grouped_data = [.. students.GroupBy(s => s.Department)
        //                   .Select(group => new StudentGroupingData(
        //                        group.Key,
        //                        group.Count(),
        //                        Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
        //                   ))];

        // OR

        //global declaration
        //public record StudentGroupingData(string Department, int StudentCount, decimal AverageGPA);
        //public List<StudentGroupingData> GroupingData()
        //{
        //    return [.. students.GroupBy(s => s.Department)
        //                        .Select(group => new StudentGroupingData(
        //                            group.Key,
        //                            group.Count(),
        //                            Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
        //                        ))];
        //}

        // ---

        //global declaration
        // public record StudentCourse(string StudentName, string CourseName);

        //Method
        //public List<StudentCourse> InnerJoin()
        //{
        //    return students.Join(
        //            enrollments,
        //            student => student.Id,
        //            enrollment => enrollment.StudentId,
        //            (student, enrollment) => new
        //            {
        //                student.Name,
        //                enrollment.CourseName
        //            }).ToList();
        //}

        //public List<string> FlattingNestedCollections()
        //{
        //    var studentSkills = new List<(string Name, List<string> Skills)>
        //    {
        //        ("Aarav", new() { "C#", "SQL" }),
        //        ("Priya", new() { "Python", "C#", "Docker" })
        //    };

        //    // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
        //    return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
        //}
    }
}