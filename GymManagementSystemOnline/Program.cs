using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Repositories;
using GymManagementSystemOnline.Repositories_Contract;
using GymManagementSystemOnline.Service.Contract;
using GymManagementSystemOnline.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GymManagementSystemOnline
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
           builder.Services.AddControllersWithViews();  // DI Let CLR To Inject object from any controller when any route to this Controller happen

            //builder.Services.AddControllersWithViews(options =>
            //{
            //    options.Filters.Add(
            //        new AutoValidateAntiforgeryTokenAttribute()
            //    );
            //});

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();

            builder.Services.AddScoped<IPlanService, PlanService>();

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefualtConncetion"]);
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefualtConncetion"));

            });

           var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
