using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SkillSnaps.Client;
using SkillSnaps.Client.Services;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;



var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7259/")
});

// 📦 Local storage for token persistence
builder.Services.AddBlazoredLocalStorage();

// 🔐 Auth services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthProvider>();
builder.Services.AddScoped<PortfolioUserService>();

// 🧭 Enable [Authorize] and role-based UI
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<SkillService>();
builder.Services.AddScoped<UserSessionService>();



await builder.Build().RunAsync();
