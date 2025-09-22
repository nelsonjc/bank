using Bank.Domain.Entities;

namespace Bank.Application.DTOs
{
    public class TransactionDto
    {
        public Guid IdTransaction { get; set; }
        public TransactionType TransactionType { get; set; }
        public string TransactionTypeName { get; set; }
        public decimal Value { get; set; }
        public decimal Balance { get; set; }
        public Guid IdAccount { get; set; }
        public string Account { get; set; }
        public Guid IdCustomer { get; set; }
        public string Customer { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
