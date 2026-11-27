using System.Globalization;
using RescatApp.Web.Services;

// Números con punto decimal (12.5) sin importar el idioma del sistema
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Sesión: guarda el token y los datos del usuario que inició sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// Cliente HTTP hacia el backend: la URL base sale de appsettings.json
builder.Services.AddHttpClient<ApiService>(cliente =>
    cliente.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]!));

var app = builder.Build();

// Cualquier error no controlado (por ejemplo, la API apagada) muestra la página de error
app.UseExceptionHandler("/Home/Error");
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
