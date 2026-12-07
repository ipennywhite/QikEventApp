using Common.Interfaces;
using DataAccess.Context;
using DataAccess.Repositories;
using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QikEventApp.Data;
using QikEventApp.Services.DocumentStorage;
using System.Security.Policy;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Existing Identity context from the MVC template
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register EventDbContext from the DataAccess project (Task 1 & Task 2)
builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register repository abstraction mapped to EF Core implementation (Task 2)
builder.Services.AddScoped<IEventRepository, EventDbRepository>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

// Task 3: Read DocumentStorageMode from appsettings.json ("NoSave" or "Hosted")
// and register the matching IDocumentStorage implementation before building the app.
string storageMode = builder.Configuration["DocumentStorageMode"] ?? "NoSave";
if (storageMode.Equals("Hosted", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IDocumentStorage, HostedDocumentStorage>();
}
else
{
    builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
}

// Note: Register EventDocumentFactory and DocumentGenerationService once those
// classes are added in Task 3 / Task 4 so the project compiles cleanly at each step.

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
```[cite: 1, 2]

Only register `EventDocumentFactory` and `DocumentGenerationService` on `builder.Services` once those files exist in your project so your build stays green[cite: 1]. Ready to move on to `DocumentGenerationService` and the **Task 4** Factory & Strategy classes next?using Common.Interfaces;
using DataAccess.Context;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QikEventApp.Data;
using QikEventApp.Services.DocumentStorage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Existing Identity context from the MVC template
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register EventDbContext from the DataAccess project (Task 1 & Task 2)
builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register repository abstraction mapped to EF Core implementation (Task 2)
builder.Services.AddScoped<IEventRepository, EventDbRepository>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

// Task 3: Read DocumentStorageMode from appsettings.json ("NoSave" or "Hosted")
// and register the matching IDocumentStorage implementation before building the app.
string storageMode = builder.Configuration["DocumentStorageMode"] ?? "NoSave";
if (storageMode.Equals("Hosted", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IDocumentStorage, HostedDocumentStorage>();
}
else
{
    builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
}

// Note: Register EventDocumentFactory and DocumentGenerationService once those
// classes are added in Task 3 / Task 4 so the project compiles cleanly at each step.

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
