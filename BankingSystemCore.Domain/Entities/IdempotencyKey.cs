namespace BankingSystemCore.Domain.Entities
{
  
    public class IdempotencyKey
    {
        public long Id { get; set; }

        public string Key { get; set; } = string.Empty;
        public string RequestHash { get; set; } = string.Empty;
        public string ResponseJson { get; set; } = string.Empty;
        public int? StatusCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}