using E_CommerceOrderManagement.APIs.Data;
using E_CommerceOrderManagement.APIs.Middleware;
using E_CommerceOrderManagement.Core.Auth;
using E_CommerceOrderManagement.Repository.Data;
using E_CommerceOrderManagement.Repository.Interfaces;
using E_CommerceOrderManagement.Repository.Repositories;
using E_CommerceOrderManagement.Service.Interfaces;
using E_CommerceOrderManagement.Service.Mapping;
using E_CommerceOrderManagement.Service.Services;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using System.Security.Claims;
using System.Text;

namespace E_CommerceOrderManagement.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Services
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            // Database
            builder.Services.AddDbContext<StoreContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // Repositories / UnitOfWork
            builder.Services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // AutoMapper
            builder.Services.AddAutoMapper(
                cfg => { },
                typeof(MappingProfile));

            // Application Services
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IDiscountService, DiscountService>();

            // Authentication Services
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

            // JWT Configuration
            var jwtSettings = builder.Configuration.GetSection("Jwt");

            var secretKey = jwtSettings["Key"]
                ?? throw new InvalidOperationException("JWT Secret Key is missing.");

            var issuer = jwtSettings["Issuer"]
                ?? throw new InvalidOperationException("JWT Issuer is missing.");

            var audience = jwtSettings["Audience"]
                ?? throw new InvalidOperationException("JWT Audience is missing.");

            if (Encoding.UTF8.GetByteCount(secretKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT Secret Key must be at least 32 bytes long.");
            }

            var key = Encoding.UTF8.GetBytes(secretKey);

            // Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    ValidateIssuer = true,
                    ValidIssuer = issuer,

                    ValidateAudience = true,
                    ValidAudience = audience,

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    NameClaimType = ClaimTypes.NameIdentifier,
                    RoleClaimType = ClaimTypes.Role
                };
            });

            // Authorization
            builder.Services.AddAuthorization();

            // Swagger + JWT Bearer Authentication
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token."
                });

                options.AddSecurityRequirement(document =>
                   new OpenApiSecurityRequirement
                   {
                       [new OpenApiSecuritySchemeReference("Bearer", document)] =
                           new List<string>()
                   });
            });

            var app = builder.Build();

            // Database Migration
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                var logger = services.GetRequiredService<ILogger<Program>>();

                try
                {
                    var dbContext =
                        services.GetRequiredService<StoreContext>();

                    await dbContext.Database.MigrateAsync();

                    logger.LogInformation(
                        "Database migrations applied successfully.");
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "An error occurred while applying database migrations.");

                    throw;
                }
            }

            // Admin Seeding
            await AdminSeeder.SeedAsync(app.Services);

            // Middleware Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
