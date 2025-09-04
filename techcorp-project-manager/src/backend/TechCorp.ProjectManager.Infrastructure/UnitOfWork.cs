using Microsoft.EntityFrameworkCore;
using TechCorp.ProjectManager.Domain.Interfaces;
using TechCorp.ProjectManager.Infrastructure.Data;
using TechCorp.ProjectManager.Infrastructure.Repositories;

namespace TechCorp.ProjectManager.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private bool _disposed;

    // Repository properties
    private IUserRepository? _users;
    private IProjectRepository? _projects;
    private ITaskRepository? _tasks;
    private IRepository<Domain.Entities.Role>? _roles;
    private IRepository<Domain.Entities.Permission>? _permissions;
    private IRepository<Domain.Entities.Document>? _documents;
    private IRepository<Domain.Entities.AuditLog>? _auditLogs;
    private IRepository<Domain.Entities.Notification>? _notifications;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    // Repository implementations with lazy loading
    public IUserRepository Users => 
        _users ??= new UserRepository(_context);

    public IProjectRepository Projects => 
        _projects ??= new ProjectRepository(_context);

    public ITaskRepository Tasks => 
        _tasks ??= new TaskRepository(_context);

    public IRepository<Domain.Entities.Role> Roles => 
        _roles ??= new Repository<Domain.Entities.Role>(_context);

    public IRepository<Domain.Entities.Permission> Permissions => 
        _permissions ??= new Repository<Domain.Entities.Permission>(_context);

    public IRepository<Domain.Entities.Document> Documents => 
        _documents ??= new Repository<Domain.Entities.Document>(_context);

    public IRepository<Domain.Entities.AuditLog> AuditLogs => 
        _auditLogs ??= new Repository<Domain.Entities.AuditLog>(_context);

    public IRepository<Domain.Entities.Notification> Notifications => 
        _notifications ??= new Repository<Domain.Entities.Notification>(_context);

    // Transaction management
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new InvalidOperationException("An error occurred while saving changes to the database.", ex);
        }
    }

    // Interface-required overload
    public async Task<int> SaveChangesAsync()
    {
        return await SaveChangesAsync(CancellationToken.None);
    }

    public async Task<bool> SaveChangesReturnBoolAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _context.SaveChangesAsync(cancellationToken);
            return result > 0;
        }
        catch (Exception ex)
        {
            // Log the exception here if needed
            throw new InvalidOperationException("An error occurred while saving changes to the database.", ex);
        }
    }

    // Transaction support
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_context.Database.CurrentTransaction == null)
        {
            await _context.Database.BeginTransactionAsync(cancellationToken);
        }
    }

    // Interface-required overload
    public async Task BeginTransactionAsync()
    {
        await BeginTransactionAsync(CancellationToken.None);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = _context.Database.CurrentTransaction;
        if (transaction != null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }

    // Interface-required overload
    public async Task CommitTransactionAsync()
    {
        await CommitTransactionAsync(CancellationToken.None);
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = _context.Database.CurrentTransaction;
        if (transaction != null)
        {
            await transaction.RollbackAsync(cancellationToken);
        }
    }

    // Interface-required overload
    public async Task RollbackTransactionAsync()
    {
        await RollbackTransactionAsync(CancellationToken.None);
    }

    // Execute operations within a transaction
    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<Task<T>> operation, 
        CancellationToken cancellationToken = default)
    {
        await BeginTransactionAsync(cancellationToken);
        
        try
        {
            var result = await operation();
            await CommitTransactionAsync(cancellationToken);
            return result;
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task ExecuteInTransactionAsync(
        Func<Task> operation, 
        CancellationToken cancellationToken = default)
    {
        await BeginTransactionAsync(cancellationToken);
        
        try
        {
            await operation();
            await CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    // Bulk operations
    public async Task<int> ExecuteSqlRawAsync(
        string sql, 
        params object[] parameters)
    {
        return await _context.Database.ExecuteSqlRawAsync(sql, parameters);
    }

    public async Task<int> ExecuteSqlRawAsync(
        string sql, 
        CancellationToken cancellationToken,
        params object[] parameters)
    {
        return await _context.Database.ExecuteSqlRawAsync(sql, parameters, cancellationToken);
    }

    // Database utilities
    public async Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            return false;
        }
    }

    public async Task EnsureCreatedAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.EnsureCreatedAsync(cancellationToken);
    }

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.MigrateAsync(cancellationToken);
    }

    // Detach entity (useful for avoiding tracking conflicts)
    public void DetachEntity<TEntity>(TEntity entity) where TEntity : class
    {
        _context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
    }

    // Get DbContext for advanced scenarios
    public ApplicationDbContext GetDbContext() => _context;

    // IDisposable implementation
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
            _disposed = true;
        }
    }

    // IAsyncDisposable implementation for .NET 8
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();
        Dispose(false);
        GC.SuppressFinalize(this);
    }

    protected virtual async ValueTask DisposeAsyncCore()
    {
        if (!_disposed)
        {
            await _context.DisposeAsync();
            _disposed = true;
        }
    }
}
