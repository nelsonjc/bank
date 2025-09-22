using Bank.Application.Abstractions;
using Bank.Application.Interfaces;
using Bank.Application.Services;
using Bank.Domain.Interfaces;
using Bank.Domain.Options;
using Bank.Domain.Services;
using Bank.Infrastructure.Persistence;

namespace Bank.API.App_Start
{
    public static class DIConfiguration
    {
        public static void RegisterDI(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddScoped<ICommandDispatcher, CommandDispatcher>();
            builder.Services.AddScoped<IQueryDispatcher, QueryDispatcher>();

            builder.Services.AddScoped<ITransactionValidator, TransactionValidator>();

            builder.Services.AddTransient<IPasswordService, PasswordService>();

            builder.RegisterQueryHandlers();
            builder.RegisterCommands();
            builder.RegisterOptions();
        }

        /// <summary>
        /// Registra automáticamente todas las implementaciones de la interfaz genérica IQueryHandler en el contenedor de inyección de dependencias.
        /// Escanea los ensamblados cargados y busca clases que implementen IQueryHandler.
        /// Agrega esas clases al servicio de inyección de dependencias como Scoped.
        /// </summary>
        /// <param name="builder">Instancia del WebApplicationBuilder utilizada para configurar los servicios.</param>
        private static void RegisterQueryHandlers(this WebApplicationBuilder builder)
        {
            foreach (var type in AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => p.IsClass && !p.IsAbstract && p.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>))))
            {
                foreach (var interfaceType in type.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)))
                {
                    // Registra la clase concreta como un servicio Scoped para la interfaz IQueryHandler<,>.
                    builder.Services.AddScoped(interfaceType, type);
                }
            }
        }

        /// <summary>
        /// Registra automáticamente todas las implementaciones de la interfaz genérica ICommandHandler en el contenedor de inyección de dependencias.
        /// Escanea los ensamblados cargados y busca clases que implementen ICommandHandler.
        /// Agrega esas clases al servicio de inyección de dependencias como Scoped.
        /// </summary>
        /// <param name="builder">Instancia del WebApplicationBuilder utilizada para configurar los servicios.</param>
        private static void RegisterCommands(this WebApplicationBuilder builder)
        {
            foreach (var type in AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => p.IsClass && !p.IsAbstract && p.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>))))
            {
                foreach (var interfaceType in type.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>)))
                {
                    // Registra la clase concreta como un servicio Scoped para la interfaz ICommandHandler<,>.
                    builder.Services.AddScoped(interfaceType, type);
                }
            }
        }

        private static void RegisterOptions(this WebApplicationBuilder builder)
        {
            var configuration = builder.Configuration;
            builder.Services.Configure<PasswordOptions>(configuration.GetSection("PasswordOptions"));
            builder.Services.Configure<TransactionsOptions>(configuration.GetSection("TransactionsOptions"));
        }
    }
}
