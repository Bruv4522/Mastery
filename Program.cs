using Mastery.Services;
using DotNetEnv;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<GroqService>(client =>
{
    client.BaseAddress = new Uri(
        "https://api.groq.com/openai/v1/");

    client.DefaultRequestHeaders.Add(
        "Authorization",
        $"Bearer {builder.Configuration["GROQ_API_KEY"]}");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
