# Custom Mediator

A small in-project mediator implementation for .NET8 (C#12) that decouples command senders from handlers using dependency injection and a simple request/response pattern.

## Overview

- `IMediator` — interface exposing `Task<TOut> Send<TOut>(ICommand<TOut> command)`.
- `ICommand<TOut>` — marker/request interface representing a command returning `TOut`.
- `ICommandHandler<TCommand, TOut>` — handler interface implementing `HandleAsync` for a command type.
- `Mediator` — resolves the appropriate handler from `IServiceProvider` and invokes `HandleAsync` via reflection.
- `MediatorExtensions.AddMediator(Assembly)` — scans an assembly for implementations of `ICommandHandler<,>` and registers them as scoped services, then registers the mediator.

## Usage

1. Define a command and a handler:

```csharp
public record TestCommand(string Name) : ICommand<string>;

public class TestCommandHandler : ICommandHandler<TestCommand, string>
{
 public Task<string> HandleAsync(TestCommand command) =>
 Task.FromResult($"Hello, {command.Name}");
}
```

2. Register handlers and mediator in DI (e.g., in `Program.cs`):

```csharp
services.AddMediator(typeof(TestCommandHandler).Assembly);
```

3. Send a command:

```csharp
var result = await mediator.Send(new TestCommand("World")); // "Hello, World"
```

## Notes and Recommendations

- Handlers are registered with scoped lifetime by default.
- The mediator uses reflection to locate and invoke `HandleAsync`. For better runtime performance consider caching `MethodInfo` or generating delegates (e.g., using expression trees or `DynamicMethod`).
- Extendable: implement pipeline behaviors (validation, logging, retry) by wrapping handler resolution or by adding decorator registrations.

---

## Tiếng Việt (ngắn)

Mô tả ngắn gọn: một mediator thuần tuý trong project để tách rời người gửi lệnh và handler bằng DI.

Cách dùng: đăng ký bằng `services.AddMediator(assembly)`, định nghĩa `ICommand<T>` và `ICommandHandler<T, TOut>` rồi gọi `mediator.Send(command)`.

Lưu ý: mediator hiện dùng reflection để gọi handler; cân nhắc tối ưu nếu cần throughput cao hơn.
