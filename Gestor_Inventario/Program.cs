using Gestor_Inventario.DAO;
using Gestor_Inventario.Lib;        // Tu DbManager
using Gestor_Inventario.Services;   // Tus servicios

namespace Gestor_Inventario {
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            // MVC
            builder.Services.AddControllersWithViews();

            // Registro IConfiguration
            builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

            // Registro de DbManager
            builder.Services.AddScoped<IDbManager, DbManager>(); 

            // Registro del DAO de productos
            builder.Services.AddScoped<IDAOProducto, DAOProducto>();
            // Registro del DAO de categorías
            builder.Services.AddScoped<IDAOCategoria, DAOCategoria>();
            // Registro del DAO de proveedores
            builder.Services.AddScoped<IDAOProveedor, DAOProveedor>();

            // Registro servicios
            builder.Services.AddScoped<DashboardService>();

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

