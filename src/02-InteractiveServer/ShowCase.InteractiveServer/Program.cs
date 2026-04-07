using Microsoft.AspNetCore.Components.Server.Circuits;
using ShowCase.InteractiveServer.Components;
using ShowCase.InteractiveServer.Services;
using ShowCase.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Servizi Scoped (per circuito SignalR)
builder.Services.AddScoped<CounterState>();
builder.Services.AddScoped<CircuitEventTracker>();
builder.Services.AddScoped<CircuitHandler, ShowCaseCircuitHandler>();
builder.Services.AddScoped<IProductService, ProductService>();

// Servizi Singleton (globali, thread-safe)
builder.Services.AddSingleton<ISingletonCounter, SingletonCounter>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
