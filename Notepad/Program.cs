using Microsoft.EntityFrameworkCore;
using Notepad.Context;
using Notepad.Models;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<NoteContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("NoteContext"),
        new MySqlServerVersion(new Version(9, 0, 0))
    ));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notes}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
