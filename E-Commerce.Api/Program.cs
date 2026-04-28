using E_Commerce.Infrastructure;
using E_Commerce.Core;
using E_Commerce.Api.Middlewares;
using System.Text.Json.Serialization;
using E_Commerce.Core.Mapping;
using FluentValidation.AspNetCore;

namespace E_Commerce.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers().AddJsonOptions(
            op =>
            {
                op.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            }
            );

        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization();

        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddCore();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();


        builder.Services.AddAutoMapper(op => op.AddProfile<MappingProfile>());

        builder.Services.AddFluentValidationAutoValidation();

        builder.Services.AddCors(op =>
        {
            op.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        //Build web application
        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseExceptionHandlingMiddleware();

        app.UseRouting();

        app.UseCors();

        //Auth
        app.UseAuthentication();
        app.UseAuthorization();


        //controllers routes
        app.MapControllers();


        app.Run();
    }
}
