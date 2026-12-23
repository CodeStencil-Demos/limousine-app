using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infrastructure.Authentication;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Core.Interfaces;
using Application.DTOs;
using Application.Services;
using Application.Services.Implementation;
using Application.Validators;
using API;

var builder = WebApplication.CreateBuilder(args);
builder.AddLocalSettings(args);
builder.EnsureRequiredSettings();

builder.AddServiceDefaults();

// Only the client application may call the API from a browser (Cors:AllowedOrigins)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        policyBuilder => policyBuilder
            .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.AddHttpClient();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

// Add other services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // The Authorize button of the API documentation
    var bearer = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Sign in with POST /api/auth/login and paste the token from the response here.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", bearer);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearer] = [] });
});

// Add DbContext
builder.Services.AddDbContext<LimousineAppContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<LimousineAppContext>()
    .AddDefaultTokenProviders();

// Register repositories
builder.Services.AddScoped<IStateRepository, StateRepository>();
builder.Services.AddScoped<IMaintenanceTypeRepository, MaintenanceTypeRepository>();
builder.Services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
builder.Services.AddScoped<IServiceRateRepository, ServiceRateRepository>();
builder.Services.AddScoped<ILimousineRepository, LimousineRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IDriverRepository, DriverRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IServicingRepository, ServicingRepository>();
builder.Services.AddScoped<ITransactionRecordRepository, TransactionRecordRepository>();
builder.Services.AddScoped<ICustomerReviewRepository, CustomerReviewRepository>();
builder.Services.AddScoped<IViewVehicleAvailabilityRepository, ViewVehicleAvailabilityRepository>();

builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Register services
builder.Services.AddScoped<IStateService, StateServiceImplementation>();
builder.Services.AddScoped<IMaintenanceTypeService, MaintenanceTypeServiceImplementation>();
builder.Services.AddScoped<IPaymentMethodService, PaymentMethodServiceImplementation>();
builder.Services.AddScoped<IServiceRateService, ServiceRateServiceImplementation>();
builder.Services.AddScoped<ILimousineService, LimousineServiceImplementation>();
builder.Services.AddScoped<ICustomerService, CustomerServiceImplementation>();
builder.Services.AddScoped<IDriverService, DriverServiceImplementation>();
builder.Services.AddScoped<IAccountService, AccountServiceImplementation>();
builder.Services.AddScoped<IContractService, ContractServiceImplementation>();
builder.Services.AddScoped<IBookingService, BookingServiceImplementation>();
builder.Services.AddScoped<IServicingService, ServicingServiceImplementation>();
builder.Services.AddScoped<ITransactionRecordService, TransactionRecordServiceImplementation>();
builder.Services.AddScoped<ICustomerReviewService, CustomerReviewServiceImplementation>();
builder.Services.AddScoped<IViewVehicleAvailabilityService, ViewVehicleAvailabilityServiceImplementation>();

builder.Services.AddScoped<IAuthService, AuthServiceImplementation>();
builder.Services.AddScoped<IUserService, UserServiceImplementation>();
builder.Services.AddScoped<JwtTokenGenerator>();

// Configure JWT Authentication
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
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<UserDtoValidator>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add CORS before other middleware
app.UseCors();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.EnsureAdminRoleAsync();

app.Run();

