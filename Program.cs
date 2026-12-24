using IlaydaTechBlog.Data;
using IlaydaTechBlog.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// "dotnet run -- hash-password": admin parolasının hash'ini üretir
if (args is ["hash-password"])
{
    Console.Write("Yeni admin parolasi: ");
    var password = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(password))
    {
        Console.Error.WriteLine("Parola bos olamaz.");
        return;
    }

    Console.WriteLine(new PasswordHasher<AdminLoginViewModel>()
        .HashPassword(new AdminLoginViewModel(), password));
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IPasswordHasher<AdminLoginViewModel>, PasswordHasher<AdminLoginViewModel>>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();

    context.Database.Migrate();
    SeedData.Initialize(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();