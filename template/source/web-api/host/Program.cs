
// The entry point of the web API, written as top-level statements, which are the conventional entry point of an ASP.NET Core application; it builds
// the host, registers the controllers of the controllers layer, which the project file registers as an application part, and maps their routes, so a
// controller that is added to the controllers layer is served without any change here (see Architecture)
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

WebApplication app = builder.Build();
app.MapControllers();

await app.RunAsync();
