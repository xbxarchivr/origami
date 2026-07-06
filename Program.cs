using Origami.Controllers.Web;

var builder = WebApplication.CreateBuilder(args);
IConfiguration configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
builder.Services.AddControllers();
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseDeveloperExceptionPage();
app.UseHsts();
app.UseHttpsRedirection();
app.UseFileServer(enableDirectoryBrowsing: true);
app.MapControllers();
app.MapRazorPages();

app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.Run();