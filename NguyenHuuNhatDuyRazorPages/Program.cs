using Microsoft.EntityFrameworkCore;
using NguyenHuuNhatDuy.BusinessLogic.Services;
using NguyenHuuNhatDuy.DataAccess.DAOs;
using NguyenHuuNhatDuy.DataAccess.Models;
using NguyenHuuNhatDuy.DataAccess.Repositories;
using NguyenHuuNhatDuyRazorPages.Hubs;

var builder = WebApplication.CreateBuilder(args);

// EF Core DbContext
builder.Services.AddDbContext<FUNewsManagementContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FUNewsManagement")));

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// DAOs (Scoped — tied to request/DbContext lifetime)
builder.Services.AddScoped<SystemAccountDAO>();
builder.Services.AddScoped<CategoryDAO>();
builder.Services.AddScoped<NewsArticleDAO>();
builder.Services.AddScoped<TagDAO>();

// Repositories (Scoped)
builder.Services.AddScoped<ISystemAccountRepository, SystemAccountRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<INewsArticleRepository, NewsArticleRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

// Services (Scoped)
builder.Services.AddScoped<ISystemAccountService, SystemAccountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<INewsArticleService, NewsArticleService>();
builder.Services.AddScoped<ITagService, TagService>();

// AdminConfigService as Singleton — reads appsettings.json once at startup;
// admin credentials never change during app lifetime, so Singleton avoids re-reading config per request.
builder.Services.AddSingleton<AdminConfigService>();

// SignalR
builder.Services.AddSignalR();

builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

// SignalR hub endpoint
app.MapHub<NewsHub>("/newsHub");

app.Run();
