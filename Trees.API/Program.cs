using Serilog;
using Trees.API.DI;
using Trees.API.Extensions;

namespace Trees.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration) // Чтение настроек из конфигурации
                .CreateLogger();

            try
            {
                builder.Host.UseSerilog();

                // Trees.Api
                builder.Services.RegisterApi();

                // Trees.Application
                builder.Services.RegisterApplication();

                // Trees.Infrastructure
                builder.Services.RegisterInfrastructure(builder);

                var app = builder.Build();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseRequestBodyCapture();

                app.UseExceptionHandling();

                app.UseHttpsRedirection();

                app.UseAuthorization();

                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
