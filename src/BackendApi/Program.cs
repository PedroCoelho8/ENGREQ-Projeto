using AutoMapper;
using BackendApi.Persistence;
using BackendApi.Persistence.Dao;
using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Persistence.Dao.Repository;
using BackendApi.Persistence.UnitsOfWork;
using BackendApi.Services;
using BackendApi.Services.Interfaces;
using BackendApi.Services.Interfaces.Repositories;
using BackendApi.Services.Interfaces.UnitOfWork;
using BackendApi.Services.Validators;
using BackendApi.Settings;
using Domain.Entregas;
using Domain.Ofertas;
using Domain.Subscricoes;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB Context
builder.Services.AddDbContext<BackendContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>()
    .AddScoped<IProdutorRepository, ProdutorRepository>()
    .AddScoped<ICatalogoRepository, CatalogoRepository>()
    .AddScoped<IUnitOfWork, UnitOfWork>();

//Subscription Period
builder.Services.AddScoped<ISubscriptionPeriodService, SubscriptionPeriodService>();
builder.Services.AddValidatorsFromAssemblyContaining<SubscriptionPeriodValidator>();
builder.Services.AddScoped<ISubscriptionPeriodDao, SubscriptionPeriodDao>();

//Subscricao
builder.Services.AddScoped<ISubscricaoService, SubscricaoService>();
builder.Services.AddScoped<ISubscricaoDao, SubscricaoDao>();

//Pagamento
builder.Services.AddScoped<IPagamentoService, PagamentoService>();
builder.Services.AddScoped<IPagamentoDao, PagamentoDao>();

//ContaCorrente
builder.Services.AddScoped<IContaCorrenteService, ContaCorrenteService>();

// Other services
builder.Services.AddScoped<CatalogoService>();
builder.Services.AddScoped<ProdutorService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();

//Oferta
builder.Services.AddScoped<IOfertaService, OfertaService>();
builder.Services.AddScoped<IOfertaDao, OfertaDao>();

//Coprodutor
builder.Services.AddScoped<ICoprodutorService, CoprodutorService>();
builder.Services.AddScoped<ICoprodutorDao, CoprodutorDao>();

//Gestor
builder.Services.AddScoped<IGestorService, GestorService>();
builder.Services.AddScoped<IGestorDao, GestorDao>();

//Entrega
builder.Services.AddScoped<IEntregaService, EntregaService>();
builder.Services.AddScoped<IEntregaDao, EntregaDao>();

//Amap
builder.Services.AddScoped<IAmapService, AmapService>();
builder.Services.AddScoped<IAmapDao, AmapDao>();

// Email Service
builder.Services.Configure<SmtpServerSettings>(builder.Configuration.GetSection("SmtpServerSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();

// Notification Service
builder.Services.AddScoped<INotificationService, NotificationService>();

// Notificacao Na Página
builder.Services.AddScoped<INotificacaoDao, NotificacaoDao>();
builder.Services.AddScoped<INotificacaoService, NotificacaoService>();

// AutoMapper
builder.Services.AddSingleton(_ => new MapperConfiguration(config =>
{
    config.AddProfile(new SubscricaoMappingProfile());
    config.AddProfile(new EntregaMappingProfile());
    config.AddProfile(new OfertaMappingProfile());
}).CreateMapper());

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");

// Verificar se as configurações de JWT estão corretas
if (string.IsNullOrEmpty(jwtSettings["Key"]) ||
    string.IsNullOrEmpty(jwtSettings["Issuer"]) ||
    string.IsNullOrEmpty(jwtSettings["Audience"]))
{
    throw new ArgumentNullException("JwtSettings", "Falta configurações do JWT no ficheiro de configuração.");
}

// Adicionar um log para verificar os valores
Console.WriteLine($"JWT Key: {jwtSettings["Key"]}");
Console.WriteLine($"JWT Issuer: {jwtSettings["Issuer"]}");
Console.WriteLine($"JWT Audience: {jwtSettings["Audience"]}");

// Configurar a autenticação JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"])),
        RoleClaimType = ClaimTypes.Role // Especificar o tipo de claim de Role
    };
});

// Adicionar autorização
builder.Services.AddAuthorization();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost",
        policy => policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowLocalhost");

// Adicionar middleware de autenticação e autorização
app.UseAuthentication();
app.UseAuthorization();

// Aplicar migrações e inicializar o db
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BackendContext>();
    db.Database.Migrate();
}

// Mapear os controladores e rodar a aplicação
app.MapControllers();

app.Run();