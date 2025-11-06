using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// variable to store message temporarily
string? message = null;

// serve the HTML frontend
app.UseDefaultFiles();
app.UseStaticFiles();

// endpoint to receive message from frontend
app.MapPost("/send", async (HttpContext context) =>
{
    using var reader = new StreamReader(context.Request.Body);
    message = await reader.ReadToEndAsync();
    return Results.Ok($"Message received: {message}");
});

// endpoint to send back the message
app.MapGet("/receive", () =>
{
    return string.IsNullOrEmpty(message)
        ? Results.Ok("No message yet!")
        : Results.Ok($"Stored message: {message}");
});

app.Run();