var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
<<<<<<< HEAD
=======
Console.WriteLine("Hello, I'm Ryza!");
Console.WriteLine("Hello, I'm Sam!");
>>>>>>> 2172f62595a67bca1441413f93859cd87235c3c2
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
