using System.Text;
using DevTaskManager.Api.Data;
using DevTaskManager.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// SQLite + EF Core com Injeção de Dependência
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
// A chave nunca fica no appsettings.json: vem do user-secrets (desenvolvimento)
// ou da variável de ambiente Jwt__Key (produção). Lida só quando a API sobe.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IConfiguration>((options, config) =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidAudience = config["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();

// Swagger com suporte a Bearer token
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "DevTask Manager API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddScoped<ITokenService, TokenService>();

// CORS: permite o frontend React em desenvolvimento
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevTaskCors", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Falha cedo, com instrução clara, se os segredos não foram configurados
ExigirSegredos(app.Configuration);

// Swagger apenas em desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("DevTaskCors");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Garante que o banco SQLite existe e aplica migrations ao iniciar (MVP)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();

static void ExigirSegredos(IConfiguration config)
{
    var jwtKey = config["Jwt:Key"];
    if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
        throw new InvalidOperationException(
            "Jwt:Key não configurada ou com menos de 32 caracteres. " +
            "Desenvolvimento: dotnet user-secrets set \"Jwt:Key\" \"<chave>\" (na pasta backend). " +
            "Produção: variável de ambiente Jwt__Key.");

    if (string.IsNullOrWhiteSpace(config["Auth:Password"]))
        throw new InvalidOperationException(
            "Auth:Password não configurada. " +
            "Desenvolvimento: dotnet user-secrets set \"Auth:Password\" \"<senha>\" (na pasta backend). " +
            "Produção: variável de ambiente Auth__Password.");
}

// Necessário para os testes de integração (WebApplicationFactory)
public partial class Program { }
