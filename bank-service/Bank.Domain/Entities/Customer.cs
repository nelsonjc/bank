namespace Bank.Domain.Entities
{
    public class Customer : BaseEntity<Guid>
    {
        public string Password { get; set; }
        public bool State { get; set; }
        public Guid IdPerson { get; set; }
        public Person Person { get; set; }
        public ICollection<Account> Accounts { get; set; } = [];
    }
}
