using ValidationTest.Endpoints;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

WebApplication app = builder.Build();

app.UseHttpsRedirection();

SameAssemblyEndpoint.Map(app);

// ISSUE: Commenting out the endpoints in the Map method below results in endpoints in other class
//        libraries/assemblies not getting validation generated
SameAssemblyOtherAssemblyNoteEndpoint.Map(app);

OtherAssemblyEndpoint.Map(app);

app.Run();
