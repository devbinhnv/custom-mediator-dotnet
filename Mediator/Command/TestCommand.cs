using CustomMediator.Interfaces;

namespace Mediator.Command;

public class TestCommand : IRequest<string>
{
    public int Index { get; set; }

    public string Name { get; set; } = null!;
    
    public int Age { get; set; }
}

public class TestCommandNoReturn : IRequest
{
    public int Index { get; set; }
    public string Name { get; set; } = null!;
    
    public int Age { get; set; }
}

public class TestCommandhandler : IRequestHandler<TestCommand, string>
{
    Task<string> IRequestHandler<TestCommand, string>.HandleAsync(TestCommand command)
    {
        return Task.FromResult($"{command.Index}-{command.Name}-{command.Age}");
    }
}

public class TestCommandNoReturnHandler : IRequestHandler<TestCommandNoReturn>
{
    Task IRequestHandler<TestCommandNoReturn>.HandleAsync(TestCommandNoReturn command)
    {
        Console.WriteLine($"{command.Index}-{command.Name}-{command.Age}");
        return Task.CompletedTask;
    }
}


