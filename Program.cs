using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.ConnectionClass;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Middleware;
using PVNR_VETERINARY.Repos;
using PVNR_VETERINARY.Services;
using Serilog;
using System.ServiceModel;

var builder = WebApplication.CreateBuilder(args);




Log.Logger = new LoggerConfiguration()
    //.MinimumLevel.Information()             
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddControllersWithViews();
//builder.Services.AddSession();


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage);

        var response = new ErrorResponse
        {
            StatusCode = 400,
            Message = "Validation failed",
            Details = string.Join(", ", errors),
            TraceId = context.HttpContext.TraceIdentifier
        };

        return new BadRequestObjectResult(response);
    };
});


builder.Services.AddScoped<PGCHECK.PaymentReverificationSoapClient>(sp =>
{
    var binding = new BasicHttpBinding();
    var endpoint = new EndpointAddress("http://10.100.104.122/PaymentReverification.asmx");

    return new PGCHECK.PaymentReverificationSoapClient(binding, endpoint);
});

builder.Services.AddScoped<IConnectedService, ConnectedService>();


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
builder.Services.AddScoped<IIPAddressService, IPAddressService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IPaymentRepo, PaymentRepo>();
builder.Services.AddScoped<IAdmissionRepo, AdmissionRepo>();
builder.Services.AddScoped<IAdmissionService, AdmissionService>();
builder.Services.AddScoped<IPrintAdmissionRepo, PrintAdmissionRepo>();
builder.Services.AddScoped<IPrintAdmissionService, PrintAdmissionService>();
builder.Services.AddScoped<IAdmissionCorrectionsRepo, AdmissionCorrectionsRepo>();
builder.Services.AddScoped<IAdmissionCorrectionsService, AdmissionCorrectionsService>();
builder.Services.AddScoped<IEmailService,EmailService>();
builder.Services.AddScoped<ISMSService, SMSService>();



builder.Services.AddScoped<IWebOptionsRepo,
    WebOptionsRepo>();

builder.Services.AddScoped<IWebOptionsService,
    WebOptionsService>();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});


try
{
    var app = builder.Build();
    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseGlobalExceptionHandling();
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseForwardedHeaders(new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor
    });

    app.UseSerilogRequestLogging();

    app.UseHttpsRedirection();

    app.UseStaticFiles();

    app.UseRouting();

    app.UseSession();

    app.UseAuthentication();
    app.UseAuthorization();



    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=HomePage}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start");
}
finally
{
    Log.CloseAndFlush();
}
