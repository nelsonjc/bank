namespace Bank.Domain.Entities
{
    public class Transaction : BaseEntity<Guid>
    {
        public TransactionType TransactionType { get; set; }
        public decimal Value { get; set; }
        public decimal Balance { get; set; }
        public Guid IdAccount { get; set; }
        public Account Account { get; set; }
        public bool State { get; set; }
    }

    public enum TransactionType
    {
        Deposito = 1,
        Retiro = 2,
    }
}
