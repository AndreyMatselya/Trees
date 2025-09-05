using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.Reflection;
using Trees.API.Common.Interfaces;
using Trees.API.Common.Services;
using Trees.Application.Infrastructure;
using Trees.Application.Mapping;
using Trees.Application.Queries.Tree;
using Trees.Domain.Entities;
using Trees.Domain.Interfaces;
using Trees.Infrastructure;
using Trees.Infrastructure.Implementations;

namespace Trees.API.DI
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterApi(this IServiceCollection services)
        {
            services.AddControllers();

            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<Program>();

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddSingleton<IRequestBodyStorage, RequestBodyStorage>();

            services.AddAutoMapper(cfg => cfg.AddMaps(Assembly.GetExecutingAssembly()));

            return services;
        }

        public static IServiceCollection RegisterApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(GetTreeQuery).Assembly));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));

            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(JournalProfile).Assembly));

            return services;
        }

        public static IServiceCollection RegisterInfrastructure(this IServiceCollection services, WebApplicationBuilder builder)
        {
            services.AddScoped<ITreeRepository<Tree, string>, TreeRepository>();
            services.AddScoped<IJournalRepository<JournalItem, long>, JournalRepository>();

            return services.AddDbContext<TreeDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
        }
    }
}
