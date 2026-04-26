// ============================================================
// Program.cs - The entry point of the entire application
// This is where we configure all services and the HTTP pipeline
// Think of this as the "setup file" before the app starts running
// ============================================================

using ekart.Services;
using ekart.Repositories;
using ekart.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ekart.Security;

// Step 1: Create the application builder
// This is the starting point - we use it to register all our services
var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------
// Step 2: Register Controllers
// This tells the app that we are using Controllers (like ProductController, UserController etc.)
// -------------------------------------------------------
builder.Services.AddControllers();

// -------------------------------------------------------
// Step 3: Add Swagger (API documentation UI)
// Swagger gives us a nice web page to test our API endpoints
// We also configure it to support JWT Bearer token input
// -------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swaggerOptions =>
{
    // Tell Swagger that our API uses Bearer token authentication
    swaggerOptions.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",         // The header name
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",              // The scheme type
        BearerFormat = "JWT",           // The format of the token
        In = Microsoft.OpenApi.Models.ParameterLocation.Header  // Token goes in the header
    });

    // Make Swagger send the token automatically with every request
    swaggerOptions.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// -------------------------------------------------------
// Step 4: Register Database Context
// AppDbContext is our connection to the SQL Server database
// We read the connection string from appsettings.json
// -------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Print the connection string to console so we can verify it during startup
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine("USING DB CONNECTION: " + connectionString);

// -------------------------------------------------------
// Step 5: Register Repositories (Data Access Layer)
// Repositories talk directly to the database
// We register them as Scoped - meaning one instance per HTTP request
// Format: AddScoped<Interface, Implementation>()
// -------------------------------------------------------
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();

// -------------------------------------------------------
// Step 6: Register Services (Business Logic Layer)
// Services contain the business rules and call the repositories
// -------------------------------------------------------
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ProductService>();       // ProductService has no interface yet
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IWalletService, WalletService>();

// -------------------------------------------------------
// Step 7: Register JWT Token Service
// This service is responsible for generating JWT tokens when a user logs in
// -------------------------------------------------------
builder.Services.AddScoped<JwtTokenService>();

// -------------------------------------------------------
// Step 8: Configure JWT Authentication
// This tells the app HOW to validate incoming JWT tokens
// When a request comes in with a Bearer token, this code checks if it is valid
// -------------------------------------------------------

// Read JWT settings from appsettings.json
var secretKey = builder.Configuration.GetValue<string>("JwtSettings:SecretKey")
    ?? throw new InvalidOperationException("JwtSettings:SecretKey is missing from appsettings.json");

builder.Services.AddAuthentication(options =>
{
    // Set JWT Bearer as the default authentication scheme
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(jwtOptions =>
{
    // Define the rules for validating a token
    jwtOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,              // Check that the token was issued by our app
        ValidateAudience = true,            // Check that the token is meant for our app
        ValidateLifetime = true,            // Check that the token has not expired
        ValidateIssuerSigningKey = true,    // Check that the token was signed with our secret key

        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],         // Expected issuer value
        ValidAudience = builder.Configuration["JwtSettings:Audience"],     // Expected audience value

        // Convert the secret key string into a security key object
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

        // ClockSkew = Zero means the token expires exactly at the expiry time (no extra buffer)
        ClockSkew = TimeSpan.Zero
    };
});

// -------------------------------------------------------
// Step 9: Build the application
// After registering all services, we build the app
// -------------------------------------------------------
var app = builder.Build();

// -------------------------------------------------------
// Step 10: Register Global Exception Middleware
// This must be FIRST in the pipeline so it catches ALL errors
// from any part of the application
// -------------------------------------------------------
app.UseMiddleware<ekart.Middleware.ExceptionMiddleware>();

// -------------------------------------------------------
// Step 11: Enable Swagger only in Development mode
// We don't want to expose the API docs in production
// -------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// -------------------------------------------------------
// Step 12: Configure the HTTP Request Pipeline (Middleware Order Matters!)
// The order here is important - each request passes through these in order
// -------------------------------------------------------

// Redirect HTTP requests to HTTPS for security
app.UseHttpsRedirection();

// Enable Authentication - reads and validates the JWT token from the request header
app.UseAuthentication();

// Enable Authorization - checks if the authenticated user has permission for the endpoint
app.UseAuthorization();

// Map all controller routes (e.g. api/products, api/users etc.)
app.MapControllers();

// Start the application
app.Run();
