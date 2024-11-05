using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using WebAPIProject.Services;
using SpotifyPrivate;
using WebAPIProject.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register your services
builder.Services.AddScoped<ISpotifyService, SpotifyService>();
builder.Services.AddScoped<IRatingService, RatingService>();
builder.Services.AddScoped<IGuidelinesService, GuidelinesService>();
builder.Services.AddScoped<ICommentGenerator, CommentGenerator>();

// Ensure that SpotifyPrivate.API is registered
builder.Services.AddSingleton<API>();

// Register IHttpClientFactory
builder.Services.AddHttpClient();

// Add logging services
builder.Services.AddLogging();

// Optional: Configure logging to console (useful for development)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add CORS services and define a policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        corsBuilder =>
        {
            corsBuilder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
        });
});

// Build the app
var app = builder.Build();

// Configure the HTTP request pipeline.

// Use routing
app.UseRouting();

// Use the CORS policy
app.UseCors("AllowAllOrigins");

// Use authorization if needed
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Run the app
app.Run();
