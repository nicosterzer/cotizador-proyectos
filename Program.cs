using CotizadorProyectos.Data;
using CotizadorProyectos.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ICocomoCalculator, CocomoCalculator>();
builder.Services.AddScoped<IProjectEstimateRepository, SqlProjectEstimateRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var repository = scope.ServiceProvider.GetRequiredService<IProjectEstimateRepository>();
    await repository.EnsureCreatedAsync();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Estimaciones}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
