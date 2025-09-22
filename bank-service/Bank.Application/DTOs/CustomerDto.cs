using Bank.Domain.Entities;

namespace Bank.Application.DTOs
{
    public class CustomerDto
    {
        public Guid IdCustomer { get; set; }
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public string GenderName { get; set; }
        public int Age { get; set; }
        public string IdentificationNumber { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public bool State { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<AccountDto> Accounts { get; set; } = [];
    }
}
