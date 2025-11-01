namespace CustomMediator.Interfaces
{
    public interface ICommandHandler<TInput, TOutput>
        where TInput : ICommand<TOutput>
    {
        Task<TOutput> HandleAsync(TInput command);
    }
}