using DotnetRestApiReference.Features.Birds;
using DotnetRestApiReference.Features.Regions;
using DotnetRestApiReference.Shared;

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
// CREATE THE DATA STORES
// ////////////////////////////////////////////////////////////
// These data stores are injected (passed in as parameters) to the endpoint handlers
var regionStore = new RegionStore();
var birdStore = new BirdStore();

// Fake some startup data
if (app.Environment.IsDevelopment())
{
    var east = regionStore.Add("Eastern United States");
    var central = regionStore.Add("Central United States");
    var west = regionStore.Add("Western United States");

    birdStore.Add("Northern Cardinal", "Cardinalis cardinalis", [east.Id, central.Id], "northern-cardinal.jpg");
    birdStore.Add("Mourning Dove", "Zenaida macroura", [east.Id, central.Id, west.Id], "mourning-dove.jpg");
}

// ////////////////////////////////////////////////////////////
// MAP EACH ROUTE TO ITS SLICE
// ////////////////////////////////////////////////////////////
// Each lambda passes its slice the stores that it needs.
app.MapGet("/birds", (int? regionId) => ListBirds.Handle(regionId, birdStore));
app.MapGet("/birds/{id}", (int id) => GetBird.Handle(id, birdStore, regionStore));
app.MapPost("/birds", (CreateBird.Request request) => CreateBird.Handle(request, birdStore, regionStore));
app.MapPut("/birds/{id}", (int id, UpdateBird.Request request) => UpdateBird.Handle(id, request, birdStore, regionStore));
app.MapDelete("/birds/{id}", (int id) => DeleteBird.Handle(id, birdStore));

app.MapGet("/regions", () => ListRegions.Handle(regionStore));
app.MapGet("/regions/{id}", (int id) => GetRegion.Handle(id, regionStore));
app.MapPost("/regions", (CreateRegion.Request request) => CreateRegion.Handle(request, regionStore));
app.MapPut("/regions/{id}", (int id, UpdateRegion.Request request) => UpdateRegion.Handle(id, request, regionStore));
app.MapDelete("/regions/{id}", (int id) => DeleteRegion.Handle(id, regionStore, birdStore));

// ////////////////////////////////////////////////////////////
// START THE APPLICATION
// ////////////////////////////////////////////////////////////
app.Run();
