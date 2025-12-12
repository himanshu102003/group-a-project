using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// ADD THIS ??
builder.Services.AddControllers();

// DB
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Azure AD Auth
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// Role Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
    options.AddPolicy("TechnicianOnly", p => p.RequireRole("Technician"));
    options.AddPolicy("AdminOrTech", p => p.RequireRole("Admin", "Technician"));
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Inject roles middleware
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        var oid = context.User.FindFirst("oid")?.Value;
        var db = context.RequestServices.GetRequiredService<UserDbContext>();
        var user = db.Users.FirstOrDefault(u => u.azure_ad_id == oid);

        if (user != null)
        {
            var identity = context.User.Identity as ClaimsIdentity;
            identity?.AddClaim(new Claim(ClaimTypes.Role, user.role));
        }
    }
    await next();
});

// Map controllers
app.MapControllers();

app.MapGet("/", () => "API Running");

app.Run();
