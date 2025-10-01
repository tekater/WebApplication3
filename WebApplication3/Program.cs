/*var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
*/
using System;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// обработчики API
app.MapGet("/api", () => new
{
    Message = "server is running",
    NowTime = DateTime.UtcNow,
    ServerStartTime = Process.GetCurrentProcess().StartTime
});

app.MapGet("/api/ping", () => new
{
    Message = "pong",
    NowTime = DateTime.UtcNow,
});

app.MapGet("/api/days-to-new-year", () =>
{
    DateTime now = DateTime.UtcNow;
    DateTime newYearDay = new DateTime(now.Year + 1, 1, 1);
    TimeSpan diff = newYearDay - now;
    int daysToNewYear = diff.Days;
    return new
    {
        Today = $"{now:dd.MM.yyyy}",
        NewYear = $"{newYearDay:dd.MM.yyyy}",
        daysToNewYear = daysToNewYear
    };
});

app.MapGet("/api/info", () => new
{

    MachineName = Environment.MachineName,
    Platform = Environment.OSVersion.Platform.ToString(),
    version = Environment.OSVersion.Version,
    ProcName = Process.GetCurrentProcess().ToString()
});

app.Run();
