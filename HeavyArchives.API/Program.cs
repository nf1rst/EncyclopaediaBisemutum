using EncyclopaediaBisemutum.API.Middleware;
using HeavyArchives.API.Extensions;
using HeavyArchives.API.Middleware;
using HeavyArchives.Application.Extensions;
using HeavyArchives.Application.Mapping;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using DotNetEnv;
using HeavyArchives.DAL.Data;

internal class Program
{
    private static void Main(string[] args)
    {
        Env.TraversePath().Load();
        var builder = WebApplication.CreateBuilder(args);   

        var secret = builder.Configuration["JwtSettings:SecretKey"];
        if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
            throw new InvalidOperationException("JwtSettings__SecretKey is missing or too short. Check your .env file.");

        // Add services to the container.

        builder.Services.SetDALServices(
            builder.Configuration.GetConnectionString("HeavyConnection")!);

        builder.Services.SetApplicationServices(builder.Configuration);

        builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        builder.Services.AddJwtAuthentication(builder.Configuration);

        builder.Services.AddControllers();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
        {
            //https://medium.com/@rahman3593/implementing-jwt-authentication-with-swagger-ca991b7aca08
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT authorization header",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
        {
            new OpenApiSecurityScheme
            {
                Reference=new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            Array.Empty<string>()
        }
            });
        });

        builder.Host.UseSerilog(
            (context, config) => config.ReadFrom.Configuration(context.Configuration));
        /////////////////////////////////////////////// da se pojavi ono u 
        ///

        var app = builder.Build();

        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }


        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HeavyArchivesContext>();
            db.Database.Migrate();
        }

        //https://youtu.be/x-s-52kj4n8?si=ugdYI3oYFQ6pxtA0
        app.UseSerilogRequestLogging();

        //app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();


        app.MapControllers();

        app.UseMiddleware<RateLimitingMiddleware>();

        app.Run();
    }
}