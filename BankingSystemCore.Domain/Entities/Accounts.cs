using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace BankingSystemCore.Domain.Entities
{
    public class Account
    {
        public long Id { get; set; }

        public string AccountNumber { get; set; }

        public long UserId { get; set; } //foreign key
        public User User { get; set; }//navigation property

        public decimal Balance { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsFrozen { get; set; } = false;

        public byte[] RowVersion { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
    }

}
