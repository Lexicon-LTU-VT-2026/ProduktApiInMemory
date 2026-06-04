
using ProduktApiInMemory.Services;
using Scalar.AspNetCore;

namespace ProduktApiInMemory
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            // Registrate service
            // Registrate our ProduktService in Dependency Injection (DI)
            // which means ASP.NET Core can create and put it into our controller automatically.
            // Singleton = En enda instans av ProduktService skapas en gång
            // när applikationen startar (eller vid första användning)
            // Samma instans används av alla kontroller och
            // alla HTTP-förfrågningar under hela applikationens livstid

            builder.Services.AddSingleton<ProduktService>();
            
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();   // Genererar OpenAPI-dokumentet

                // Enable Scalar
                app.MapScalarApiReference();

                // Enable Swagger
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "API v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
