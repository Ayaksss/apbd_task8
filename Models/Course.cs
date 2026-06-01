using System.ComponentModel.DataAnnotations;

namespace apbd_task8.Models;

public class Course
{
    [Key]
    public int CourseId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Credits { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Assignment> Assignments { get; set; } = null!;
    public ICollection<Enrollment> Enrollments { get; set; } = null!;
}
