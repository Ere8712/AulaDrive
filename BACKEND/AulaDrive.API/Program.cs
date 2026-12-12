using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Configuracion;
using AulaDrive.API.Servicios.Implementaciones;
using AulaDrive.API.Servicios.Interfaces;
using AulaDrive.API.Servicios.TiempoReal;
using AulaDrive.API.Utilerias;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuración JWT (lee "Jwt" o "JwtConfiguracion" si existe)
var jwtSection = builder.Configuration.GetSection("Jwt");
if (!jwtSection.Exists() && builder.Configuration.GetSection("JwtConfiguracion").Exists())
{
    jwtSection = builder.Configuration.GetSection("JwtConfiguracion");
}

builder.Services.Configure<JwtConfiguracion>(jwtSection);

var llaveSecreta = jwtSection["LlaveSecreta"]
    ?? jwtSection["SecretKey"]
    ?? jwtSection["Key"]
    ?? "ClaveSuperSecretaDeRespaldoAulaDrive2026_CambiarEnProduccion!";

var emisor = jwtSection["Emisor"] ?? jwtSection["Issuer"] ?? "AulaDrive.API";
var audiencia = jwtSection["Audiencia"] ?? jwtSection["Audience"] ?? "AulaDrive.Cliente";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = emisor,
            ValidAudience = audiencia,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(llaveSecreta))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/ws"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// CORS para frontend local / desarrollo
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Utilerías y WebSocket en tiempo real
builder.Services.AddSingleton<ConexionBD>();
builder.Services.AddSingleton<GeneradorToken>();
builder.Services.AddSingleton<NotificacionWebSocket>();

// Repositorios
builder.Services.AddScoped<UsuarioRepositorio>();
builder.Services.AddScoped<CursoRepositorio>();
builder.Services.AddScoped<InscripcionRepositorio>();
builder.Services.AddScoped<ActividadRepositorio>();
builder.Services.AddScoped<EntregaRepositorio>();
builder.Services.AddScoped<CalificacionRepositorio>();
builder.Services.AddScoped<NotificacionRepositorio>();

// Servicios de negocio
builder.Services.AddScoped<IAuthServicio, AuthServicio>();
builder.Services.AddScoped<IUsuarioServicio, UsuarioServicio>();
builder.Services.AddScoped<ICursoServicio, CursoServicio>();
builder.Services.AddScoped<IInscripcionServicio, InscripcionServicio>();
builder.Services.AddScoped<IActividadServicio, ActividadServicio>();
builder.Services.AddScoped<IEntregaServicio, EntregaServicio>();
builder.Services.AddScoped<ICalificacionServicio, CalificacionServicio>();
builder.Services.AddScoped<INotificacionServicio, NotificacionServicio>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AulaDrive API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega tu token JWT aquí (sin escribir 'Bearer ' al inicio)."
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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("PermitirTodo");

app.UseWebSockets();

app.UseAuthentication();
app.UseAuthorization();

// Endpoint WebSocket para notificaciones en tiempo real: /ws/notificaciones
app.Map("/ws/notificaciones", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    if (context.User.Identity?.IsAuthenticated != true)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    var idClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? context.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

    if (!int.TryParse(idClaim, out var usuarioId) || usuarioId <= 0)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    var wsManager = context.RequestServices.GetRequiredService<NotificacionWebSocket>();
    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
    await wsManager.ManejarConexionAsync(usuarioId, webSocket);
});

app.MapControllers();

app.Run();