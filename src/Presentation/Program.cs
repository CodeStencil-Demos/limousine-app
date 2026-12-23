using Application.Mapping;
using Application.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using Presentation.Services.HttpClients;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Add MudBlazor services
builder.Services.AddMudServices();

// Address of the API: ApiBaseUrl in wwwroot/appsettings.json
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5138/"),
    Timeout = TimeSpan.FromSeconds(30)
});

// Add local storage
builder.Services.AddBlazoredLocalStorage();

// Add authentication services
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<IAuthService, AuthHttpClient>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

// Register HTTP Client services
builder.Services.AddScoped<IStateService, StateHttpClient>();
builder.Services.AddScoped<IMaintenanceTypeService, MaintenanceTypeHttpClient>();
builder.Services.AddScoped<IPaymentMethodService, PaymentMethodHttpClient>();
builder.Services.AddScoped<IServiceRateService, ServiceRateHttpClient>();
builder.Services.AddScoped<ILimousineService, LimousineHttpClient>();
builder.Services.AddScoped<ICustomerService, CustomerHttpClient>();
builder.Services.AddScoped<IDriverService, DriverHttpClient>();
builder.Services.AddScoped<IAccountService, AccountHttpClient>();
builder.Services.AddScoped<IContractService, ContractHttpClient>();
builder.Services.AddScoped<IBookingService, BookingHttpClient>();
builder.Services.AddScoped<IServicingService, ServicingHttpClient>();
builder.Services.AddScoped<ITransactionRecordService, TransactionRecordHttpClient>();
builder.Services.AddScoped<ICustomerReviewService, CustomerReviewHttpClient>();
builder.Services.AddScoped<IViewVehicleAvailabilityService, ViewVehicleAvailabilityHttpClient>();

builder.Services.AddScoped<IUserService, UserHttpClient>();

// Validator registrations
builder.Services.AddScoped<IValidator<StateDto>, StateDtoValidator>();
builder.Services.AddScoped<IValidator<MaintenanceTypeDto>, MaintenanceTypeDtoValidator>();
builder.Services.AddScoped<IValidator<PaymentMethodDto>, PaymentMethodDtoValidator>();
builder.Services.AddScoped<IValidator<ServiceRateDto>, ServiceRateDtoValidator>();
builder.Services.AddScoped<IValidator<LimousineDto>, LimousineDtoValidator>();
builder.Services.AddScoped<IValidator<CustomerDto>, CustomerDtoValidator>();
builder.Services.AddScoped<IValidator<DriverDto>, DriverDtoValidator>();
builder.Services.AddScoped<IValidator<AccountDto>, AccountDtoValidator>();
builder.Services.AddScoped<IValidator<ContractDto>, ContractDtoValidator>();
builder.Services.AddScoped<IValidator<BookingDto>, BookingDtoValidator>();
builder.Services.AddScoped<IValidator<ServicingDto>, ServicingDtoValidator>();
builder.Services.AddScoped<IValidator<TransactionRecordDto>, TransactionRecordDtoValidator>();
builder.Services.AddScoped<IValidator<CustomerReviewDto>, CustomerReviewDtoValidator>();
builder.Services.AddScoped<IValidator<ViewVehicleAvailabilityDto>, ViewVehicleAvailabilityDtoValidator>();
builder.Services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();

await builder.Build().RunAsync();
