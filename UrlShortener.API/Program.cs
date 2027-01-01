using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Interfaces;
using UrlShortener.Application.Services;
using UrlShortener.Infrastructure.Data;
using UrlShortener.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<UrlShortenerDbContext>(options =>
options.UseNpgsql(connectionString));

builder.Services.AddScoped<IUrlRepository, UrlRepository>();

builder.Services.AddScoped<UrlCreationService>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var repository = provider.GetRequiredService<IUrlRepository>();

    var baseUrl = configuration["ShortUrl:BaseUrl"]
        ?? throw new InvalidOperationException("Short URL base URL is missing.");
    return new UrlCreationService(repository, baseUrl);
});

builder.Services.AddOpenApi();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
