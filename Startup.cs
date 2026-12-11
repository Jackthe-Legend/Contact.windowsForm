
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using project.Data;
using project.Models;

namespace project
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            // MVC
            services.AddControllersWithViews();

            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));

            // Identity
            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // Session
            services.AddDistributedMemoryCache();

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
        }

        private void EnsureAdminAccount(IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var services = scope.ServiceProvider;
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

                const string adminRole = "Admin";
                if (!roleManager.RoleExistsAsync(adminRole).GetAwaiter().GetResult())
                {
                    roleManager.CreateAsync(new IdentityRole(adminRole)).GetAwaiter().GetResult();
                }

                var userName = Configuration["AdminBootstrap:UserName"];
                var password = Configuration["AdminBootstrap:Password"];
                var fullName = Configuration["AdminBootstrap:FullName"] ?? "مدیر نوا";

                // Existing accounts can be promoted using only their username.
                // A password is required only when this routine must create a new account.
                if (string.IsNullOrWhiteSpace(userName))
                    return;

                userName = userName.Trim();
                var admin = userManager.FindByNameAsync(userName).GetAwaiter().GetResult();
                if (admin == null)
                {
                    if (string.IsNullOrWhiteSpace(password))
                        throw new InvalidOperationException(
                            "Admin account was not found. Configure AdminBootstrap:Password to create it.");

                    admin = new ApplicationUser
                    {
                        UserName = userName,
                        FullName = fullName,
                        PhoneNumber = userName
                    };

                    var result = userManager.CreateAsync(admin, password).GetAwaiter().GetResult();
                    if (!result.Succeeded)
                    {
                        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                        throw new InvalidOperationException("Admin bootstrap failed: " + errors);
                    }
                }

                if (!userManager.IsInRoleAsync(admin, adminRole).GetAwaiter().GetResult())
                {
                    var roleResult = userManager.AddToRoleAsync(admin, adminRole).GetAwaiter().GetResult();
                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException("Could not assign Admin role: " + errors);
                    }
                }
            }
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            EnsureAdminAccount(app);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            // Session
            app.UseSession();

            // Authentication
            app.UseAuthentication();

            // Authorization
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
