using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FisgadaCerta.Aplicacao.Implementacoes;
using FisgadaCerta.Aplicacao.Interfaces;
using FisgadaCerta.Dominio.Interfaces;
using FisgadaCerta.Repositorio.Contexto;
using FisgadaCerta.Repositorio.Repositorios;
using FisgadaCerta.Api.Services;
using FisgadaCerta.Api.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Collections.Generic;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// --- Injeção de Dependência ---

// Usuarios
builder.Services.AddScoped<IUsuarioAplicacao, UsuarioAplicacao>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

// Peixes Nativos
builder.Services.AddScoped<IPeixeNativoAplicacao, PeixeNativoAplicacao>();
builder.Services.AddScoped<IPeixeNativoRepositorio, PeixeNativoRepositorio>();

// Dicas
builder.Services.AddScoped<IDicaAplicacao, DicaAplicacao>();
builder.Services.AddScoped<IDicaRepositorio, DicaRepositorio>();

// Clima
builder.Services.AddScoped<ICondicaoClimaticaAplicacao, CondicaoClimaticaAplicacao>();
builder.Services.AddScoped<ICondicaoClimaticaRepositorio, CondicaoClimaticaRepositorio>();

// Token
builder.Services.AddSingleton<TokenService>();

// HttpClient (para chamadas à API Groq)
builder.Services.AddHttpClient();

// --- CORS ---
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001", "http://localhost:5173")
              .SetIsOriginAllowedToAllowWildcardSubdomains()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// --- EF Core ---
builder.Services.AddDbContext<FisgadaCertaContexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- JWT Authentication ---
var jwtChave = builder.Configuration["Jwt:Chave"]!;
var jwtEmissor = builder.Configuration["Jwt:Emissor"];
var jwtPublico = builder.Configuration["Jwt:Publico"];

builder.Services
    .AddAuthentication(options =>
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
            ValidIssuer = jwtEmissor,
            ValidAudience = jwtPublico,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtChave))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddJsonOptions(opt =>
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();

// --- Swagger com suporte a JWT Bearer ---
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Fisgada Certa API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT. Exemplo: Bearer {seu_token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new List<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fisgada Certa API v1"));
}

app.UseMiddleware<TratamentoErrosMiddleware>();
app.UseCors();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
