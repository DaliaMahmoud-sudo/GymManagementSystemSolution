using GymManagementSystem.Contexts;
using GymManagementSystem.Repository;
using GymManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Services;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.Profiles;
using GymManagementSystem.DataSeeding;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<GymDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IPlanRepo, PlanRepo>();
builder.Services.AddScoped<IMembershipRepo, MembershipRepo>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IMemberRepo, MemberRepo>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
builder.Services.AddScoped<IMembershipService, MembershipService>();


builder.Services.AddAutoMapper(mapper=>mapper.AddProfile<MappingProfile>());

var app = builder.Build();

using var scope = app.Services.CreateScope() ;

var dbContext = scope.ServiceProvider.GetRequiredService<GymDBContext>();
var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

var pending= (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
if(pending.Count > 0)
{
    logger.LogInformation($"Applying {pending.Count} pending migrations...");
    await dbContext.Database.MigrateAsync();
    logger.LogInformation("Migrations applied successfully.");
}
else
{
    logger.LogInformation("No pending migrations found.");
}

//ar seedPath = @"D:\.net\GymManagementSystemSolution\GymManagementSystem\wwwroot\files\plans.json";
var seedPath= Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

await GymDataSeeding.SeedAsync(dbContext, seedPath, logger);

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
