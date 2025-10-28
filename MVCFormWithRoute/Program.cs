using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Contexts;
using Demo.DAL.Models;
using Demo.PL.MappingProfiles;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;

namespace MVCFormWithRoute
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add DbContext
            builder.Services.AddDbContext<MVCAppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            //1 identity
            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });
            builder.Services.AddIdentity<AppUser, IdentityRole>(op=>
            {
                op.Password.RequireDigit = true;//1235
                op.Password.RequireLowercase = true;//abcd
                op.Password.RequireUppercase = true;//ABCD
                op.Password.RequireNonAlphanumeric = false;//@#$%
                op.Password.RequiredLength = 6;
            }//Pa$$w0rd
            )
                .AddEntityFrameworkStores<AppIdentityDbContext>()
                .AddDefaultTokenProviders();// add token //cookie
            builder.Services.AddAuthentication();//inject usermanger,signInManager...etc

            //cookie
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.LoginPath = "/Admin/Login";
                options.AccessDeniedPath = "/Home/Error";
                //options.AccessDeniedPath = "/Admin/AccessDenied";
            });
            //cookie





            //Register repository
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            // Auto Mapper Configurations
            builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfiles()));
            // Register Unit of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();




            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();// who are you?
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
