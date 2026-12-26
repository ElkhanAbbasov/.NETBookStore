using APP.Authentication.Services;
using APP.Domain;
using APP.Models;
using APP.Services;
using CORE.Authentication.Services;
using CORE.Services;
using CORE.Session.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register the application's DbContext dependency injection by sending Db instances
// to the injected service class constructors' DbContext or Db parameter, using SQLite
// with the connection string from appsettings.json.
builder.Services.AddDbContext<DbContext, Db>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(nameof(Db))));
// nameof(Db) = "Db" which is the class name.

builder.Services.AddScoped<IService<AuthorRequest, AuthorResponse>, AuthorService>();
builder.Services.AddScoped<IService<BookRequest, BookResponse>, BookService>();
builder.Services.AddScoped<IService<GenreRequest, GenreResponse>, GenreService>();

// Enables access to the current HttpContext from classes other than
// controllers such as services.
builder.Services.AddHttpContextAccessor();

// Authentication:
// CookieAuthService handles sign in and sign out operations using cookies.
builder.Services.AddScoped<ICookieAuthService, CookieAuthService>();

// AuthService handles log in, log out and register operations.
builder.Services.AddScoped<IAuthService, AuthService>();

// Cookie-based authentication configuration.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Path to redirect unauthenticated users.
        options.LoginPath = "/Login";
        // Path to redirect authenticated users without the required role.
        options.AccessDeniedPath = "/Login";
        // The authentication cookie expires after 1 hour.
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        // Resets the expiration time to keep active users signed in.
        options.SlidingExpiration = true;
    });

// Session:
// The session expires if there is no activity for 30 minutes.
builder.Services.AddSession(config =>
{
    config.IdleTimeout = TimeSpan.FromMinutes(30);
});

// SessionService handles session management.
builder.Services.AddScoped<SessionService>();

// BookSessionService handles favorite books management in the session.
builder.Services.AddScoped<BookSessionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentication must be before authorization so that [Authorize] works.
app.UseAuthentication();

app.UseAuthorization();

// Enable session middleware.
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
