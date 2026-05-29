using ChaosKupidon.Server.Hubs;
using ChaosKupidon.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<CupidService>();

var app = builder.Build();

app.MapHub<CupidHub>("/cupidHub");

app.Run();