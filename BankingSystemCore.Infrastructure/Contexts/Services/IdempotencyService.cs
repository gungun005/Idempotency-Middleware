using BankingSystemCore.Domain.Entities;
using BankingSystemCore.Domain.Interfaces;
using BankingSystemCore.Infrastructure.Contexts;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // needed for AsNoTracking, AnyAsync, FirstOrDefaultAsync

namespace BankingSystemCore.Infrastructure.Services;

public class IdempotencyService : IIdempotencyService
{
    private readonly BankingDbContext _context;

    public IdempotencyService(BankingDbContext context)
    {
        _context = context;
    }

    public async Task<string?> GetResponseAsync(string key)
    {
        var entry = await _context.IdempotencyKeys
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Key == key);

        return entry?.ResponseJson;
    }

    public async Task<int?> GetStatusCodeAsync(string key)
    {
        var entry = await _context.IdempotencyKeys
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Key == key);

        return entry?.StatusCode;
    }

    public async Task<bool> ExistsAsync(string key)
    {
        return await _context.IdempotencyKeys.AnyAsync(i => i.Key == key);
    }

    public async Task SaveResponseAsync(string key, string responseJson, int? statusCode = null)
    {
        var entry = new IdempotencyKey
        {
            Key = key,
            ResponseJson = responseJson,
            StatusCode = statusCode,
            CreatedAt = DateTime.UtcNow
        };

        _context.IdempotencyKeys.Add(entry);
        await _context.SaveChangesAsync();
    }
}