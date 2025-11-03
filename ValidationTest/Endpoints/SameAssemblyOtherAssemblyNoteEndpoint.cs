using ValidationTest.Endpoints;

public record TestObject(string Name);

public static class SameAssemblyOtherAssemblyNoteEndpoint
{
    public static bool InvokeGet([AsParameters] NoteOtherAssembly note) => Invoke(note);

    public static bool InvokeGetWithServices(ILoggerFactory loggerFactory, [AsParameters] NoteOtherAssembly note) => InvokeWithServices(loggerFactory, note);

    public static bool InvokePost(NoteOtherAssembly note) => Invoke(note);

    public static bool InvokePostWithServices(ILoggerFactory loggerFactory, NoteOtherAssembly note) => InvokeWithServices(loggerFactory, note);

    private static bool InvokeWithServices(ILoggerFactory loggerFactory, NoteOtherAssembly note)
    {
        ILogger logger = loggerFactory.CreateLogger(nameof(SameAssemblyOtherAssemblyNoteEndpoint));

        logger.LogInformation("...");

        return Invoke(note);
    }

    private static bool Invoke(NoteOtherAssembly note)
    {
        return note.Title != "Hello";
    }

    public static void Map(IEndpointRouteBuilder endpoints)
    {
        // ISSUE: Commenting out the endpoints below results in endpoints in other class
        //        libraries/assemblies not getting validation generated

        //endpoints.MapGet("/same-assembly-other-assembly-note", InvokeGet);

        //endpoints.MapGet("/same-assembly-other-assembly-note-with-services", InvokeGetWithServices);

        //endpoints.MapPost("/same-assembly-other-assembly-note", InvokePost);

        //endpoints.MapPost("/same-assembly-other-assembly-note-with-services", InvokePostWithServices);
    }
}
