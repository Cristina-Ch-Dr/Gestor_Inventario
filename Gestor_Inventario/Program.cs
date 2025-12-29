using Gestor_Inventario.Lib;        // Tu DbManager
using Gestor_Inventario.Services;   // Tus servicios

namespace Gestor_Inventario {
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            // MVC
            builder.Services.AddControllersWithViews();

            // Registrar IConfiguration (NECESARIO para tu DashboardService)
            builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

            // Registrar DbManager (tu librería externa)
            builder.Services.AddSingleton<DbManager>();

            // Registrar tus servicios
            builder.Services.AddScoped<DashboardService>();
            // builder.Services.AddScoped<ProductoService>();
            // builder.Services.AddScoped<CategoriaService>();
            // builder.Services.AddScoped<ProveedorService>();

            var app = builder.Build();

            // Pipeline HTTP
            if (!app.Environment.IsDevelopment()) {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            // Ruta por defecto
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            app.Run();
        }
    }
}

