using DotnetShowcase.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
		
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();
app.MapGet("/health", () => Results.Ok(new {status = "healthy"}));

app.MapGet("/city-requests", async (AppDbContext db, CancellationToken cancellationToken) =>
    await db.CityRequests
        .OrderByDescending(request => request.Id)
        .ToListAsync(cancellationToken));

app.MapPost("/city-requests", async (
    CreateCityRequest request,
    AppDbContext db,
    CancellationToken cancellationToken) =>
{
    var cityRequest = new CityRequest
    {
        Title = request.Title
    };

    db.CityRequests.Add(cityRequest);
    await db.SaveChangesAsync(cancellationToken);

    return Results.Created($"/city-requests/{cityRequest.Id}", cityRequest);
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

record CreateCityRequest(string Title);