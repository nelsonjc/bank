using AutoMapper;
using Bank.Application.DTOs;
using Bank.Domain.Entities;

namespace Bank.Application.Mapping
{
    public class BankProfile : Profile
    {
        public BankProfile()
        {
            CreateMap<Customer, CustomerDto>()
                .ForMember(dest => dest.IdCustomer, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Person.Name))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Person.Gender))
                .ForMember(dest => dest.GenderName, opt => opt.MapFrom(src => src.Person.Gender.ToString()))
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Person.Age))
                .ForMember(dest => dest.IdentificationNumber, opt => opt.MapFrom(src => src.Person.IdentificationNumber))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Person.Address))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Person.PhoneNumber))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.Accounts, opt => opt.MapFrom(src => src.Accounts));

            CreateMap<Account, AccountDto>()
                .ForMember(dest => dest.IdAccount, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.Number))
                .ForMember(dest => dest.IdCustomer, opt => opt.MapFrom(src => src.Customer.Id))
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer.Person.Name))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.AccountType))
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.AccountType.ToString()))
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.OpeningBalance))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

            CreateMap<Transaction, TransactionDto>()
                .ForMember(dest => dest.IdTransaction, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src => src.TransactionType))
                .ForMember(dest => dest.TransactionTypeName, opt => opt.MapFrom(src => src.TransactionType.ToString()))
                .ForMember(dest => dest.IdAccount, opt => opt.MapFrom(src => src.Account.Id))
                .ForMember(dest => dest.Account, opt => opt.MapFrom(src => src.Account.Number))
                .ForMember(dest => dest.IdCustomer, opt => opt.MapFrom(src => src.Account.Customer.Id))
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Account.Customer.Person.Name))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Balance))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));
        }
    }
}
