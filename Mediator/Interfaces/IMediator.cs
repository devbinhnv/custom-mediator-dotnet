using CustomMediator.Interfaces;

namespace Mediator.Interfaces
{
    public interface IMediator
    {
        Task<TOutput> SendAsync<TOutput>(IRequest<TOutput> command);
        Task SendAsync(IRequest request);
    }
}
