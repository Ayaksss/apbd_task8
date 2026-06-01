using apbd_task8.DTOs;

namespace apbd_task8.Services;

public interface IDbService
{
    Task<IEnumerable<CourseDto>> GetCoursesAsync(bool activeOnly);
    Task<IEnumerable<AssignmentDto>> GetCourseAssignmentsAsync(int courseId, bool publishedOnly);
    Task<StudentDashboardDto> GetStudentDashboardAsync(int studentId);
    Task<int> CreateSubmissionAsync(CreateSubmissionDto dto);
    Task GradeSubmissionAsync(int submissionId, GradeSubmissionDto dto);
    Task DeleteSubmissionAsync(int submissionId);
}
