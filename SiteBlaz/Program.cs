using Microsoft.EntityFrameworkCore;
using SiteBlaz;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<CartState>();
var connectionString = builder.Configuration.GetConnectionString("CoffeeDatabase")
    ?? throw new InvalidOperationException("ConnectionStrings:CoffeeDatabase is missing.");
builder.Services.AddDbContextFactory<AppContextCoffe>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Initial creation of a new local/demo database; never deletes existing data.
await using (var db = await app.Services
    .GetRequiredService<IDbContextFactory<AppContextCoffe>>().CreateDbContextAsync())
{
    await db.Database.EnsureCreatedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
