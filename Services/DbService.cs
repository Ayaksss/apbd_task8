using Microsoft.EntityFrameworkCore;
using apbd_task8.Data;
using apbd_task8.DTOs;
using apbd_task8.Exceptions;
using apbd_task8.Models;

namespace apbd_task8.Services;

public class DbService : IDbService
{
    private readonly DatabaseContext _context;

    public DbService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CourseDto>> GetCoursesAsync(bool activeOnly)
    {
        return await _context.Courses
            .AsNoTracking()
            .Where(c => !activeOnly || c.IsActive)
            .Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Code = c.Code,
                Name = c.Name,
                Credits = c.Credits,
                AssignmentCount = c.Assignments.Count()
            }).ToListAsync();
    }

    public async Task<IEnumerable<AssignmentDto>> GetCourseAssignmentsAsync(int courseId, bool publishedOnly)
    {
        var courseExists = await _context.Courses.AsNoTracking().AnyAsync(c => c.CourseId == courseId);
        if (!courseExists)
            throw new NotFoundException("Course not found.");

        return await _context.Assignments
            .AsNoTracking()
            .Where(a => a.CourseId == courseId && (!publishedOnly || a.IsPublished))
            .Select(a => new AssignmentDto
            {
                AssignmentId = a.AssignmentId,
                Title = a.Title,
                DueDate = a.DueDate,
                MaxPoints = a.MaxPoints,
                IsPublished = a.IsPublished,
                SubmissionCount = a.Submissions.Count()
            }).ToListAsync();
    }

    public async Task<StudentDashboardDto> GetStudentDashboardAsync(int studentId)
    {
        var result = await _context.Students
            .AsNoTracking()
            .Include(s => s.Enrollments).ThenInclude(e => e.Course)
            .Include(s => s.Submissions).ThenInclude(s => s.Assignment)
            .Select(s => new StudentDashboardDto
            {
                StudentId = s.StudentId,
                IndexNumber = s.IndexNumber,
                FullName = s.FirstName + " " + s.LastName,
                IsActive = s.IsActive,
                Enrollments = s.Enrollments.Select(e => new EnrollmentDto
                {
                    EnrollmentId = e.EnrollmentId,
                    CourseId = e.CourseId,
                    CourseName = e.Course.Name,
                    Status = e.Status
                }).ToList(),
                Submissions = s.Submissions.Select(sub => new SubmissionSummaryDto
                {
                    SubmissionId = sub.SubmissionId,
                    AssignmentId = sub.AssignmentId,
                    AssignmentTitle = sub.Assignment.Title,
                    Status = sub.Status,
                    Score = sub.Score
                }).ToList()
            }).FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (result is null)
            throw new NotFoundException("Student not found.");

        return result;
    }

    public async Task<int> CreateSubmissionAsync(CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
            throw new ArgumentException("RepositoryUrl must start with https://");

        var student = await _context.Students.FindAsync(dto.StudentId);
        if (student is null)
            throw new NotFoundException("Student not found.");

        if (!student.IsActive)
            throw new ArgumentException("Student is not active.");

        var assignment = await _context.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);

        if (assignment is null)
            throw new NotFoundException("Assignment not found.");

        if (!assignment.IsPublished)
            throw new ArgumentException("Assignment is not published.");

        var enrolled = await _context.Enrollments.AnyAsync(e =>
            e.StudentId == dto.StudentId &&
            e.CourseId == assignment.CourseId &&
            (e.Status == "Active" || e.Status == "Completed"));

        if (!enrolled)
            throw new ArgumentException("Student is not enrolled in the course.");

        var duplicate = await _context.Submissions.AnyAsync(s =>
            s.AssignmentId == dto.AssignmentId && s.StudentId == dto.StudentId);

        if (duplicate)
            throw new InvalidOperationException("Student already submitted this assignment.");

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            SubmittedAt = now,
            Status = assignment.DueDate < now ? "Late" : "Submitted"
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();
        return submission.SubmissionId;
    }

    public async Task GradeSubmissionAsync(int submissionId, GradeSubmissionDto dto)
    {
        var submission = await _context.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

        if (submission is null)
            throw new NotFoundException("Submission not found.");

        if (dto.Score < 0)
            throw new ArgumentException("Score cannot be negative.");

        if (dto.Score > submission.Assignment.MaxPoints)
            throw new ArgumentException($"Score cannot exceed {submission.Assignment.MaxPoints}.");

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _context.SaveChangesAsync();
    }

    public async Task DeleteSubmissionAsync(int submissionId)
    {
        var submission = await _context.Submissions.FindAsync(submissionId);

        if (submission is null)
            throw new NotFoundException("Submission not found.");

        if (submission.Status == "Graded")
            throw new InvalidOperationException("Cannot delete a graded submission.");

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
    }
}
