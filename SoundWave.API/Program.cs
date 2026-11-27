using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SoundWave.Business;
using SoundWave.Business.Settings;
using SoundWave.DataAccess;
using SoundWave.DataAccess.Seed;
using SoundWave.Shared.Authorization;
using SoundWave.Shared.Enums;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 1. Katman servisleri
builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddBusiness();

// 2. appsettings + user-secrets içindeki "Jwt" bölümünü JwtSettings'e bağla
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
var jwt = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;

// 3. Bileklik kontrolü: gelen token'ı nasıl doğrulayacağız?
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,

            ValidateAudience = true,
            ValidAudience = jwt.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// 4. Kapı kuralları: her seviye için bir policy
builder.Services.AddAuthorization(options =>
{
    foreach (var level in Enum.GetValues<SubscriptionLevel>())
    {
        options.AddPolicy(
            SubscriptionPolicies.For(level),
            policy => policy.RequireRole(SubscriptionPolicies.RolesFor(level)));
    }
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await DataSeeder.SeedAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();   // ← önce "kimsin?"
app.UseAuthorization();    // ← sonra "girebilir misin?"

app.MapControllers();

app.Run();