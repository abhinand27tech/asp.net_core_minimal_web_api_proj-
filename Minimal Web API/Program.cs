using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ✅ GET /api/greet?name=Abhinand
app.MapGet("/api/greet", ([FromQuery] string name) =>
{
    if (string.IsNullOrWhiteSpace(name))
    {
        return Results.BadRequest(new { message = "Name is required." });
    }

    return Results.Ok(new { message = $"Hello, {name}!" });
});

// ✅ POST /api/user
app.MapPost("/api/user", ([FromBody] User user) =>
{
    if (string.IsNullOrWhiteSpace(user.Name) || user.Age <= 0)
    {
        return Results.BadRequest(new { message = "Invalid user data." });
    }

    return Results.Created($"/api/user/{user.Name}", new
    {
        message = "User created successfully!",
        user
    });
});


// Redirect root "/" to Swagger UI
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});


app.Run();

// ✅ User model
public record User(string Name, int Age);
