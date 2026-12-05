using FinEdge.Api.Application;
using FinEdge.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace FinEdge.Api.Infrastructure;

public class LoanRepository : ILoanRepository
{
    private readonly FinEdgeDbContext _db;

    public LoanRepository(FinEdgeDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<LoanApplication>> GetAllAsync(LoanStatus? status = null, CancellationToken ct = default)
    {
        var query = _db.LoanApplications.AsNoTracking().AsQueryable();
        if (status.HasValue)
        {
            query = query.Where(l => l.Status == status.Value);
        }

        return await query
            .OrderByDescending(l => l.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public Task<LoanApplication?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return _db.LoanApplications.FirstOrDefaultAsync(l => l.Id == id, ct);
    }

    public Task AddAsync(LoanApplication loan, CancellationToken ct = default)
    {
        return _db.LoanApplications.AddAsync(loan, ct).AsTask();
    }
}

public class UnitOfWork : IUnitOfWork
{
    private readonly FinEdgeDbContext _db;

    public UnitOfWork(FinEdgeDbContext db)
    {
        _db = db;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
}
