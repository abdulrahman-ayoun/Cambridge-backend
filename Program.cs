using System.Reflection;
using Cambridge.Api.Controllers;
using Cambridge.Api.Data;
using Cambridge.Api.DTOs;
using Cambridge.Api.Interfaces;
using Cambridge.Api.Services;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var development = builder.Environment.IsDevelopment();
var connection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection before starting.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connection));
builder.Services.AddScoped<IDiagnosticsService, DiagnosticsService>();
var mvc = builder.Services.AddControllers();
if (development)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddScoped<DevelopmentSeeder>();
}
else
{
    mvc.ConfigureApplicationPartManager(manager => manager.FeatureProviders.Add(new ExcludeDevelopment()));
}

var app = builder.Build();
app.UseExceptionHandler(handler => handler.Run(async context =>
{
    context.Response.StatusCode = 500;
    await context.Response.WriteAsJsonAsync(new HealthDto("Unable to process the request."));
}));
if (development)
{
    app.UseSwagger();
    app.UseSwaggerUI();
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (await db.Database.CanConnectAsync() && !(await db.Database.GetPendingMigrationsAsync()).Any())
        await scope.ServiceProvider.GetRequiredService<DevelopmentSeeder>().SeedAsync();
    else
        app.Logger.LogWarning("Seeding skipped. Check database availability and apply migrations.");
}
app.MapControllers();
app.Run();

internal sealed class ExcludeDevelopment : IApplicationFeatureProvider<ControllerFeature>
{
    public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature) =>
        feature.Controllers.Remove(typeof(DevelopmentController).GetTypeInfo());
}
