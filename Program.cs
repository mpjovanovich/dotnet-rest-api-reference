using DotnetRestApiReference.Features.Birds;
using DotnetRestApiReference.Features.Regions;
using DotnetRestApiReference.Shared;

// ////////////////////////////////////////////////////////////
// CONFIGURE THE WEB APPLICATION
// ////////////////////////////////////////////////////////////
var builder = WebApplication.CreateBuilder(args);

// Gives us basic error handling; all that's needed for this project scope.
builder.Services.AddProblemDetails();

// Registers the stores with the container. Singleton means that it creates one
// of each and shares it, which our in-memory stores need to keep their data.
builder.Services.AddSingleton<RegionStore>();
builder.Services.AddSingleton<BirdStore>();

var app = builder.Build();

// Serves the files in wwwroot, such as /images/northern-cardinal.jpg
app.UseStaticFiles();

// ////////////////////////////////////////////////////////////
// ADD STARTUP DATA
// ////////////////////////////////////////////////////////////
if (app.Environment.IsDevelopment())
{
    var regionStore = app.Services.GetRequiredService<RegionStore>();
    var birdStore = app.Services.GetRequiredService<BirdStore>();

    var east = regionStore.Add("Eastern United States");
    var central = regionStore.Add("Central United States");
    var west = regionStore.Add("Western United States");

    birdStore.Add("Northern Cardinal", "Cardinalis cardinalis", [east.Id, central.Id], "northern-cardinal.jpg");
    birdStore.Add("Mourning Dove", "Zenaida macroura", [east.Id, central.Id, west.Id], "mourning-dove.jpg");
}

// ////////////////////////////////////////////////////////////
// MAP EACH ROUTE TO ITS SLICE
// ////////////////////////////////////////////////////////////
// The container supplies the stores that each Handle method asks for.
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
