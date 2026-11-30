var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
Console.WriteLine("Hello, I'm Ryza!");

Console.WriteLine("Hello, I'm Sam!");
Console.WriteLine("Hello, I'm Kyle Ashley!");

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
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
