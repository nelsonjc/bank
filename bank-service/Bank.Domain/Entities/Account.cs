namespace Bank.Domain.Entities
{
    public class Account : BaseEntity<Guid>
    {
        public string Number { get; set; }
        public AccountType AccountType { get; set; }
        public decimal OpeningBalance { get; set; }
        public bool State { get; set; }
        public Guid IdCustomer { get; set; }
        public Customer Customer { get; set; }
        public ICollection<Transaction> Transactions { get; set; } = [];

    }

    public enum AccountType
    {
        Ahorro = 1,
        Corriente = 2
    }
}
