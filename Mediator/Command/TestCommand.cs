using CustomMediator.Interfaces;

namespace Mediator.Command;

public class TestCommand : ICommand<string>
{
    public int Index { get; set; }

    public string Name { get; set; } = null!;
    
    public int Age { get; set; }
}

public class TestCommandhandler : ICommandHandler<TestCommand, string>
{
    Task<string> ICommandHandler<TestCommand, string>.HandleAsync(TestCommand command)
    {
        return Task.FromResult($"{command.Index}-{command.Name}-{command.Age}");
    }
}


