namespace CustomMediator.Interfaces
{
    /// <summary>
    /// Marker interface for requests that return a response
    /// </summary>
    /// <typeparam name="TOutput"></typeparam>
    public interface IRequest<TOutput>
    {

    }

    /// <summary>
    /// Marker interface for requests that do not return a response
    /// </summary>
    public interface IRequest
    {

    }
}