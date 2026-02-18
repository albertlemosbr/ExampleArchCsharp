using ExclusiveApi.Application.Abstractions;
using ExclusiveApi.Application.UseCases.Banners;
using ExclusiveApi.Infrastructure.Persistence;
using ExclusiveApi.Infrastructure.Repositories;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();
    
// Add Services
builder.Services.AddScoped<GetBannersUseCase>();

// Add Repositories
builder.Services.AddScoped<IBannerRepository, BannerRepository>();

var connectionString = Environment.GetEnvironmentVariable("SqlConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Build().Run();
