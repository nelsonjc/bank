using AutoMapper;
using Bank.Application.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace Bank.Test.Handlers
{
    public abstract class TestBase
    {
        protected IMapper Mapper { get; private set; }

        [SetUp]
        public void BaseSetup()
        {
            // Configurar AutoMapper tal como en la API
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddAutoMapper(typeof(BankProfile).Assembly);

            var serviceProvider = serviceCollection.BuildServiceProvider();
            Mapper = serviceProvider.GetRequiredService<IMapper>();
        }
    }
}
