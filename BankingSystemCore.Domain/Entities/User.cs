using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace BankingSystemCore.Domain.Entities
{
    public class User
    {
        public long Id { get; set; }

        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public string UserName { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Account> Accounts { get; set; }
    }

}
