using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DCLData;
using DCLData.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<DCLData.Services.ICustomerService, DCLData.Services.CustomerService>();
builder.Services.AddScoped<DCLData.Services.IPermitService, DCLData.Services.PermitService>();
builder.Services.AddScoped<DCLData.Services.IInvoiceService, DCLData.Services.InvoiceService>();
builder.Services.AddScoped<DCLData.Services.IPaymentService, DCLData.Services.PaymentService>();
builder.Services.AddScoped<DCLData.Services.ISurveyService, DCLData.Services.SurveyService>();
builder.Services.AddScoped<DCLData.Services.IViolationService, DCLData.Services.ViolationService>();
builder.Services.AddScoped<DCLData.Services.IOwnershipService, DCLData.Services.OwnershipService>();
builder.Services.AddScoped<DCLData.Services.IRegularPermitDetailService, DCLData.Services.RegularPermitDetailService>();

// Initialize DNRUtil with configuration
DNRUtil.Initialize(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
