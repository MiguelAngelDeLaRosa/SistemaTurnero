using Turnero.Web.Components;
using Turnero.Web.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Cliente de la API. En Interactive Server las llamadas salen de este servidor, no del navegador,
// por eso la API no necesita CORS
builder.Services.AddHttpClient<TurneroApiClient>(Cliente =>
{
    Cliente.BaseAddress = new Uri(builder.Configuration["Api:UrlBase"]
        ?? throw new InvalidOperationException("Falta configurar Api:UrlBase en appsettings.json"));
    // Una pantalla no debe quedarse congelada si la API tarda en responder
    Cliente.Timeout = TimeSpan.FromSeconds(10);
});

// Una conexión al Hub por circuito (pestaña)
builder.Services.AddScoped<TurnosTiempoReal>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
