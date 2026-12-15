
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServidorClase.Database;
using ServidorClase.Database.Repositories;
using ServidorClase.Mappers;
using ServidorClase.Servicies;
using System.Text;
using System.Text.Json.Serialization;

namespace ServidorClase
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<MyDataBase>(options =>
                options.UseSqlite($"DataSource={AppDomain.CurrentDomain.BaseDirectory}coches.db"));

            builder.Services.AddScoped<UnitOfWork>();
            builder.Services.AddScoped<CarService>();
            builder.Services.AddScoped<UserService>();

            builder.Services.AddTransient<UserMapper>();
            builder.Services.AddTransient<CarMapper>();

            builder.Services.AddAuthentication().AddJwtBearer(options =>
            {
                string key = Environment.GetEnvironmentVariable("JWT_KEY");

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false,
                    ValidateIssuer = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                };
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseCors(options => 
                    options.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod());
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();



            app.MapControllers();

            // Asegurar que está creada la BBDD
            using (IServiceScope scope = app.Services.CreateScope())
            {
                MyDataBase database = scope.ServiceProvider.GetRequiredService<MyDataBase>();
                
                if (database.Database.EnsureCreated())
                {
                    Seeder seeder = new Seeder(database);
                    seeder.Seed();
                }
            }

            app.Run();
        }
    }
}
