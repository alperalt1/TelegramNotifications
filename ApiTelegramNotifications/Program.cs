using System.Threading.Channels;
using ApiTelegramNotifications.Models;
using ApiTelegramNotifications.Services;
using ApiTelegramNotifications.Workers;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.Configure<TelegramOptions>(builder.Configuration.GetSection(TelegramOptions.SectionName));
builder.Services.AddSingleton(Channel.CreateUnbounded<ErrorPayload>());
builder.Services.AddHttpClient<iTelegramService, TelegramService>();
builder.Services.AddHostedService<TelegramQueueProcessor>();
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

