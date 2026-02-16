using System.ComponentModel.DataAnnotations;

namespace BankingSystemCore.Application.DTOs;

public class TransactionRequest
{
    [Required]
    public Guid FromAccountId { get; set; }

    [Required]
    public Guid ToAccountId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    public string? Description { get; set; }

    [Required]
    public string Currency { get; set; } = "USD";
}