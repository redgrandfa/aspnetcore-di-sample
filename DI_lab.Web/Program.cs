using DI_lab.Core;
using DI_lab.Web;
using Microsoft.AspNetCore.Mvc;

DemoRunner.Run();


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(); // for Injection via razor page
builder.Services.AddScoped<I1, C1>();
var app = builder.Build();

// Injection via method parameter
app.MapGet("/", ([FromServices] I1 service) =>
{
    service.ShowId();
    return "Used I1 via method parameter injection.";
});

app.MapRazorPages(); // for Injection via razor page
app.Run();
