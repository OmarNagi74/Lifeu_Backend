using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;
using StudyApp.Domain.Entities;
using StudyApp.Domain.Interfaces;

namespace StudyApp.Application.Services;

public class StudyService : IStudyService
{
    private readonly IGenericRepository<StudyTask> _taskRepo;
    private readonly IGenericRepository<ClassEvent> _classRepo;
    private readonly IGenericRepository<FinanceTransaction> _transactionRepo;
    private readonly IGenericRepository<StudyNote> _noteRepo;
    private readonly IGenericRepository<CourseGrade> _gradeRepo;
    private readonly IGenericRepository<StudyResource> _resourceRepo;
    private readonly IGenericRepository<Subject> _subjectRepo;
    private readonly IGenericRepository<Exam> _examRepo;

    public StudyService(
        IGenericRepository<StudyTask> taskRepo,
        IGenericRepository<ClassEvent> classRepo,
        IGenericRepository<FinanceTransaction> transactionRepo,
        IGenericRepository<StudyNote> noteRepo,
        IGenericRepository<CourseGrade> gradeRepo,
        IGenericRepository<StudyResource> resourceRepo,
        IGenericRepository<Subject> subjectRepo,
        IGenericRepository<Exam> examRepo)
    {
        _taskRepo = taskRepo;
        _classRepo = classRepo;
        _transactionRepo = transactionRepo;
        _noteRepo = noteRepo;
        _gradeRepo = gradeRepo;
        _resourceRepo = resourceRepo;
        _subjectRepo = subjectRepo;
        _examRepo = examRepo;
    }

    #region Tasks Use Cases

