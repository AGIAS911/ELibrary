using BookLibrary.Domain.Interfaces;
using BookLibrary.Infrastructure;
using BookLibrary.Servic;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IBook, BookServic>();
            builder.Services.AddScoped<IPublisher, PublisherService>();
            builder.Services.AddScoped<IUser, UserService>();
            builder.Services.AddDbContext<LibraryDbContext>(options =>
     options.UseSqlServer(builder.Configuration.GetConnectionString("ConString"),
       b => b.MigrationsAssembly("BookLibrary.Web")
     )
     );


            //Session
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); 
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;

            });


            //\Session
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
            app.UseSession();//session
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Authentications}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
