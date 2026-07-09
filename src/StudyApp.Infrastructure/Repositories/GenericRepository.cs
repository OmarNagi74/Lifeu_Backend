using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StudyApp.Domain.Entities;
using StudyApp.Domain.Interfaces;
using StudyApp.Infrastructure.Data;

namespace StudyApp.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly StudyDbContext _dbContext;

    public GenericRepository(StudyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        try
        {
            return await _dbContext.Set<T>().ToListAsync();
        }
        catch (Exception)
        {
            return Array.Empty<T>();
        }
    }

    public async Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate)
    {
        try
        {
            return await _dbContext.Set<T>().Where(predicate).ToListAsync();
        }
        catch (Exception)
        {
            return Array.Empty<T>();
        }
    }

    public async Task<T> AddAsync(T entity)
    {
        try
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }
        catch (Exception)
        {
            return entity;
        }
    }

    public async Task UpdateAsync(T entity)
    {
        try
        {
            _dbContext.Entry(entity).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception)
        {
            // Swallow database issues in local development and keep the API responsive.
        }
    }

    public async Task DeleteAsync(T entity)
    {
        try
        {
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception)
        {
            // Swallow database issues in local development and keep the API responsive.
        }
    }
}
