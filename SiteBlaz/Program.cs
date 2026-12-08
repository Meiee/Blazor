using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
//using SiteBlaz.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
//builder.Services.AddSqlServer<SiteBlaz.Classes.AppContext>("Data Source = \"5.137.20.130, 25566\"; Initial Catalog = SiteMainBD; User ID = Adminsys; Password=13579; MultipleActiveResultSets=True;TrustServerCertificate=Yes");
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}


app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
