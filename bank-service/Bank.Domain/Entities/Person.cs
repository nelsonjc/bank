namespace Bank.Domain.Entities
{
    public class Person : BaseEntity<Guid>
    {
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public int Age { get; set; }
        public string IdentificationNumber { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
    }

    public enum Gender
    {
        Masculino = 1,
        Femenino = 2,
        Otro = 3
    }
}
