
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using sprintApi.Data;
using sprintApi.Repositories;
using sprintApi.Services;

namespace sprintApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var connectionString = builder.Configuration.GetConnectionString("DefaultConn");
        builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();
        builder.Services.AddScoped<IProfessorRepository, ProfessorRepository>();
        builder.Services.AddScoped<IAlunoService, AlunoService>();
        builder.Services.AddScoped<IProfessorService, ProfessorService>();

        //REGISTRO DO USUARIO
        builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        builder.Services.AddScoped<IAuthService, AuthService>();

        // CONFIGURAÇÃO DO JWT
        var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true, // Verifica se o token foi de fato assinado corretamente
                    IssuerSigningKey = new SymmetricSecurityKey(key), // Usa a chave secreta para validar o token
                    ValidateIssuer = true, // Valida quem criou o token
                    ValidIssuer = builder.Configuration["Jwt:Issuer"], // Define o issuer válido para criar o token 
                    ValidateAudience = true, // Define o audience válido para criar o token
                    ValidAudience = builder.Configuration["Jwt:Audience"]
                };
            });

            // CONFIGURAÇÃO DO BOTÃO NO SWAGGER
            builder.Services.AddSwaggerGen(c =>
            {
                // Criar o botão autorizar no swagger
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

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseDefaultFiles();

        app.UseStaticFiles();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
