using DemoCompanion.Api.Data;
using DemoCompanion.Api.Repositories;
using DemoCompanion.Api.Services;
using DemoCompanion.Api.Services.WebHostToken;
using DemoCompanion.Models.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>();

if (jwtSettings is null)
    throw new InvalidOperationException("JWT-configuratie ontbreekt in appsettings.json");

builder.Services.AddSingleton(jwtSettings);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,

        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
    };
});

builder.Services.AddAuthorization();

// Add dependencies to the container
builder.Services.AddDbContextPool<DemoCompanionDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DemoCompanionConnection")));
builder.Services.AddApplicationServices();
builder.Services.AddDatabaseRepositories();
builder.Services.AddHttpClient<IWebHostTokenService, WebHostTokenService>();
builder.Services.AddControllers()
  .AddNewtonsoftJson(options =>
  {
      options.SerializerSettings.MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Error;
  });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "DemoCompanion API";
});
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DemoCompanionDbContext>();
    DatabaseSeeder.Seed(dbContext);
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();