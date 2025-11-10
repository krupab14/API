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

// using Microsoft.AspNetCore.Mvc;
//
// var builder = WebApplication.CreateBuilder(args);
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();
//
// var app = builder.Build();
//
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI(options =>
//     {
//         options.DisplayRequestDuration(); // optional, just shows how long it took
//         options.DefaultModelsExpandDepth(-1); // hides schema models
//         options.ConfigObject.AdditionalItems["showExtensions"] = false;
//         options.ConfigObject.AdditionalItems["showCommonExtensions"] = false;
//         options.ConfigObject.AdditionalItems["supportedSubmitMethods"] = new[] { "get", "post" };
//     });
// }
//
// var students = new List<Student>();
//
// app.MapPost("/students", ([FromBody] Student student) =>
// {
//     students.Add(student);
//     return Results.Ok(new
//     {
//         message = "Data sent",
//         student
//     });
// });
//
// app.MapGet("/students", () =>
// {
//     return Results.Ok(new
//     {
//         message = "Data fetched",
//         students
//     });
// });
//
// app.UseStaticFiles();
// app.Run();
//
// record Student(string Name, string Enrollment, string Department, string Email);

/*-----------------------------SECOND APPROACH USING SWAGGER UI(ALL METHODS)-----------------------------*/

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
        options.DisplayRequestDuration();
        options.DefaultModelsExpandDepth(-1); // hides schema/models
    });
}

var students = new List<Student>();

// GET - all
app.MapGet("/students", () =>
{
    return Results.Ok(new
    {
        message = "All students fetched",
        students
    });
});

// GET - by id
app.MapGet("/students/{id:int}", (int id) =>
{
    if (id < 0 || id >= students.Count)
        return Results.NotFound(new { message = "Student not found" });

    return Results.Ok(students[id]);
});

// POST - add new
app.MapPost("/students", ([FromBody] Student student) =>
{
    students.Add(student);
    return Results.Created($"/students/{students.Count - 1}", new
    {
        message = "Student added",
        student
    });
});

// PUT - replace existing
app.MapPut("/students/{id:int}", (int id, [FromBody] Student updated) =>
{
    if (id < 0 || id >= students.Count)
        return Results.NotFound(new { message = "Student not found" });

    students[id] = updated;
    return Results.Ok(new
    {
        message = "Student fully updated",
        updated
    });
});

// PATCH - update partially
app.MapPatch("/students/{id:int}", (int id, [FromBody] StudentPatch patch) =>
{
    if (id < 0 || id >= students.Count)
        return Results.NotFound(new { message = "Student not found" });

    var existing = students[id];
    var updated = existing with
    {
        Name = patch.Name ?? existing.Name,
        Enrollment = patch.Enrollment ?? existing.Enrollment,
        Department = patch.Department ?? existing.Department,
        Email = patch.Email ?? existing.Email
    };
    students[id] = updated;
    return Results.Ok(new
    {
        message = "Student partially updated",
        updated
    });
});

// DELETE - remove
app.MapDelete("/students/{id:int}", (int id) =>
{
    if (id < 0 || id >= students.Count)
        return Results.NotFound(new { message = "Student not found" });

    var removed = students[id];
    students.RemoveAt(id);
    return Results.Ok(new
    {
        message = "Student deleted",
        removed
    });
});

app.UseStaticFiles();
app.Run();

record Student(string Name, string Enrollment, string Department, string Email);
record StudentPatch(string? Name, string? Enrollment, string? Department, string? Email);
