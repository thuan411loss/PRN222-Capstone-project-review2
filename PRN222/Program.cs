
using PRN222.Domain.Context;
using Microsoft.EntityFrameworkCore;


namespace PRN222
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<AppDbContext>(options =>
     options.UseSqlServer(
         builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllers();
            
            // Register services
            builder.Services.AddScoped<PRN222.Services.IGroupService, PRN222.Services.GroupService>();
            builder.Services.AddScoped<PRN222.Services.ITopicService, PRN222.Services.TopicService>();
            builder.Services.AddScoped<PRN222.Services.ISlotService, PRN222.Services.SlotService>();
            builder.Services.AddScoped<PRN222.Services.ICouncilSlotService, PRN222.Services.CouncilSlotService>();
            builder.Services.AddScoped<PRN222.Services.ICouncilTopicService, PRN222.Services.CouncilTopicService>();
            builder.Services.AddScoped<PRN222.Services.IAdminService, PRN222.Services.AdminService>();
            builder.Services.AddScoped<PRN222.Services.IMonitoringService, PRN222.Services.MonitoringService>();
            
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
