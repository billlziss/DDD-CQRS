using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using PropertyService.API.Controllers;
using Xunit;

namespace PropertyService.Test.API;

public class RouteTests
{
    [Fact]
    public void Controllers_ShouldNotDeclareRoutesThatDifferOnlyByCase()
    {
        var routes =
            from controller in typeof(PropertyController).Assembly.GetTypes()
            where typeof(ControllerBase).IsAssignableFrom(controller) && !controller.IsAbstract
            let prefix = controller.GetCustomAttribute<RouteAttribute>()?.Template
            from method in controller.GetMethods()
            from attribute in method.GetCustomAttributes<HttpMethodAttribute>()
            from verb in attribute.HttpMethods
            select $"{verb} {prefix}/{attribute.Template}".ToLowerInvariant();

        routes.Should().OnlyHaveUniqueItems();
    }
}
