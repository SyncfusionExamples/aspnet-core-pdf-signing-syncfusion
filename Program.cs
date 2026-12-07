using SignPDFDocumentswithDigitalCertificates.Services;
using Syncfusion.Licensing;

var builder = WebApplication.CreateBuilder(args);

// Add your license key here.
SyncfusionLicenseProvider.RegisterLicense("Valid License Key");

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IPdfSigningService, PdfSigningService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
