using Microsoft.OpenApi.Models;
using Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Swashbuckle services for build-time generation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
  c.SwaggerDoc("v1", new OpenApiInfo { Title = "Server API", Version = "v1" });
});

// Custom services
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient("UnityLeague");

builder.Services.AddSingleton<IEventCache, MemoryEventCache>();
builder.Services.AddSingleton<IEventQueryService, EventQueryService>();

// Avoid starting background fetcher when generating Swagger to speed up build and prevent side effects
if (!builder.Environment.IsEnvironment("Swagger"))
{
  builder.Services.AddHostedService<EventFetchService>();
}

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