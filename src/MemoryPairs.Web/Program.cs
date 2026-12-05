using MemoryPairs.Components;
using MemoryPairs.Services;
using MemoryPairs.Web;
using MemoryPairs.Web.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Render (and most container hosts) hand the port in through PORT.
string? port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// The game itself: identical types the phone build runs.
builder.Services.AddSingleton<IStageGenerator, StageGenerator>();
builder.Services.AddSingleton<IScoreService, ScoreService>();
builder.Services.AddSingleton<IGameEngine, GameEngine>();

// Per-browser services (one Blazor circuit each).
builder.Services.AddScoped<MeadowState>();
builder.Services.AddScoped<IProfileService>(s => s.GetRequiredService<MeadowState>());
builder.Services.AddScoped<ISettingsService>(s => s.GetRequiredService<MeadowState>());
builder.Services.AddScoped<Words>();
builder.Services.AddScoped<IStorageService, WebStorage>();
builder.Services.AddScoped<IAudioService, WebDevice>();
builder.Services.AddScoped<IThemeService, WebDevice>();
builder.Services.AddScoped<IBackupService, WebBackup>();

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}

// Serve the Blazor framework files and wwwroot through the static asset manifest, which is the only
// path that also works outside Development (a plain UseStaticFiles leaves _framework/* 404ing).
app.MapStaticAssets();

// Blazor adds frame-busting headers by default; the app is meant to be embeddable (preview panes,
// iframes in a family page), and it carries its own CSP, so drop them.
app.Use((context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers.Remove("X-Frame-Options");
        context.Response.Headers.Remove("Content-Security-Policy");
        return Task.CompletedTask;
    });
    return next();
});
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(Routes).Assembly);
app.Run();
