using Common.Interfaces;
using DataAccess.Context;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QikEventApp.Data;
using QikEventApp.Services.DocumentGeneration;
using QikEventApp.Services.DocumentStorage;
using QuestPDF.Infrastructure;
using System.Security.Policy;

// Configure QuestPDF license before creating or generating PDFs
QuestPDF.Settings.License = LicenseType.Community;
// Set the default font family for all PDF documents
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
// Register ApplicationDbContext for Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
// Register EventDbContext for event-related data
builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseSqlServer(connectionString));
// Register EventDbRepository for IEventRepository
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
// Configure Identity services with default settings and link to ApplicationDbContext
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
// Add Razor Pages support
builder.Services.AddControllersWithViews();

// Register IEventRepository with EF Core EventDbRepository
builder.Services.AddScoped<IEventRepository, EventDbRepository>();

// Switch IDocumentStorage based on DocumentStorageMode in appsettings.json
string storageMode = builder.Configuration["DocumentStorageMode"] ?? "NoSave";
if (storageMode.Equals("Hosted", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IDocumentStorage, HostedDocumentStorage>();
}
else
{
    builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
}

// Register Factory and DocumentGenerationService
builder.Services.AddScoped<EventDocumentFactory>();
builder.Services.AddScoped<DocumentGenerationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Events}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
