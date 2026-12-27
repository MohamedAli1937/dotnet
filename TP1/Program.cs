var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();

app.UseRouting();

// Routage conventionnel de ByRelease (month optionnel, contraintes de type)
app.MapControllerRoute(
    name: "release",
    pattern: "Movie/released-conv/{year:int:length(4)}/{month:int:range(1,12)?}",
    defaults: new { controller = "Movie", action = "ByReleaseConvention" });

// Route par défaut ; les routes par attributs sont aussi prises en compte
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movie}/{action=Index}/{id?}");

app.Run();
