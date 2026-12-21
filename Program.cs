
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using agpsi_backend.Data;
using agpsi_backend.Repositories;
using agpsi_backend.Services;

namespace agpsi_backend;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // var connectionString = builder.Configuration.GetConnectionString("padrao");
        // var connectionString = builder.Configuration.GetConnectionString("HomeConn");
        builder.Services.AddDbContext<AppDbContext>(opts => opts.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IAuthService, AuthService>();

        builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
        builder.Services.AddScoped<IPacienteService, PacienteService>();
        
        builder.Services.AddScoped<IAvaliacaoRepository, AvaliacaoRepository>();
        builder.Services.AddScoped<IAvaliacaoService, AvaliacaoService>();

        builder.Services.AddHttpClient("GoogleAgenda", cliente =>
            cliente.BaseAddress = new Uri("https://www.googleapis.com/calendar/v3/"));
        builder.Services.AddSingleton<IGoogleAgendaService, GoogleAgendaService>();

        builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
        builder.Services.AddScoped<IAgendamentoService, AgendamentoService>();

        builder.Services.AddScoped<ISessaoRepository, SessaoRepository>();
        builder.Services.AddScoped<ISessaoService, SessaoService>();

        var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
            opts.TokenValidationParameters = new TokenValidationParameters
            {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"]
            };
        });

        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Bearer {meu token}"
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
                    new string[] {}
                }
            });
        });

        builder.Services.AddCors(opts => opts.AddPolicy("PermitirAngular", policy =>
        {
            policy.WithOrigins("https://ford-enter-sprint-final.vercel.app")
                .AllowAnyHeader()
                .AllowAnyMethod();
        }));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        // if (app.Environment.IsDevelopment())
        // {
            app.UseSwagger();
            app.UseSwaggerUI();
        // }

        app.UseCors("PermitirAngular");

        app.UseHttpsRedirection();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
