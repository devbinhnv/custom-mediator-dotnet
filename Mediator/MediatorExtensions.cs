using CustomMediator.Interfaces;
using Mediator.Interfaces;
using System.Reflection;

namespace CustomMediator
{
    public class Mediator(IServiceProvider serviceProvider) : IMediator
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        public Task<TOutput> SendAsync<TOutput>(IRequest<TOutput> request)
        {
            var requestType = request.GetType();
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TOutput));
            var handler = _serviceProvider.GetService(handlerType);

            if (handler == null)
            {
                throw new InvalidOperationException($"No handler registered for {requestType.Name}");
            }

            var method = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TOutput>, TOutput>.HandleAsync));
            var result = method!.Invoke(handler, new object[] { request });

            return (Task<TOutput>)result!;
        }

        public Task SendAsync(IRequest request)
        {
            var requestType = request.GetType();
            var handlerType = typeof(IRequestHandler<>).MakeGenericType(requestType);
            var handler = _serviceProvider.GetService(handlerType);

            if (handler == null)
            {
                throw new InvalidOperationException($"No handler registered for {requestType.Name}");
            }

            var method = handlerType.GetMethod(nameof(IRequestHandler<IRequest>.HandleAsync));
            method!.Invoke(handler, new object[] { request });

            return Task.CompletedTask;
        }
    }

    public static class MediatorExtensions
    {
        public static IServiceCollection AddMediator(this IServiceCollection services, Assembly assembly)
        {
            var handlerTypes = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces()
                .Any(i => i.IsGenericType && (i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) || i.GetGenericTypeDefinition() == typeof(IRequestHandler<>))));

            foreach (var handlerType in handlerTypes)
            {
                var interfaceType = handlerType.GetInterfaces()
                    .First(i => i.IsGenericType && (i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) || i.GetGenericTypeDefinition() == typeof(IRequestHandler<>)));

                services.AddScoped(interfaceType, handlerType);
            }

            services.AddScoped<IMediator, Mediator>();

            return services;
        }
    }
}
