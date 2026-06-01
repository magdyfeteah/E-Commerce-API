using System.Text;
using System.Text.Json.Serialization;
using ECommerce.Data;
using ECommerce.Exceptions;
using ECommerce.Models.User;
using ECommerce.Services;
using ECommerce.Services.AuthService;
using ECommerce.Services.CartService;
using ECommerce.Services.JwtService;
using ECommerce.Services.OrderService;
using ECommerce.Services.PaymentService;
using ECommerce.Services.ProductService;
using ECommerce.Services.UserService;
using ECommerce.Validation;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;

namespace ECommerce
{
    public static class DI
    {
        public static IServiceCollection AddAppServices (
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddControllerWithJson()
                    .AddAppDbContext(configuration)
                    .AddJwtToken(configuration)
                    .AddScoped<AdminService>()
                    .AddScoped<CustomerService>()
                    .AddScoped<SellerService>()
                    .AddScoped<ProductService>()
                    .AddScoped<OrderService>()
                    .AddScoped<AuthService>()
                    .AddScoped<JwtService>()
                    .AddScoped<AdminProductService>()
                    .AddScoped<SellerProductService>()
                    .AddScoped<CartService>()
                    .AddSwagger()
                    .AddExceptionHandler<GlobalExceptionHandler>()
                    .AddProblemDetails()
                    .AddValidatorsFromAssemblyContaining<CreateCustomerValidator>()
                    .AddFluentValidationAutoValidation();
                
                services.AddHttpClient<PaymentService>();

            return services ;
        }

        private static IServiceCollection AddControllerWithJson(this IServiceCollection services)
        {
            services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition= JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(null , false));
            });
            return services;
        }

        private static IServiceCollection AddAppDbContext(this IServiceCollection services , IConfiguration configuration)
        {
            var connectionsString = configuration.GetConnectionString("Default");
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(connectionsString)
                .EnableSensitiveDataLogging();
            });
            return services;
        }

    public static IServiceCollection AddJwtToken(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSetting = configuration.GetSection("JwtSettings");
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true ,
                    ValidateLifetime =true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSetting["Issuer"],
                    ValidAudience = jwtSetting["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting["SecretKey"]!))
                };
            });

            return services;
        }

        public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "E-Commerce API",
                Version = "v1",
                Description = "API for managing customers, sellers, products, carts, orders, payments, and authentication.",
                Contact = new OpenApiContact
                {
                    Name = "Magdy Mahmoud"
                }
            });

            // JWT Authentication
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Enter JWT Token. Example: Bearer eyJhbGciOiJIUzI1NiIs...",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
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
                }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}
    }
