using BankingSystemCore.Application.DTOs;
using BankingSystemCore.Application.Interfaces;

namespace BankingSystemCore.Infrastructure.Services;

public class TransactionService : ITransactionService
{
    public async Task<TransactionResponse> ProcessPaymentAsync(PaymentRequest request)
    {
        // Fake implementation for now
        return new TransactionResponse
        {
            TransactionId = Guid.NewGuid(),
            Status = "Success",
            Amount = request.Amount,
            CreatedAt = DateTime.UtcNow
        };
    }

    public async Task<TransactionResponse> GetTransactionByIdAsync(Guid id)
    {
        // Fake lookup
        return new TransactionResponse
        {
            TransactionId = id,
            Status = "Success",
            Amount = 100,
            CreatedAt = DateTime.UtcNow
        };
    }
}