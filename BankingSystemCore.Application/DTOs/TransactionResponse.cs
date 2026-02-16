namespace BankingSystemCore.Application.DTOs;

public class TransactionResponse
{
    public Guid TransactionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}