public static class SameAssemblyEndpoint
{
    public static bool InvokeGet([AsParameters] NoteSameAssembly note) => Invoke(note);

    public static bool InvokeGetWithServices(ILoggerFactory loggerFactory, [AsParameters] NoteSameAssembly note) => InvokeWithServices(loggerFactory, note);

    public static bool InvokePost(NoteSameAssembly note) => Invoke(note);

    public static bool InvokePostWithServices(ILoggerFactory loggerFactory, NoteSameAssembly note) => InvokeWithServices(loggerFactory, note);

    private static bool InvokeWithServices(ILoggerFactory loggerFactory, NoteSameAssembly note)
    {
        ILogger logger = loggerFactory.CreateLogger(nameof(SameAssemblyEndpoint));

        logger.LogInformation("...");

        return Invoke(note);
    }

    private static bool Invoke(NoteSameAssembly note)
    {
        return note.Title != "Hello";
    }

    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/same-assembly", InvokeGet);

        endpoints.MapGet("/same-assembly-with-services", InvokeGetWithServices);

        endpoints.MapPost("/same-assembly", InvokePost);

        endpoints.MapPost("/same-assembly-with-services", InvokePostWithServices);
    }
}
