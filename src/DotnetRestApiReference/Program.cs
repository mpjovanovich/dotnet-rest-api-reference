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

if (app.Environment.IsDevelopment())
{
    DevelopmentData.Add(regionStore, birdStore);
}

// ////////////////////////////////////////////////////////////
// MAP EACH ROUTE TO ITS SLICE
// ////////////////////////////////////////////////////////////
// In the below code we "manually" pass the data stores to each handler.
app.MapGet("/birds", (long? regionId) => ListBirds.Handle(regionId, birdStore));
app.MapGet("/birds/{id}", (long id) => GetBird.Handle(id, birdStore, regionStore));
app.MapPost("/birds", (CreateBird.Request request) => CreateBird.Handle(request, birdStore, regionStore));
app.MapPut("/birds/{id}", (long id, UpdateBird.Request request) => UpdateBird.Handle(id, request, birdStore, regionStore));
app.MapDelete("/birds/{id}", (long id) => DeleteBird.Handle(id, birdStore));

app.MapGet("/regions", () => ListRegions.Handle(regionStore));
app.MapGet("/regions/{id}", (long id) => GetRegion.Handle(id, regionStore));
app.MapPost("/regions", (CreateRegion.Request request) => CreateRegion.Handle(request, regionStore));
app.MapPut("/regions/{id}", (long id, UpdateRegion.Request request) => UpdateRegion.Handle(id, request, regionStore));
app.MapDelete("/regions/{id}", (long id) => DeleteRegion.Handle(id, regionStore, birdStore));

// ////////////////////////////////////////////////////////////
// START THE APPLICATION
// ////////////////////////////////////////////////////////////
app.Run();
