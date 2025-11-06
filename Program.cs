/*using Microsoft.AspNetCore.Builder;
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

app.Run();*/

/*-----------------------------SECOND APPROACH USING SWAGGER UI-----------------------------*/

using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DisplayRequestDuration(); // optional, just shows how long it took
        options.DefaultModelsExpandDepth(-1); // hides schema models
        options.ConfigObject.AdditionalItems["showExtensions"] = false;
        options.ConfigObject.AdditionalItems["showCommonExtensions"] = false;
        options.ConfigObject.AdditionalItems["supportedSubmitMethods"] = new[] { "get", "post" };
    });
}

var students = new List<Student>();

app.MapPost("/students", ([FromBody] Student student) =>
{
    students.Add(student);
    return Results.Ok(new
    {
        message = "Data sent",
        student
    });
});

app.MapGet("/students", () =>
{
    return Results.Ok(new
    {
        message = "Data fetched",
        students
    });
});

app.UseStaticFiles();
app.Run();

record Student(string Name, string Enrollment, string Department, string Email);
