using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

namespace ValidationTest.Endpoints;

public static class OtherAssemblyEndpoint
{
    public static bool InvokeGet([AsParameters] NoteOtherAssembly note) => Invoke(note);

    public static bool InvokeGetWithServices(ILoggerFactory loggerFactory, [AsParameters] NoteOtherAssembly note) => InvokeWithServices(loggerFactory, note);

    public static bool InvokePost(NoteOtherAssembly note) => Invoke(note);

    public static bool InvokePostWithServices(ILoggerFactory loggerFactory, NoteOtherAssembly note) => InvokeWithServices(loggerFactory, note);

    private static bool InvokeWithServices(ILoggerFactory loggerFactory, NoteOtherAssembly note)
    {
        ILogger logger = loggerFactory.CreateLogger(nameof(OtherAssemblyEndpoint));

        logger.LogInformation("...");

        return Invoke(note);
    }

    private static bool Invoke(NoteOtherAssembly note)
    {
        return note.Title != "Hello";
    }

    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/other-assembly", InvokeGet);

        endpoints.MapGet("/other-assembly-with-services", InvokeGetWithServices);

        endpoints.MapPost("/other-assembly", InvokePost);

        endpoints.MapPost("/other-assembly-with-services", InvokePostWithServices);
    }
}
