using CryptoTools.Extensions;
using NLog;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using AspNetCoreRateLimit;

var builder = WebApplication.CreateBuilder(args);

LogManager.Setup().LoadConfigurationFromFile(string.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));

builder.Services.ConfigureCors();
builder.Services.ConfigureProviders();
builder.Services.ConfigureServiceManager();
builder.Services.AddMemoryCache();
builder.Services.ConfigureRateLimitingOptions();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers((options) =>
{
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable = true;
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    options.CacheProfiles.Add("120SecondsDuration", new CacheProfile { Duration = 120 });
}).AddApplicationPart(typeof(Controllers.AssemblyReference).Assembly);

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseIpRateLimiting();
app.UseCors("CorsPolicy");

app.UseResponseCaching();

app.UseResponseWrappingMiddleware();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
