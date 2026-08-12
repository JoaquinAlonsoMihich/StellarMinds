using API.Servicios;
using CasosDeUso.InterfacesCasosDeUso.ICUAuditorias;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipos;
using CasosDeUso.InterfacesCasosDeUso.ICULogin;
using CasosDeUso.InterfacesCasosDeUso.ICUObjetosCelestes;
using CasosDeUso.InterfacesCasosDeUso.ICUObservaciones;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamos;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuarios;
using CasosDeUso.InterfacesServicios;
using LogicaAccesoDatos;
using LogicaAplicacion.CasosUsoAuditoria;
using LogicaAplicacion.CasosUsoEquipo;
using LogicaAplicacion.CasosUsoLogin;
using LogicaAplicacion.CasosUsoObjetoCeleste;
using LogicaAplicacion.CasosUsoObservacion;
using LogicaAplicacion.CasosUsoPrestamo;
using LogicaAplicacion.CasosUsoUsuario;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebAPI.Autenticacion;

var builder = WebApplication.CreateBuilder(args);

// Controllers API
builder.Services.AddControllers();

// CORS: se limita a los orígenes configurados para el frontend MVC.
string[] corsOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirMVC", policy =>
    {
        if (corsOrigins.Length > 0)
        {
            policy.WithOrigins(corsOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Base de datos
builder.Services.AddDbContext<ObligatorioContexto>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ObligatorioDWIA")
    ));

// Gemini - Servicio
builder.Services.AddScoped<IServicioGeminiObservacion, ServicioGeminiObservacion>();

// JWT - generación de tokens
builder.Services.AddSingleton<ManejadorToken>();

// Repositorios
builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<IRepositorioEquipo, RepositorioEquipo>();
builder.Services.AddScoped<IRepositorioPrestamo, RepositorioPrestamo>();
builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoria>();
builder.Services.AddScoped<IRepositorioObservacion, RepositorioObservacion>();
builder.Services.AddScoped<IRepositorioObjetoCeleste, RepositorioObjetoCeleste>();

// Casos de uso - Login
builder.Services.AddScoped<ICULogin, CULogin>();

// Casos de uso - Usuarios
builder.Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
builder.Services.AddScoped<ICUListarSocios, CUListarSocios>();
builder.Services.AddScoped<ICUListarCoordinadores, CUListarCoordinadores>();


// Casos de uso - Equipos: listado y obtención
builder.Services.AddScoped<ICUListarEquipos, CUListarEquipos>();
builder.Services.AddScoped<ICUObtenerEquipo, CUObtenerEquipo>();

builder.Services.AddScoped<ICUObtenerTelescopio, CUObtenerTelescopio>();
builder.Services.AddScoped<ICUObtenerMontura, CUObtenerMontura>();
builder.Services.AddScoped<ICUObtenerCamara, CUObtenerCamara>();
builder.Services.AddScoped<ICUObtenerOcular, CUObtenerOcular>();

// Casos de uso - Equipos: altas
builder.Services.AddScoped<ICUAltaTelescopio, CUAltaTelescopio>();
builder.Services.AddScoped<ICUAltaMontura, CUAltaMontura>();
builder.Services.AddScoped<ICUAltaCamara, CUAltaCamara>();
builder.Services.AddScoped<ICUAltaOcular, CUAltaOcular>();

// Casos de uso - Equipos: edición
builder.Services.AddScoped<ICUEditarTelescopio, CUEditarTelescopio>();
builder.Services.AddScoped<ICUEditarMontura, CUEditarMontura>();
builder.Services.AddScoped<ICUEditarCamara, CUEditarCamara>();
builder.Services.AddScoped<ICUEditarOcular, CUEditarOcular>();

// Casos de uso - Equipos: baja
builder.Services.AddScoped<ICUBajaEquipo, CUBajaEquipo>();

//Casos de uso - Prestamo: Alta y BAja

builder.Services.AddScoped<ICUAltaPrestamo, CUAltaPrestamo>();
builder.Services.AddScoped<ICUListarPrestamosEnPrestamo, CUListarPrestamosEnPrestamo>();
builder.Services.AddScoped<ICUDevolverPrestamo, CUDevolverPrestamo>();
builder.Services.AddScoped<ICUListarPrestamosSocioPorMesAnio, CUListarPrestamosSocioPorMesAnio>();
builder.Services.AddScoped<ICUListarSociosPorTelescopio, CUListarSociosPorTelescopio>();
builder.Services.AddScoped<ICUObtenerPrestamo, CUObtenerPrestamo>();

// Casos de uso - Auditorias
builder.Services.AddScoped<ICUAltaAuditoria, CUAltaAuditoria>();
builder.Services.AddScoped<ICUListarPrestamosAuditables, CUListarPrestamosAuditables>();
builder.Services.AddScoped<ICUListarAuditoriasPorPrestamo, CUListarAuditoriasPorPrestamo>();

// Casos de uso - Observaciones
builder.Services.AddScoped<ICUEvaluarObservacion, CUEvaluarObservacion>();
builder.Services.AddScoped<ICUConfirmarObservacion, CUConfirmarObservacion>();

// Casos de uso - Objetos celestes
builder.Services.AddScoped<ICUListarObjetosCelestes, CUListarObjetosCelestes>();
builder.Services.AddScoped<ICUListarRankingObjetosCelestes, CUListarRankingObjetosCelestes>();

//// Comienza JWT ////
string? claveSecreta = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(claveSecreta))
{
    throw new InvalidOperationException(
        "No se configuró Jwt:Key. Ejecute scripts/CONFIGURAR_SECRETOS_LOCAL.ps1 o configure User Secrets.");
}

builder.Services.AddAuthentication(aut =>
{
    aut.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    aut.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(aut =>
{
    aut.RequireHttpsMetadata = false;
    aut.SaveToken = true;
    aut.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(claveSecreta)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});


var app = builder.Build();

//Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// En desarrollo permitimos HTTP local para evitar que una redirección HTTP -> HTTPS
// elimine el header Authorization de las llamadas del MVC a la API.
// En ambientes no Development se mantiene la redirección HTTPS.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

//CORS
app.UseCors("PermitirMVC");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();