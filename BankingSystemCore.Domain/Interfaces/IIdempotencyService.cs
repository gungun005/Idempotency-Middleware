using System.Threading.Tasks;

namespace BankingSystemCore.Domain.Interfaces;

public interface IIdempotencyService
{
    Task<string?> GetResponseAsync(string key);

    Task<bool> ExistsAsync(string key);

    Task SaveResponseAsync(string key, string responseJson, int? statusCode = null);

    Task<int?> GetStatusCodeAsync(string key);
}