using CourseRegistration.Api.Data;
using CourseRegistration.Api.Services;
using CourseRegistration.Api.Models;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register services BEFORE Build()
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<InMemoryDataStore>();
builder.Services.AddSingleton<EnrollmentService>();

var app = builder.Build();

// Seed demo learners
var store = app.Services.GetRequiredService<InMemoryDataStore>();

store.Learners.AddRange(new[]
{
    new Learner
    {
        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        Name = "Rahul",
        CompletedCourseCodes = new List<string> { "CS101" }
    },
    new Learner
    {
        Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
        Name = "Amit",
        CompletedCourseCodes = new List<string> { "CS101" }
    },
    new Learner
    {
        Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
        Name = "Ravi",
        CompletedCourseCodes = new List<string> { "CS101" }
    },
    new Learner
    {
        Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
        Name = "Mohit",
        CompletedCourseCodes = new List<string>()
    }
});

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
