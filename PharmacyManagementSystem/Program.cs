using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Middleware;
using PharmacyManagementSystem.Repositories;
using PharmacyManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. (Dependency Injection Container)
// Dependency Injection (DI) allows us to register classes here and automatically pass them into Constructors later.

// 1. DbContext: The bridge between our C# code and the SQL Server Database.
// We register it so that any class can ask for `PharmacyDbContext` and get a connection to the DB.
builder.Services.AddDbContext<PharmacyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PharmacyDb")));

// 2. Repositories: The Data Access Layer.
// We use AddScoped so that a new instance is created once per HTTP Request.
// The Interface (e.g., IUserRepository) is the contract, and the Implementation (UserRepository) has the actual SQL logic.
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IDrugRepository, DrugRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ISalesRepository, SalesRepository>();

// 3. Services & Helpers: The Business Logic Layer.
// JwtHelper is AddSingleton because it only does math (crypto signing) and has no state, so one instance can be shared by everyone forever.
builder.Services.AddSingleton<JwtHelper>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDrugService, DrugService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ISalesService, SalesService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

// 4. Controllers
builder.Services.AddControllers();

// 5. JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? string.Empty;
var key = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

// 6. Swagger configuration for JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Pharmacy Management System API", Version = "v1" });

    // Add JWT Authentication support to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            System.Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline. (Middleware Pipeline)
// These run in order for every single incoming HTTP Request.

// 1. Global Exception Handler: Catches any crash in the program, prevents the server from stopping, 
// and returns a clean 500 JSON error message to the user instead of raw code.
app.UseMiddleware<GlobalExceptionHandler>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 2. Auth middleware: Validates the JWT Token on incoming requests.
// `UseAuthentication` answers "Who are you?" (verifies token signature).
// `UseAuthorization` answers "Are you allowed in?" (checks Roles).
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers(); // Maps incoming URLs (like /api/drugs) to the correct Controller logic.

// Ensure Database Migrations are applied (optional, can also be done via CLI)
using (var scope = app.Services.CreateScope())
{
    // var context = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
    // context.Database.Migrate(); 
}

app.Run();
