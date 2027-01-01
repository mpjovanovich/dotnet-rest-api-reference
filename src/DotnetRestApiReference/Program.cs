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

    DevelopmentData.Add(connection);
}

// ////////////////////////////////////////////////////////////
// MAP EACH ROUTE TO ITS SLICE
// ////////////////////////////////////////////////////////////
// The container supplies the connection that each Handle method asks for.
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
