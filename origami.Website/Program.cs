using Amazon.Runtime.Internal.Util;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using origami.Application.Services;
using origami.Helpers;
using origami.Infrastructure.Persistence;
using origami.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
IConfiguration configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddControllers().AddJsonOptions(options =>
{
   options.JsonSerializerOptions.PropertyNamingPolicy = null;
});
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Configuration.AddUserSecrets<Program>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddAuthentication(RoblosecurityAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, RoblosecurityAuthenticationHandler>(
        RoblosecurityAuthenticationHandler.SchemeName, null);
builder.Services.AddHttpClient();
builder.Services.AddSession();
builder.Services.AddCors(p => p.AddPolicy("production", b =>
{
    b.SetIsOriginAllowed(origin =>
    {
        var uri = new Uri(origin);
        return uri.Host.EndsWith(".origami.fyi", StringComparison.OrdinalIgnoreCase)
               || uri.Host.Equals("origami.fyi", StringComparison.OrdinalIgnoreCase);
    })
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
}));
builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAssetService>(provider =>
{
    var env = provider.GetRequiredService<IWebHostEnvironment>();
    var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
    var configuration = provider.GetRequiredService<IConfiguration>();
    var cache = provider.GetRequiredService<HybridCache>();
    return new AssetService(httpClientFactory, configuration, env.WebRootPath, cache);
});
builder.Services.AddScoped<IRenderService, RenderService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IS3Storage, S3Storage>();
builder.Services.AddScoped<IRenderRepository, RenderRepository>();
builder.Services.AddHybridCache();

var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "application/octet-stream"
});
app.UseCors("production");
app.UseHsts();
app.UseStatusCodePagesWithReExecute("/Error/{0}");
app.Use(async (context, next) =>
{
    if (context.Request.Path.Value is string path &&
        path.StartsWith("//"))
    {
        context.Request.Path = path[1..];
    }

    await next();
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
app.MapControllers();
app.MapRazorPages();
app.Run();