using Claims.Api.Data;
using Claims.Api.Endpoints;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Claims.Api.Messaging;

var builder = WebApplication.CreateBuilder(args);

// 1. Register services (before Build)
builder.Services.AddDbContext<ClaimsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ClaimsDb")));

builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ClaimEventPublisher>();
builder.Services.AddHostedService<ClaimNotificationConsumer>();

// 2. Build the app
var app = builder.Build();

// 3. Configure the pipeline and routes (after Build)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapClaimEndpoints();

app.MapDashboardEndpoints();

app.Run();