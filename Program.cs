using MoviesMVC_MIST450.Data;
using MoviesMVC_MIST450.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MoviesDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MovieConnection")));

// Weather service registration
builder.Services.AddHttpClient<INOAAWeatherService, NOAAWeatherService>();

// Register the movie recommendation service
builder.Services.AddScoped<IMovieRecommendationService, MovieRecommendationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
