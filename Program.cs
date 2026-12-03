
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Middleware;
using PersonalFinanceAPI.Models;
using PersonalFinanceAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. DATABASE CONFIGURATION
// ==========================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is missing. Set it with dotnet user-secrets."
    );
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// ==========================================
// 2. DEPENDENCY INJECTION
// ==========================================

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<ITransferService, TransferService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IRecurringTransactionService, RecurringTransactionService>();
builder.Services.AddScoped<ISavingsGoalService, SavingsGoalService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddHostedService<FeatureBackgroundWorker>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
// ==========================================
// 3. JWT AUTHENTICATION
// ==========================================

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT Issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT Audience is missing.");

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT Key must contain at least 32 bytes."
    );
}

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme
)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        )
    };
});

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        }
    );
});


// ==========================================
// 4. AUTHORIZATION
// ==========================================

builder.Services.AddAuthorization();

// ==========================================
// 5. CONTROLLERS & OPENAPI
// ==========================================

builder.Services.AddControllers();

builder.Services.AddOpenApi();

// CORS: chỉ cho phép các origin trong Cors:AllowedOrigins (ví dụ domain frontend trên Vercel).
// Trên Railway đặt biến Cors__AllowedOrigins__0 = https://<app>.vercel.app
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173"];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});


builder.Services.AddSwaggerGen();
// ==========================================
// 6. BUILD APPLICATION
// ==========================================

var app = builder.Build();

if (app.Environment.IsProduction())
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
    await SystemCategorySeeder.SeedAsync(dbContext);

    var demoEmail = app.Configuration["DemoData:Email"];
    var demoPassword = app.Configuration["DemoData:Password"];

    if (string.IsNullOrWhiteSpace(demoEmail) != string.IsNullOrWhiteSpace(demoPassword))
    {
        throw new InvalidOperationException(
            "Set both DemoData:Email and DemoData:Password to seed the demo account."
        );
    }

    if (!string.IsNullOrWhiteSpace(demoEmail))
    {
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        await DemoDataSeeder.SeedAsync(
            dbContext,
            passwordHasher,
            logger,
            demoEmail,
            demoPassword!);
    }
    else
    {
        app.Logger.LogInformation(
            "Demo data seeding is disabled; set DemoData:Email and DemoData:Password to enable it.");
    }
}

// ==========================================
// 7. HTTP REQUEST PIPELINE
// ==========================================

// Chuyển exception thành mã HTTP phù hợp (400, 401, 500). Xem Middleware/ExceptionHandlingMiddleware.cs
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors();

// Authentication must run before Authorization
app.UseAuthentication();

app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();
