namespace CustomMediator.Interfaces
{
    /// <summary>
    /// Marker interface for handling requests that return a response
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TOutput"></typeparam>
    public interface IRequestHandler<TRequest, TOutput>
        where TRequest : IRequest<TOutput>
    {
        Task<TOutput> HandleAsync(TRequest request);
    }

    /// <summary>
    /// Marker interface for handling requests that do not return a response
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    public interface IRequestHandler<TRequest>
        where TRequest : IRequest
    {
        Task HandleAsync(TRequest request);
    }
}