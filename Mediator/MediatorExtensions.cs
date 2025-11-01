using CustomMediator.Interfaces;
using Mediator.Interfaces;
using System.Reflection;

namespace CustomMediator
{
    public class Mediator : IMediator
    {
        private readonly IServiceProvider _serviceProvider;

        public Mediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task<TOutput> Send<TOutput>(ICommand<TOutput> command)
        {
            var commandType = command.GetType();
            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(commandType, typeof(TOutput));
            var handler = _serviceProvider.GetService(handlerType);

            if (handler == null)
            {
                throw new InvalidOperationException($"No handler registered for {commandType.Name}");
            }

            var method = handlerType.GetMethod(nameof(ICommandHandler<ICommand<TOutput>, TOutput>.HandleAsync));
            var result = method!.Invoke(handler, new object[] { command });

            return (Task<TOutput>)result!;
        }
    }

    public static class MediatorExtensions
    {
        public static IServiceCollection AddMediator(this IServiceCollection services, Assembly assembly)
        {
            var handlerTypes = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>)));

            foreach (var handlerType in handlerTypes)
            {
                var interfaceType = handlerType.GetInterfaces()
                    .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>));

                services.AddScoped(interfaceType, handlerType);
            }

            services.AddScoped<IMediator, Mediator>();

            return services;
        }
    }
}
