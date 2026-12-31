using System.Reflection;
using Moq;

namespace AuthService.Tests;

public static class HandlerMock
{
    /// <summary>
    /// Mocks a handler class.  Its dependencies are null, because the mocked HandleAsync never uses them.
    /// </summary>
    public static Mock<THandler> Of<THandler>() where THandler : class
    {
        var constructor = typeof(THandler).GetConstructors(BindingFlags.Instance | BindingFlags.Public).Single();
        return new Mock<THandler>(new object?[constructor.GetParameters().Length]!);
    }

    public static Mock Of(Type handler) =>
        (Mock)typeof(HandlerMock).GetMethod(nameof(Of), Type.EmptyTypes)!.MakeGenericMethod(handler).Invoke(null, null)!;
}
