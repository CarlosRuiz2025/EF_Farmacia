using Farmacia.Data.Infraestructure;
using Farmacia.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Farmacia.BusinessLogic
{
    public static class InyectorDependencias
    {
        public static void Inyeccion(this IServiceCollection services)
        {
            services.AddScoped<IMedicamento, MedicamentoRepositorio>();
            services.AddScoped<ICategoria, CategoriaRepositorio>();
            services.AddScoped<IVenta, VentaRepositorio>();
            services.AddScoped<IDetalleVenta, DetalleVentaRepositorio>();
            services.AddScoped<IUsuario, UsuarioRepositorio>();
            services.AddScoped<MedicamentoServices>();
        }
    }
}
