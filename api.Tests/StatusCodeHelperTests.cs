using System.Net;
using api.Helpers;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace api.Tests;

public class StatusCodeHelperTests
{
    private class TestController : ControllerBase { }

    private static IActionResult Run(HttpStatusCode code)
        => StatusCodeHelper.SafeResponse(new TestController(),
            new ResponseDto<string?> { StatusCode = code });

    [Fact]
    public void Ok_Returns200() => Assert.IsType<OkObjectResult>(Run(HttpStatusCode.OK));

    [Fact]
    public void NotFound_Returns404() => Assert.IsType<NotFoundObjectResult>(Run(HttpStatusCode.NotFound));

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests, 429)]
    [InlineData(HttpStatusCode.InternalServerError, 500)]
    [InlineData(HttpStatusCode.BadGateway, 502)]
    [InlineData(HttpStatusCode.ServiceUnavailable, 503)]
    [InlineData(HttpStatusCode.GatewayTimeout, 504)]
    public void ErrorCodes_AreMapped(HttpStatusCode code, int expected)
    {
        var result = Assert.IsType<ObjectResult>(Run(code));
        Assert.Equal(expected, result.StatusCode);
    }

    [Fact]
    public void UnknownCode_ReturnsNoContent() => Assert.IsType<NoContentResult>(Run(HttpStatusCode.Accepted));
}
