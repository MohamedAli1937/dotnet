using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
var services = builder.Services;

services.AddControllersWithViews();
services.AddDbContext<CatalogDbContext>(o => o.UseSqlServer(config.GetConnectionString("DefaultConnection")));
services.AddDbContext<RentalDbContext>(o => o.UseSqlServer(config.GetConnectionString("DefaultConnection2")));
services.AddDbContext<AppIdentityDbContext>(o => o.UseSqlServer(config.GetConnectionString("IdentityConnection")));

services.AddDefaultIdentity<ApplicationUser>(o => o.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();
services.AddRazorPages();
services.Configure<IdentityOptions>(o =>
{
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
});

services.AddScoped<IMovieRepository, MovieRepository>();
services.AddScoped<IGenericRepository<Movie>, MovieRepository>();
services.AddScoped<IGenericRepository<Genre>, CatalogRepository<Genre>>();
services.AddScoped<IGenericRepository<Rental>, RentalRepository<Rental>>();
services.AddScoped<IGenericRepository<Customer>, RentalRepository<Customer>>();
services.AddScoped<IGenericRepository<MembershipType>, RentalRepository<MembershipType>>();
services.Configure<MongoDbSettings>(config.GetSection("MongoDb"));
services.AddSingleton<IReviewRepository, ReviewRepository>();
services.AddScoped<IMovieService, MovieService>();
services.AddScoped<IRentalService, RentalService>();
services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.MapRazorPages().WithStaticAssets();

await IdentitySeed.RunAsync(app.Services, config);
app.Run();
