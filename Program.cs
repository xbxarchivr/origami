using Origami.Controllers.Web;

var builder = WebApplication.CreateBuilder(args);
IConfiguration configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddControllers().AddJsonOptions(options =>
{
   options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "application/octet-stream"
});
app.UseDeveloperExceptionPage();
app.UseHsts();
app.UseStatusCodePagesWithReExecute("/Error/{0}");
app.MapControllers();
app.MapRazorPages();

app.Run();