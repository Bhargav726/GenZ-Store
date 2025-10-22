using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 32))
    ));

//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
//        options.JsonSerializerOptions.WriteIndented = true;
//    });


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3001") // your React frontend
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// using (var scope = app.Services.CreateScope())
// {
//     var services = scope.ServiceProvider;
//     var context = services.GetRequiredService<AppDbContext>();
//     var env = services.GetRequiredService<IWebHostEnvironment>();

//     context.Database.Migrate(); // or context.Database.Migrate();
//     DbInitializer.SeedFromJson(context, env); // Seed your mock data
// }

// 1. Developer exception page (for dev only)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts(); // Only for production
}

// 2. HTTPS redirection
app.UseHttpsRedirection();

// 3. Static files (must come before routing)
app.UseStaticFiles();

// 4. CORS (before routing!)
app.UseCors(); // If using named policy: app.UseCors("MyPolicy");

// 5. Routing
app.UseRouting();

// 6. Authorization (and optionally authentication if used)
app.UseAuthorization();

// 7. Endpoint mapping (controllers, Razor pages, etc.)
app.MapControllers();
// or app.MapDefaultControllerRoute(); if you're using conventional routing

//DbInitializer.Seed(app);

// 8. Run the app
app.Run();

