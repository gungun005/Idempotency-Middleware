using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystemCore.Domain.Entities
{
    public class AuditLog
    {
        public long Id { get; set; }

        public long TransactionId { get; set; }
        public Transaction Transaction { get; set; }

        public string Action { get; set; }

        public string OldValue { get; set; }
        public string NewValue { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}
