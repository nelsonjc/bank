using Bank.Domain.Entities;

namespace Bank.Application.DTOs
{
    public class AccountDto
    {
        public Guid IdAccount { get; set; }
        public string Number { get; set; }
        public AccountType Type { get; set; }
        public string TypeName { get; set; }
        public decimal Balance { get; set; }
        public bool State { get; set; }
        public Guid IdCustomer { get; set; }
        public string Customer { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateAccountDto
    {
        public string Number { get; set; }
        public int AccountType { get; set; }
        public decimal OpeningBalance { get; set; }
        public bool State { get; set; }
        public Guid IdCustomer { get; set; }
    }

    public class UpdateAccountDto
    {
        public Guid IdAccount { get; set; }
        public string Number { get; set; }
        public int AccountType { get; set; }
        public decimal OpeningBalance { get; set; }
        public bool State { get; set; }
        public Guid IdCustomer { get; set; }

    }
}
