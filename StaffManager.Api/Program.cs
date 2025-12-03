using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StaffManager.Core.Models;
using StaffManager.Infrastructure.Data;
using System.Security.Claims;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Configurar Serialização JSON (CRUCIAL!) ---
// Isso faz o C# enviar JSON em snake_case,
// exatamente como o frontend (script.js) espera.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
});

// --- 2. Configurar CORS (CRUCIAL!) ---

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        
        // exata de onde o 'index.html' será servido.
        policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500", "http://127.0.0.1:5500")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // MUITO IMPORTANTE para enviar/receber cookies
    });
});

// --- 3. Configurar Banco de Dados (Injeção de Dependência) ---
// Lê a "DefaultConnection" do 'appsettings.json' e registra o AppDbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention() 
);
// --- 4. Configurar Autenticação por Cookie (Equivalente ao Flask-Login) ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "staff_app_auth_cookie";
        options.Cookie.HttpOnly = true;

      
        // Isso é necessário porque o frontend (http) e backend (https)
        // estão em sites/protocolos diferentes.
        // "None" permite que o cookie seja enviado em requisições cross-site.
        options.Cookie.SameSite = SameSiteMode.None;
        // "None" SÓ FUNCIONA se o cookie for "Secure" (HTTPS).
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        

        // Isso impede o redirecionamento para uma página de login (comportamento de site)
        // e, em vez disso, retorna 401 (comportamento de API), como o script.js espera.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

// --- 5. Configurar Autorização (Políticas baseadas em Roles) ---
builder.Services.AddAuthorization(options =>
{
    // Define "regras" que podemos usar nos Controllers
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Administrador"));
    options.AddPolicy("GestorOrAdmin", policy => policy.RequireRole("Administrador", "Gestor"));
});

// --- 6. Adicionar Serviços Utilitários ---
// Adiciona o 'PasswordHasher' para podermos usá-lo nos controllers
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
// Permite que os Controllers acessem o 'HttpContext' (para ler quem é o usuário logado)
builder.Services.AddHttpContextAccessor();


// --- Construção do App ---
var app = builder.Build();

// Configurar o pipeline de HTTP (a ordem importa!)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting(); // Habilita o roteamento

app.UseCors("AllowFrontend"); // Aplica a política de CORS

app.UseAuthentication(); // Habilita a autenticação (verifica o cookie)
app.UseAuthorization(); // Habilita a autorização (verifica as roles)

app.MapControllers(); // Mapeia as rotas dos seus arquivos de Controller

app.Run();