    public async Task<IReadOnlyList<StudyTaskDto>> GetAllTasksAsync()
    {
        var tasks = await _taskRepo.GetAllAsync();
        return tasks.Select(t => new StudyTaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Priority = t.Priority,
            IsCompleted = t.IsCompleted,
            Category = t.Category,
            DueDate = t.DueDate
        }).ToList();
    }

    public async Task<StudyTaskDto?> GetTaskByIdAsync(int id)
    {
        var t = await _taskRepo.GetByIdAsync(id);
        if (t == null) return null;
        return new StudyTaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Priority = t.Priority,
            IsCompleted = t.IsCompleted,
            Category = t.Category,
            DueDate = t.DueDate
        };
    }

    public async Task<StudyTaskDto> CreateTaskAsync(CreateStudyTaskDto dto)
    {
        var entity = new StudyTask
        {
            Title = dto.Title,
            Priority = dto.Priority,
            IsCompleted = false,
            Category = dto.Category,
            DueDate = dto.DueDate
        };
        var created = await _taskRepo.AddAsync(entity);
        return new StudyTaskDto
        {
            Id = created.Id,
            Title = created.Title,
            Priority = created.Priority,
            IsCompleted = created.IsCompleted,
            Category = created.Category,
            DueDate = created.DueDate
        };
    }

    public async Task UpdateTaskAsync(int id, StudyTaskDto dto)
    {
        var entity = await _taskRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Task with ID {id} not found.");

        entity.Title = dto.Title;
        entity.Priority = dto.Priority;
        entity.IsCompleted = dto.IsCompleted;
        entity.Category = dto.Category;
        entity.DueDate = dto.DueDate;
        entity.UpdatedAt = DateTime.UtcNow;

        await _taskRepo.UpdateAsync(entity);
    }

    public async Task DeleteTaskAsync(int id)
    {
        var entity = await _taskRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _taskRepo.DeleteAsync(entity);
        }
    }

    #endregion

    #region Classes Use Cases

    public async Task<IReadOnlyList<ClassEventDto>> GetAllClassesAsync()
    {
        var classes = await _classRepo.GetAllAsync();
        return classes.Select(c => new ClassEventDto
        {
            Id = c.Id,
            Name = c.Name,
            TimeRange = c.TimeRange,
            DayOfWeek = c.DayOfWeek,
            Type = c.Type
        }).ToList();
    }

    public async Task<ClassEventDto?> GetClassByIdAsync(int id)
    {
        var c = await _classRepo.GetByIdAsync(id);
        if (c == null) return null;
        return new ClassEventDto
        {
            Id = c.Id,
            Name = c.Name,
            TimeRange = c.TimeRange,
            DayOfWeek = c.DayOfWeek,
            Type = c.Type
        };
    }

    public async Task<ClassEventDto> CreateClassAsync(CreateClassEventDto dto)
    {
        var entity = new ClassEvent
        {
            Name = dto.Name,
            TimeRange = dto.TimeRange,
            DayOfWeek = dto.DayOfWeek,
            Type = dto.Type
        };
        var created = await _classRepo.AddAsync(entity);
        return new ClassEventDto
        {
            Id = created.Id,
            Name = created.Name,
            TimeRange = created.TimeRange,
            DayOfWeek = created.DayOfWeek,
            Type = created.Type
        };
    }

    public async Task UpdateClassAsync(int id, ClassEventDto dto)
    {
        var entity = await _classRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Class event with ID {id} not found.");

        entity.Name = dto.Name;
        entity.TimeRange = dto.TimeRange;
        entity.DayOfWeek = dto.DayOfWeek;
        entity.Type = dto.Type;
        entity.UpdatedAt = DateTime.UtcNow;

        await _classRepo.UpdateAsync(entity);
    }

    public async Task DeleteClassAsync(int id)
    {
        var entity = await _classRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _classRepo.DeleteAsync(entity);
        }
    }

    #endregion

    #region Finance Transactions Use Cases

    public async Task<IReadOnlyList<FinanceTransactionDto>> GetAllTransactionsAsync()
    {
        var transactions = await _transactionRepo.GetAllAsync();
        return transactions.Select(t => new FinanceTransactionDto
        {
            Id = t.Id,
            Title = t.Title,
            Amount = t.Amount,
            Category = t.Category,
            DateText = t.DateText,
            Timestamp = t.Timestamp
        }).ToList();
    }

    public async Task<FinanceTransactionDto?> GetTransactionByIdAsync(int id)
    {
        var t = await _transactionRepo.GetByIdAsync(id);
        if (t == null) return null;
        return new FinanceTransactionDto
        {
            Id = t.Id,
            Title = t.Title,
            Amount = t.Amount,
            Category = t.Category,
            DateText = t.DateText,
            Timestamp = t.Timestamp
        };
    }

    public async Task<FinanceTransactionDto> CreateTransactionAsync(CreateFinanceTransactionDto dto)
    {
        var entity = new FinanceTransaction
        {
            Title = dto.Title,
            Amount = dto.Amount,
            Category = dto.Category,
            DateText = dto.DateText,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };
        var created = await _transactionRepo.AddAsync(entity);
        return new FinanceTransactionDto
        {
            Id = created.Id,
            Title = created.Title,
            Amount = created.Amount,
            Category = created.Category,
            DateText = created.DateText,
            Timestamp = created.Timestamp
        };
    }

    public async Task UpdateTransactionAsync(int id, FinanceTransactionDto dto)
    {
        var entity = await _transactionRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Transaction with ID {id} not found.");

        entity.Title = dto.Title;
        entity.Amount = dto.Amount;
        entity.Category = dto.Category;
        entity.DateText = dto.DateText;
        entity.UpdatedAt = DateTime.UtcNow;

        await _transactionRepo.UpdateAsync(entity);
    }

    public async Task DeleteTransactionAsync(int id)
    {
        var entity = await _transactionRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _transactionRepo.DeleteAsync(entity);
        }
    }

    #endregion

    #region Study Notes Use Cases

    public async Task<IReadOnlyList<StudyNoteDto>> GetAllNotesAsync()
    {
        var notes = await _noteRepo.GetAllAsync();
        return notes.Select(n => new StudyNoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            CourseName = n.CourseName,
            DateCreated = n.DateCreated
        }).ToList();
    }

    public async Task<StudyNoteDto?> GetNoteByIdAsync(int id)
    {
        var n = await _noteRepo.GetByIdAsync(id);
        if (n == null) return null;
        return new StudyNoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            CourseName = n.CourseName,
            DateCreated = n.DateCreated
        };
    }

    public async Task<StudyNoteDto> CreateNoteAsync(CreateStudyNoteDto dto)
    {
        var entity = new StudyNote
        {
            Title = dto.Title,
            Content = dto.Content,
            CourseName = dto.CourseName,
            DateCreated = DateTime.UtcNow.ToString("MMM d, yyyy")
        };
        var created = await _noteRepo.AddAsync(entity);
        return new StudyNoteDto
        {
            Id = created.Id,
            Title = created.Title,
            Content = created.Content,
            CourseName = created.CourseName,
            DateCreated = created.DateCreated
        };
    }

    public async Task UpdateNoteAsync(int id, StudyNoteDto dto)
    {
        var entity = await _noteRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Note with ID {id} not found.");

        entity.Title = dto.Title;
        entity.Content = dto.Content;
        entity.CourseName = dto.CourseName;
        entity.UpdatedAt = DateTime.UtcNow;

        await _noteRepo.UpdateAsync(entity);
    }

    public async Task DeleteNoteAsync(int id)
    {
        var entity = await _noteRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _noteRepo.DeleteAsync(entity);
        }
    }

    #endregion

    #region Course Grades Use Cases

    public async Task<IReadOnlyList<CourseGradeDto>> GetAllGradesAsync()
    {
        var grades = await _gradeRepo.GetAllAsync();
        return grades.Select(g => new CourseGradeDto
        {
            Id = g.Id,
            CourseName = g.CourseName,
            GradeLetter = g.GradeLetter,
            CreditHours = g.CreditHours,
            Term = g.Term
        }).ToList();
    }

    public async Task<CourseGradeDto?> GetGradeByIdAsync(int id)
    {
        var g = await _gradeRepo.GetByIdAsync(id);
        if (g == null) return null;
        return new CourseGradeDto
        {
            Id = g.Id,
            CourseName = g.CourseName,
            GradeLetter = g.GradeLetter,
            CreditHours = g.CreditHours,
            Term = g.Term
        };
    }

    public async Task<CourseGradeDto> CreateGradeAsync(CreateCourseGradeDto dto)
    {
        var entity = new CourseGrade
        {
            CourseName = dto.CourseName,
            GradeLetter = dto.GradeLetter,
            CreditHours = dto.CreditHours,
            Term = dto.Term
        };
        var created = await _gradeRepo.AddAsync(entity);
        return new CourseGradeDto
        {
            Id = created.Id,
            CourseName = created.CourseName,
            GradeLetter = created.GradeLetter,
            CreditHours = created.CreditHours,
            Term = created.Term
        };
    }

    public async Task UpdateGradeAsync(int id, CourseGradeDto dto)
    {
        var entity = await _gradeRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Grade record with ID {id} not found.");

        entity.CourseName = dto.CourseName;
        entity.GradeLetter = dto.GradeLetter;
        entity.CreditHours = dto.CreditHours;
        entity.Term = dto.Term;
        entity.UpdatedAt = DateTime.UtcNow;

        await _gradeRepo.UpdateAsync(entity);
    }

    public async Task DeleteGradeAsync(int id)
    {
        var entity = await _gradeRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _gradeRepo.DeleteAsync(entity);
        }
    }

    #endregion

    #region Study Resources Use Cases

    public async Task<IReadOnlyList<StudyResourceDto>> GetAllResourcesAsync()
    {
        var resources = await _resourceRepo.GetAllAsync();
        return resources.Select(r => new StudyResourceDto
        {
            Id = r.Id,
            Title = r.Title,
            Url = r.Url,
            Category = r.Category,
            Notes = r.Notes,
            CourseName = r.CourseName,
            DateAdded = r.DateAdded
        }).ToList();
    }

    public async Task<StudyResourceDto?> GetResourceByIdAsync(int id)
    {
        var r = await _resourceRepo.GetByIdAsync(id);
        if (r == null) return null;
        return new StudyResourceDto
        {
            Id = r.Id,
            Title = r.Title,
            Url = r.Url,
            Category = r.Category,
            Notes = r.Notes,
            CourseName = r.CourseName,
            DateAdded = r.DateAdded
        };
    }

    public async Task<StudyResourceDto> CreateResourceAsync(CreateStudyResourceDto dto)
    {
        var entity = new StudyResource
        {
            Title = dto.Title,
            Url = dto.Url,
            Category = dto.Category,
            Notes = dto.Notes,
            CourseName = dto.CourseName,
            DateAdded = DateTime.UtcNow.ToString("MMM d, yyyy")
        };
        var created = await _resourceRepo.AddAsync(entity);
        return new StudyResourceDto
        {
            Id = created.Id,
            Title = created.Title,
            Url = created.Url,
            Category = created.Category,
            Notes = created.Notes,
            CourseName = created.CourseName,
            DateAdded = created.DateAdded
        };
    }

    public async Task UpdateResourceAsync(int id, StudyResourceDto dto)
    {
        var entity = await _resourceRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Resource bookmark with ID {id} not found.");

        entity.Title = dto.Title;
        entity.Url = dto.Url;
        entity.Category = dto.Category;
        entity.Notes = dto.Notes;
        entity.CourseName = dto.CourseName;
        entity.UpdatedAt = DateTime.UtcNow;

        await _resourceRepo.UpdateAsync(entity);
    }

    public async Task DeleteResourceAsync(int id)
    {
        var entity = await _resourceRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _resourceRepo.DeleteAsync(entity);
        }
    }

    #endregion

    #region Subjects Use Cases

    public async Task<IReadOnlyList<SubjectDto>> GetAllSubjectsAsync()
    {
        var subjects = await _subjectRepo.GetAllAsync();
        return subjects.Select(s => new SubjectDto
        {
            Id = s.Id,
            Name = s.Name,
            Code = s.Code,
            Color = s.Color,
            Icon = s.Icon
        }).ToList();
    }

    public async Task<SubjectDto?> GetSubjectByIdAsync(int id)
    {
        var s = await _subjectRepo.GetByIdAsync(id);
        if (s == null) return null;
        return new SubjectDto
        {
            Id = s.Id,
            Name = s.Name,
            Code = s.Code,
            Color = s.Color,
            Icon = s.Icon
        };
    }

    public async Task<SubjectDto> CreateSubjectAsync(CreateSubjectDto dto)
    {
        var entity = new Subject
        {
            Name = dto.Name,
            Code = dto.Code,
            Color = dto.Color,
            Icon = dto.Icon
        };
        var created = await _subjectRepo.AddAsync(entity);
        return new SubjectDto
        {
            Id = created.Id,
            Name = created.Name,
            Code = created.Code,
            Color = created.Color,
            Icon = created.Icon
        };
    }

    public async Task UpdateSubjectAsync(int id, SubjectDto dto)
    {
        var entity = await _subjectRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Subject with ID {id} not found.");

        entity.Name = dto.Name;
        entity.Code = dto.Code;
        entity.Color = dto.Color;
        entity.Icon = dto.Icon;
        entity.UpdatedAt = DateTime.UtcNow;

        await _subjectRepo.UpdateAsync(entity);
    }

    public async Task DeleteSubjectAsync(int id)
    {
        var entity = await _subjectRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _subjectRepo.DeleteAsync(entity);
        }
    }


    #endregion

    #region Exams Use Cases

    public async Task<IReadOnlyList<ExamDto>> GetAllExamsAsync()


    {
        var exams = await _examRepo.GetAllAsync();
        return exams.Select(e => new ExamDto
        {
            Id = e.Id,
            Title = e.Title,
            ExamDate = e.ExamDate,
            Location = e.Location,
            SubjectId = e.SubjectId,
            Notes = e.Notes
        }).ToList();
    }

    public async Task<ExamDto?> GetExamByIdAsync(int id)
    {
        var e = await _examRepo.GetByIdAsync(id);
        if (e == null) return null;
        return new ExamDto
        {
            Id = e.Id,
            Title = e.Title,
            ExamDate = e.ExamDate,
            Location = e.Location,
            SubjectId = e.SubjectId,
            Notes = e.Notes
        };
    }

    public async Task<ExamDto> CreateExamAsync(CreateExamDto dto)
    {
        var entity = new Exam
        {
            Title = dto.Title,
            ExamDate = dto.ExamDate,
            Location = dto.Location,
            SubjectId = dto.SubjectId,
            Notes = dto.Notes
        };
        var created = await _examRepo.AddAsync(entity);
        return new ExamDto
        {
            Id = created.Id,
            Title = created.Title,
            ExamDate = created.ExamDate,
            Location = created.Location,
            SubjectId = created.SubjectId,
            Notes = created.Notes
        };
    }

    public async Task UpdateExamAsync(int id, ExamDto dto)
    {
        var entity = await _examRepo.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException($"Exam with ID {id} not found.");

        entity.Title = dto.Title;
        entity.ExamDate = dto.ExamDate;
        entity.Location = dto.Location;
        entity.SubjectId = dto.SubjectId;
        entity.Notes = dto.Notes;
        entity.UpdatedAt = DateTime.UtcNow;

        await _examRepo.UpdateAsync(entity);
    }

    public async Task DeleteExamAsync(int id)
    {
        var entity = await _examRepo.GetByIdAsync(id);
        if (entity != null)
        {
            await _examRepo.DeleteAsync(entity);
        }
    }

    #endregion
}

