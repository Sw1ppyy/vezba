using BusinessLayer;
using DataLayer;
using WebApp.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// slojevi: stranica traži ReservationService, a ReservationService traži ReservationRepository
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<ReservationService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
