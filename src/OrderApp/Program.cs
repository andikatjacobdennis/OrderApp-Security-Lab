using Azure.Identity;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.FeatureManagement;
using OrderApp.Discounts;

var builder = WebApplication.CreateBuilder(args);

// In Azure, feature flags come from Azure App Configuration, read with the app's own identity (no secret).
// On your PC there is no endpoint, so the flags in appsettings.json are used.
// optional: true means the app still starts if the flags cannot be read. Every flag is then off.
string? appConfig = builder.Configuration["AppConfig:Endpoint"];
string label = builder.Configuration["AppConfig:Label"] ?? LabelFilter.Null;
if (!string.IsNullOrEmpty(appConfig))
{
    builder.Configuration.AddAzureAppConfiguration(options => options
        .Connect(new Uri(appConfig), new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned))
        .ConfigureStartupOptions(startup => startup.Timeout = TimeSpan.FromSeconds(15))
        .UseFeatureFlags(flags =>
        {
            flags.Select(KeyFilter.Any, label);
            flags.SetRefreshInterval(TimeSpan.FromSeconds(30));
        }), optional: true);
    builder.Services.AddAzureAppConfiguration();
}
builder.Services.AddFeatureManagement();
builder.Services.AddControllers();

var app = builder.Build();
if (!string.IsNullOrEmpty(appConfig))
{
    app.UseAzureAppConfiguration();
}

// The home page shows a banner when the Banner flag is on.
app.MapGet("/", async (IFeatureManager features) =>
    await features.IsEnabledAsync("Banner")
        ? "OrderApp. This week only: 10% off every order!"
        : "OrderApp");

// /total?amount=100 returns the total after the discount: 90
app.MapGet("/total", (decimal amount) => Discount.Apply(amount));

// Which build is running here: set by the pipeline.
app.MapGet("/version", () => builder.Configuration["APP_VERSION"] ?? "local");

app.MapControllers();

app.Run();
