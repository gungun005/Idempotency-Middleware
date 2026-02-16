using BankingSystemCore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystemCore.Domain.Entities
{
    public class Transaction
    {
        public long Id { get; set; }

        public string TransactionReference { get; set; }

        public long AccountId { get; set; }
        public Account Account { get; set; }

        public decimal Amount { get; set; }
        public bool IsDeleted { get; set; } = false;

        public TransactionType TransactionType { get; set; }  // DEBIT / CREDIT
        public TransactionStatus Status { get; set; }

        public decimal BalanceBefore { get; set; }
        public decimal BalanceAfter { get; set; }

        public bool IsReversed { get; set; }
        public long? ReversedTransactionId { get; set; }
        public Transaction ReversedTransaction { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}
