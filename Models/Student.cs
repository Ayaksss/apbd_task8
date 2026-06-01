using System.ComponentModel.DataAnnotations;

namespace apbd_task8.Models;

public class Student
{
    [Key]
    public int StudentId { get; set; }
    public string IndexNumber { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly EnrollmentDate { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = null!;
    public ICollection<Submission> Submissions { get; set; } = null!;
}
