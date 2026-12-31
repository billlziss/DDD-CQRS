using ZissCorp.Shared.Domain;
using ZissCorp.Shared.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ApiKeyService.Test.Shared;

public class DomainEventDispatcherTests
{
    private readonly List<string> _log = new();

    [Fact]
    public async Task Dispatch_CallsEveryHandlerOfTheEventTypeInOrder()
    {
        var dispatcher = Dispatcher(s => s
            .AddSingleton<IDomainEventHandler<Happened>>(new Handler<Happened>("first", _log))
            .AddSingleton<IDomainEventHandler<Happened>>(new Handler<Happened>("second", _log))
            .AddSingleton<IDomainEventHandler<SomethingElse>>(new Handler<SomethingElse>("other", _log))
            .AddSingleton<IDomainEventHandler<IDomainEvent>>(new Handler<IDomainEvent>("all", _log)));

        await dispatcher.DispatchAsync(new IDomainEvent[] { new Happened() });

        _log.Should().Equal("first", "second", "all");
    }

    [Fact]
    public async Task Dispatch_WhenAHandlerFails_ContinuesWithTheNextEvent()
    {
        var dispatcher = Dispatcher(s => s
            .AddSingleton<IDomainEventHandler<Happened>>(new Handler<Happened>("throw", _log))
            .AddSingleton<IDomainEventHandler<SomethingElse>>(new Handler<SomethingElse>("other", _log)));

        await dispatcher.DispatchAsync(new IDomainEvent[] { new Happened(), new SomethingElse() });

        _log.Should().Equal("throw", "other");
    }

    [Fact]
    public async Task Dispatch_WithoutHandlers_DoesNothing() =>
        await Dispatcher(_ => { }).Invoking(d => d.DispatchAsync(new IDomainEvent[] { new Happened() })).Should().NotThrowAsync();

    private static DomainEventDispatcher Dispatcher(Action<IServiceCollection> configure)
    {
        var services = new ServiceCollection();
        configure(services);
        return new DomainEventDispatcher(services.BuildServiceProvider(), NullLogger<DomainEventDispatcher>.Instance);
    }

    private record Happened : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }

    private record SomethingElse : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }

    private class Handler<TEvent>(string name, List<string> log) : IDomainEventHandler<TEvent> where TEvent : IDomainEvent
    {
        public Task HandleAsync(TEvent domainEvent, CancellationToken ct)
        {
            log.Add(name);
            return name == "throw" ? throw new InvalidOperationException() : Task.CompletedTask;
        }
    }
}
