using DotnetRestApiReference.Features.Birds;
using DotnetRestApiReference.Features.Regions;

// ////////////////////////////////////////////////////////////
// CONFIGURE THE WEB APPLICATION
// ////////////////////////////////////////////////////////////
var builder = WebApplication.CreateBuilder(args);

// Gives us basic error handling; all that's needed for this project scope.
builder.Services.AddProblemDetails();

var app = builder.Build();

// Serves the files in wwwroot, such as /images/northern-cardinal.jpg
app.UseStaticFiles();

// ////////////////////////////////////////////////////////////
// MAP EACH ROUTE TO ITS SLICE
// ////////////////////////////////////////////////////////////
app.MapGet("/birds", ListBirds.Handle);
app.MapGet("/birds/{id}", GetBird.Handle);
app.MapPost("/birds", CreateBird.Handle);
app.MapPut("/birds/{id}", UpdateBird.Handle);
app.MapDelete("/birds/{id}", DeleteBird.Handle);

app.MapGet("/regions", ListRegions.Handle);
app.MapGet("/regions/{id}", GetRegion.Handle);
app.MapPost("/regions", CreateRegion.Handle);
app.MapPut("/regions/{id}", UpdateRegion.Handle);
app.MapDelete("/regions/{id}", DeleteRegion.Handle);

// ////////////////////////////////////////////////////////////
// START THE APPLICATION
// ////////////////////////////////////////////////////////////
app.Run();
