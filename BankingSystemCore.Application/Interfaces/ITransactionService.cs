using System;
using System.Collections.Generic;
using System.Text;
using BankingSystemCore.Application.DTOs;

namespace BankingSystemCore.Application.Interfaces;

public interface ITransactionService
{
    Task<TransactionResponse> ProcessPaymentAsync(PaymentRequest request);
    Task<TransactionResponse?> GetTransactionByIdAsync(Guid id);
}
