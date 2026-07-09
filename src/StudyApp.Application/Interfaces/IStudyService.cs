using StudyApp.Application.DTOs;

namespace StudyApp.Application.Interfaces;

public interface IStudyService
{
    // Tasks
    Task<IReadOnlyList<StudyTaskDto>> GetAllTasksAsync();
    Task<StudyTaskDto?> GetTaskByIdAsync(int id);
    Task<StudyTaskDto> CreateTaskAsync(CreateStudyTaskDto dto);
    Task UpdateTaskAsync(int id, StudyTaskDto dto);
    Task DeleteTaskAsync(int id);

    // Classes
    Task<IReadOnlyList<ClassEventDto>> GetAllClassesAsync();
    Task<ClassEventDto?> GetClassByIdAsync(int id);
    Task<ClassEventDto> CreateClassAsync(CreateClassEventDto dto);
    Task UpdateClassAsync(int id, ClassEventDto dto);
    Task DeleteClassAsync(int id);

    // Finance Transactions
    Task<IReadOnlyList<FinanceTransactionDto>> GetAllTransactionsAsync();
    Task<FinanceTransactionDto?> GetTransactionByIdAsync(int id);
    Task<FinanceTransactionDto> CreateTransactionAsync(CreateFinanceTransactionDto dto);
    Task UpdateTransactionAsync(int id, FinanceTransactionDto dto);
    Task DeleteTransactionAsync(int id);

    // Study Notes
    Task<IReadOnlyList<StudyNoteDto>> GetAllNotesAsync();
    Task<StudyNoteDto?> GetNoteByIdAsync(int id);
    Task<StudyNoteDto> CreateNoteAsync(CreateStudyNoteDto dto);
    Task UpdateNoteAsync(int id, StudyNoteDto dto);
    Task DeleteNoteAsync(int id);

    // Course Grades
    Task<IReadOnlyList<CourseGradeDto>> GetAllGradesAsync();
    Task<CourseGradeDto?> GetGradeByIdAsync(int id);
    Task<CourseGradeDto> CreateGradeAsync(CreateCourseGradeDto dto);
    Task UpdateGradeAsync(int id, CourseGradeDto dto);
    Task DeleteGradeAsync(int id);

    // Study Resources (Resource Vault)
    Task<IReadOnlyList<StudyResourceDto>> GetAllResourcesAsync();
    Task<StudyResourceDto?> GetResourceByIdAsync(int id);
    Task<StudyResourceDto> CreateResourceAsync(CreateStudyResourceDto dto);
    Task UpdateResourceAsync(int id, StudyResourceDto dto);
    Task DeleteResourceAsync(int id);

    // Subjects
    Task<IReadOnlyList<SubjectDto>> GetAllSubjectsAsync();
    Task<SubjectDto?> GetSubjectByIdAsync(int id);
    Task<SubjectDto> CreateSubjectAsync(CreateSubjectDto dto);
    Task UpdateSubjectAsync(int id, SubjectDto dto);
    Task DeleteSubjectAsync(int id);

    // Exams
    Task<IReadOnlyList<ExamDto>> GetAllExamsAsync();
    Task<ExamDto?> GetExamByIdAsync(int id);
    Task<ExamDto> CreateExamAsync(CreateExamDto dto);
    Task UpdateExamAsync(int id, ExamDto dto);
    Task DeleteExamAsync(int id);
}
