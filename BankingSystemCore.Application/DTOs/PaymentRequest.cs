using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystemCore.Application.DTOs;

public class PaymentRequest
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public decimal Amount { get; set; }
}

