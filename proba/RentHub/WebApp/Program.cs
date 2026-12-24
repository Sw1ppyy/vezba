using BusinessLayer;
using DataLayer;
using WebApp.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// slojevi: stranica traži RentalService, a RentalService traži RentalRepository
builder.Services.AddScoped<RentalRepository>();
builder.Services.AddScoped<RentalService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
