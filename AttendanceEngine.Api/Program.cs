using System.Reflection;
using System.Security.Claims;
using System.Text;
using AttendanceEngine.DataService.Data;
using AttendanceEngine.Services.Services;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AttendanceContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("PostgresConnection"),
        npgsqlOptions => npgsqlOptions.MigrationsAssembly("AttendanceEngine.DataService")
    )
);

builder.Services.AddOpenApi();
builder.Services.AddMemoryCache();
builder.Services.AddControllers();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174") // Vite default ports
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddScoped(typeof(IRepository<,>), typeof(RepositoryBase<,>));

builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IBroadcasterService, BroadcasterService>();
builder.Services.AddScoped<IClassroomService, ClassroomService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPhoneService, PhoneService>();
builder.Services.AddScoped<IRepeatingSessionService, RepeatingSessionService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<IStudentService, StudentService>();


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddHttpClient("FaceService", client =>
{
    var serviceUrl = builder.Configuration["FaceService:BaseUrl"];
    
    if(serviceUrl == null) throw new InvalidOperationException("FaceService:BaseUrl is not configured");
    client.BaseAddress = new Uri(serviceUrl);
});


builder.Services.AddDbContext<AttendanceContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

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
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured")))
    };

    options.Events = new JwtBearerEvents()
    {
        OnAuthenticationFailed = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(context.Exception, "Token validation failed");
                
            // Log specific validation errors
            if (context.Exception is SecurityTokenExpiredException)
                logger.LogWarning("Token expired");
            else if (context.Exception is SecurityTokenInvalidSignatureException)
                logger.LogWarning("Invalid token signature");
            else if (context.Exception is SecurityTokenInvalidIssuerException)
                logger.LogWarning("Invalid token issuer");
            else if (context.Exception is SecurityTokenInvalidAudienceException)
                logger.LogWarning("Invalid token audience");
                
            return Task.CompletedTask;
        },


        OnTokenValidated = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();

            // Log user identity details
            var identity = context.Principal.Identity as ClaimsIdentity;
            if (identity != null)
            {
                logger.LogInformation("User authenticated: {Name}", identity.Name);

                // Log all claims
                foreach (var claim in identity.Claims)
                {
                    logger.LogInformation("Claim: {Type} = {Value}", claim.Type, claim.Value);
                }

                // Log roles specifically
                var roles = identity.Claims
                    .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
                    .Select(c => c.Value);

                if (roles.Any())
                {
                    logger.LogInformation("User roles: {Roles}", string.Join(", ", roles));
                }
                else
                {
                    logger.LogWarning("No roles found for user");
                }
            }

            return Task.CompletedTask;
        },

    };

});

builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SMARTROLL - Attendance Engine API",
        Version = "v1",
        Description = "An API for managing attendance tracking in educational institutions",
    });
    
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
    
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});


var app = builder.Build();

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "SMARTROLL - Attendance API";
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Attendance Engine API v1");
        options.RoutePrefix = "docs";
        options.DocExpansion(DocExpansion.None);
        options.EnableFilter();
        options.DisplayRequestDuration();
    });
}

app.Run();
