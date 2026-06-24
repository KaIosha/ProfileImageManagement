
using Microsoft.EntityFrameworkCore;
using uplaod_image_pdf_._.Model.Data;
using uplaod_image_pdf_._.Services.Implementation;
using uplaod_image_pdf_._.Services.Interfaces;

namespace uplaod_image_pdf_._
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<ProfileDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("connection"));
            });


            builder.Services.AddScoped<IProfileService, ProfileService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles();
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
