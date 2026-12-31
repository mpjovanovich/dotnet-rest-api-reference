// ////////////////////////////////////////////////////////////
// CONFIGURE THE WEB APPLICATION
// ////////////////////////////////////////////////////////////
var builder = WebApplication.CreateBuilder(args);

// Gives us basic error handling; all that's needed for this project scope.
builder.Services.AddProblemDetails();

var app = builder.Build();

// ////////////////////////////////////////////////////////////
// CREATE AN INITIAL BIRD
// ////////////////////////////////////////////////////////////
// This is just a prototype in-memory store; we will later use a real database
var nextId = 1;
var birds = new List<Bird>
{
    // Fake some startup data
    new Bird(nextId++, "Eastern Bluebird", "Sialia sialis")
};

// ////////////////////////////////////////////////////////////
// GET ALL BIRDS
// ////////////////////////////////////////////////////////////
app.MapGet("/birds", () => Results.Ok(birds));

// ////////////////////////////////////////////////////////////
// GET BIRD BY ID
// ////////////////////////////////////////////////////////////
app.MapGet("/birds/{id}", (int id) =>
{
    var bird = birds.FirstOrDefault(b => b.Id == id);
    if (bird is null)
    {
        return Results.NotFound("Bird not found");
    }

    return Results.Ok(bird);
});

// ////////////////////////////////////////////////////////////
// CREATE BIRD
// ////////////////////////////////////////////////////////////
app.MapPost("/birds", (CreateBirdRequest request) =>
{
    // Check for empty required fields
    if (string.IsNullOrEmpty(request.CommonName) || string.IsNullOrEmpty(request.Species))
    {
        return Results.BadRequest("Bird common name and species cannot be empty");
    }

    // Check if bird unique constraints are met
    if (birds.Any(b => b.CommonName == request.CommonName || b.Species == request.Species))
    {
        return Results.Conflict("Bird common name and species must be unique");
    }

    var bird = new Bird(nextId++, request.CommonName, request.Species);
    birds.Add(bird);
    return Results.Created($"/birds/{bird.Id}", bird);
});

// ////////////////////////////////////////////////////////////
// START THE APPLICATION
// ////////////////////////////////////////////////////////////
app.Run("http://localhost:5001");

// ////////////////////////////////////////////////////////////
// DEFINE SUPPORTING RECORD TYPES
// ////////////////////////////////////////////////////////////
// Bird object
internal record Bird(int Id, string CommonName, string Species);

// Bird request shape
internal record CreateBirdRequest(string CommonName, string Species);
