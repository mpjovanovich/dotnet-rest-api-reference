using DotnetRestApiReference.Features.Birds;
using DotnetRestApiReference.Features.Regions;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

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

// Scoped means that each request gets its own connection. The container closes
// it when the request ends.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddScoped(_ =>
{
    var connection = new SqliteConnection(connectionString);
    connection.Open();
    return connection;
});

var app = builder.Build();

// Serves the files in wwwroot, such as /images/northern-cardinal.jpg
app.UseStaticFiles();

// ////////////////////////////////////////////////////////////
// CREATE THE DATABASE TABLES
// ////////////////////////////////////////////////////////////
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    var schemaPath = Path.Combine(app.Environment.ContentRootPath, "Shared", "schema.sql");
    using var command = connection.CreateCommand();
    command.CommandText = File.ReadAllText(schemaPath);
    command.ExecuteNonQuery();
}

// ////////////////////////////////////////////////////////////
// ADD STARTUP DATA
// ////////////////////////////////////////////////////////////
if (app.Environment.IsDevelopment())
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    // The database keeps its data between runs, so only fill it when it is empty.
    using var countCommand = connection.CreateCommand();
    countCommand.CommandText = "SELECT COUNT(*) FROM regions";
    if (Convert.ToInt32(countCommand.ExecuteScalar()) == 0)
    {
        using var insertCommand = connection.CreateCommand();
        insertCommand.CommandText = """
            INSERT INTO regions (id, name) VALUES
                (1, 'Eastern United States'),
                (2, 'Central United States'),
                (3, 'Western United States');

            INSERT INTO birds (id, common_name, species, image_url) VALUES
                (1, 'Northern Cardinal', 'Cardinalis cardinalis', 'northern-cardinal.jpg'),
                (2, 'Mourning Dove', 'Zenaida macroura', 'mourning-dove.jpg');

            INSERT INTO bird_regions (bird_id, region_id) VALUES
                (1, 1), (1, 2),
                (2, 1), (2, 2), (2, 3);
            """;
        insertCommand.ExecuteNonQuery();
    }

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
