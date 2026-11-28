using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SoundWave.Shared.Authorization;
using SoundWave.Shared.Enums;
using SoundWave.WebUI.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 1. API'ye istek atacak HttpClient: her isteğe cookie'deki token'ı ekler
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BearerTokenHandler>();
builder.Services.AddHttpClient(AuthConstants.ApiClient, client =>
        client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!))
    .AddHttpMessageHandler<BearerTokenHandler>();

// 2. JWT doğrulama: token'ı header yerine cookie'den okur
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwt["Audience"],

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            // Her istekte token'ı cookie'den al
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies[AuthConstants.TokenCookie];
                return Task.CompletedTask;
            },

            // 401: giriş yapılmamış → Login sayfasına
            OnChallenge = context =>
            {
                context.HandleResponse();
                var returnUrl = Uri.EscapeDataString(context.Request.Path + context.Request.QueryString);
                context.Response.Redirect($"/Auth/Login?returnUrl={returnUrl}");
                return Task.CompletedTask;
            },

            // 403: admin olmayan /Admin'e girerse ana sayfaya,
            //      paketi yetmeyen şarkıya girerse Paket yükselt sayfasına
            OnForbidden = context =>
            {
                var target = context.Request.Path.StartsWithSegments("/Admin") ? "/" : "/Auth/AccessDenied";
                context.Response.Redirect(target);
                return Task.CompletedTask;
            }
        };
    });

// 3. Policy'ler (API'deki ile aynı)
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

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Area route'u default'tan ÖNCE olmalı: /Admin/Songs/Edit/5
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
