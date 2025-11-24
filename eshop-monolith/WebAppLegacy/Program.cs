using Microsoft.EntityFrameworkCore;
using WebApp.Components;
using WebApp.Data;

var builder = WebApplication.CreateBuilder(args);

// If ASPNETCORE_URLS isn't provided (for example when launched under AppHost),
// bind to ephemeral ports to avoid collisions with the host or other services.
var configuredUrls = builder.Configuration["ASPNETCORE_URLS"];
if (string.IsNullOrWhiteSpace(configuredUrls))
{
    // Use 127.0.0.1 with port 0 so OS assigns an available port for both http and https.
    builder.WebHost.UseUrls("http://127.0.0.1:0", "https://127.0.0.1:0");
}

builder.AddServiceDefaults();

builder.Services.AddDbContext<EShopDbContext>(options =>
    options.UseInMemoryDatabase("EShopDB"));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.UseMigration();

app.Run();