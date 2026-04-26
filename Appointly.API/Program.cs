using Appointly.Infrastructure;
using Appointly.Infrastructure.Persistence.Seed;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controller ve model validasyonu icin MVC altyapisi.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Appointly API",
        Version = "v1",
        Description = "Appointly salon yonetimi ve randevu platformu API'si."
    });

    // JWT Bearer authentication Swagger'a tanimla.
    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Bearer {token} formatinda JWT giriniz.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Id = "Bearer",
            Type = ReferenceType.SecurityScheme
        }
    };
    options.AddSecurityDefinition("Bearer", scheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { scheme, Array.Empty<string>() }
    });
});

// Infrastructure katmani: EF Core, Identity, JWT, Tenant ve is servisleri.
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Swagger sadece gelistirme ortaminda etkin.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Tenant cozumleme middleware'i auth'tan once calismali.
app.UseTenantResolution();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Uygulama baslarken veritabanini migrate edip seed verisini yukle.
await DatabaseSeeder.SeedAsync(app.Services);

app.Run();

/// <summary>
/// Testler tarafindan gorulebilmesi icin Program sinifini public hale getirir.
/// </summary>
public partial class Program;
