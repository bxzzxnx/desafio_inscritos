using System.Text.Json.Serialization;
using Desafio.Application.Interfaces;
using Desafio.Application.Services;
using Desafio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Api.Extensions;

public static class ServicesExtensions
{
    public static void AddExtensions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenApi();
        services.AddSwaggerGen();
        services.AddDbContext<AppDbContext>(o =>
            o.UseNpgsql(configuration.GetConnectionString("Db")));

        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();
        services.ConfigureHttpJsonOptions(opt =>
        {
            opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
    }
}