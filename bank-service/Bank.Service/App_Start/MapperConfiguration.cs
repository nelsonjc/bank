using Bank.Application.Mapping;

namespace Bank.API.App_Start
{
    public static class MapperConfiguration
    {
        public static void ConfigureMap(this WebApplicationBuilder builder)
        {
            builder.Services.AddAutoMapper(typeof(BankProfile).Assembly);
        }
    }
}
