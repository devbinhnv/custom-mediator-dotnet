using CustomMediator.Interfaces;

namespace Mediator.Interfaces
{
    public interface IMediator
    {
        Task<TOut> Send<TOut>(ICommand<TOut> command);
    }
}
